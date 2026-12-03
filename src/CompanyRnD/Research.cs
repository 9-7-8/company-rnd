using System;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Host-side rules: research timing, completion, buying, firing.</summary>
    internal static class Research
    {
        public const string CompanyScene = "CompanyBuilding";

        public static int QuotaIndex => TimeOfDay.Instance != null ? TimeOfDay.Instance.timesFulfilledQuota : 0;
        public static bool IsDeadlineDay => TimeOfDay.Instance != null && TimeOfDay.Instance.daysUntilDeadline <= 0;
        public static bool AtCompany => StartOfRound.Instance?.currentLevel != null && StartOfRound.Instance.currentLevel.sceneName == CompanyScene;

        /// <summary>The quota whose deadline (100% buying) day ends something that starts now and lasts n quotas.
        /// Started on a deadline day, it runs to the next deadline; started mid-quota, to this quota's deadline.</summary>
        public static int FinishQuotaFor(int quotas) => QuotaIndex + quotas - 1 + (IsDeadlineDay ? 1 : 0);

        public static bool QuotaReached(int finishQuota) =>
            QuotaIndex > finishQuota || (QuotaIndex == finishQuota && IsDeadlineDay);

        /// <summary>Pieces of scrap one step of an upgrade path takes (its own cost curve, or the shared one).</summary>
        public static int CopiesNeeded(string gearId, string track, int step) =>
            Mathf.Max(1, Mathf.RoundToInt(Mathf.Min(1e6f, Mathf.Pow(Mathf.Max(1f, Rules.Curve(gearId, track)), step - 1))));

        /// <summary>Is what this gear needs first unlocked? Needed gear that's turned off is skipped (what IT needs counts instead).</summary>
        static bool RequirementMet(GearDef g)
        {
            var need = g.Requires;
            while (need != null && !Rules.On(need)) need = Catalog.Get(need)?.Requires;
            return need == null || Store.S.Progress(need).Unlocked;
        }

        /// <summary>Can this project be researched right now? The one place that decides: the bench and the host both ask it.
        /// Caps compare what the gear really does (after the config's gains), so every cap can be reached at any gain.</summary>
        public static bool CanResearch(GearDef g, string track)
        {
            if (g == null || !Rules.On(g.Id)) return false;
            if (g.Id == "robot") return track == "repair";
            var p = Store.S.Progress(g.Id);
            if (track == "unlock") return g.Vanilla == null && !p.Unlocked && RequirementMet(g);
            if ((g.Vanilla == null && !p.Unlocked) || !Catalog.Has(g, track)) return false;
            switch (track)
            {
                case "effect": return g.MaxEffect == 0 || Rules.Effect(g.Id, p.EffectLevel) < g.MaxEffect;
                case "duration": return g.Vanilla != null || Rules.Steps(g.Id, "duration", p.DurationLevel) < Permanent;
                case "cooldown": return g.Vanilla != null || g.Battery > 0 || CooldownFor(g, p.CooldownLevel) > 1f;
                default: return true; // yield: no cap, each step just costs more
            }
        }

        public const int Permanent = 11; // duration steps after which gear lasts for good (or never runs out of uses)

        /// <summary>How many come at a time when ordering usable gear (or ready-made items).</summary>
        public static int AtATime(GearDef g, GearProgress p) => 1 + ExtraYield(g.Id, p.YieldLevel);
        static int ExtraYield(string gearId, int level) => Rules.Whole(Rules.Steps(gearId, "yield", level));

        /// <summary>Seconds between uses of a usable item: 30% shorter per level, never under 1 s (TECH-TREE L3).</summary>
        public static float CooldownFor(GearDef g, int level) => Mathf.Max(1f, (g?.Cooldown ?? 10f) * Mathf.Pow(0.7f, Rules.Steps(g?.Id, "cooldown", level)));

        /// <summary>Duration in words; usable gear counts uses instead.</summary>
        public static string DurationName(GearDef g, int level) =>
            g != null && g.Look != null && g.Battery <= 0 ? UsesName(g.Id, level) : QuotasName(Quotas(g?.Id, level));
        public static string UsesName(string gearId, int level) { int u = GearUse.UsesFor(gearId, level); return u == int.MaxValue ? "unlimited uses" : u == 1 ? "1 use" : $"{u} uses"; }

        /// <summary>How many quotas bought gear lasts: 0 = one moon, Permanent or more = for good.</summary>
        static int Quotas(string gearId, int level) => Rules.Whole(Rules.Steps(gearId, "duration", level));
        static string QuotasName(int quotas) =>
            quotas <= 0 ? "one moon" : quotas == 1 ? "one quota" : quotas < Permanent ? $"{quotas} quotas" : "permanent";

        // ---------------- requests ----------------
        public static void Handle(Request r, ulong sender)
        {
            if (r == null) return;
            var S = Store.S;
            bool allowed = Plugin.Config2.AnyoneCanUse.Value || sender == NetworkManager.ServerClientId;
            switch (r.Type)
            {
                case "hello":
                    Net.SendStateTo(sender);
                    return;

                case "rename":
                    if (!allowed || r.Robot < 0 || r.Robot >= S.Robots.Count) return;
                    var name = Names.Clean(r.Name);
                    S.Robots[r.Robot].Name = name == "" ? Names.Random() : name;
                    break;

                case "start":
                {
                    if (!allowed || !AtCompany || r.Robot < 0 || r.Robot >= S.Robots.Count) return;
                    var robot = S.Robots[r.Robot];
                    var g = Catalog.Get(r.GearId);
                    if (robot.Busy || g == null || Weapons.IsCopy(r.Item) || !Catalog.Feeds(g, r.Item)) return; // not our own weapons: robots make those for free
                    if (!CanResearch(g, r.Track)) return;
                    robot.Current = new Project
                    {
                        GearId = g.Id, Track = r.Track, InputItem = r.Item, InputValue = r.Value, Palette = r.Palette,
                        FinishQuota = FinishQuotaFor(1), CancelAllowed = true,
                    };
                    if (!S.SeenItems.Contains(r.Item)) S.SeenItems.Add(r.Item);
                    Net.ReplyTo(sender, new Reply { Type = "consume", Slot = r.Slot, Item = r.Item });
                    Net.NoticeAll($"{robot.Name} started researching {g.Name} ({TrackName(r.Track)}).");
                    TestLog.Log("RESEARCH", $"start robot={r.Robot} gear={g.Id} track={r.Track} item=\"{r.Item}\" finish_quota={robot.Current.FinishQuota}");
                    break;
                }

                case "retarget":
                {
                    // R on a placed item: switch which project it goes to, until you leave the Company that day
                    if (!allowed || r.Robot < 0 || r.Robot >= S.Robots.Count) return;
                    var robot = S.Robots[r.Robot];
                    var pr = robot.Current;
                    var g = Catalog.Get(r.GearId);
                    if (pr == null || !pr.CancelAllowed || g == null || !Catalog.Feeds(g, pr.InputItem)) return;
                    if (!CanResearch(g, r.Track)) return;
                    pr.GearId = g.Id; pr.Track = r.Track;
                    TestLog.Log("RESEARCH", $"retarget robot={r.Robot} gear={g.Id} track={r.Track}");
                    Net.NoticeAll($"{robot.Name} will research {g.Name} ({TrackName(r.Track)}).", r.Robot);
                    break;
                }

                case "move":
                {
                    if (!allowed || !AtCompany || r.Robot < 0 || r.Robot >= S.Robots.Count || r.Pos == null || r.Pos.Length != 4) return;
                    var robot = S.Robots[r.Robot];
                    robot.Placed = true; robot.X = r.Pos[0]; robot.Y = r.Pos[1]; robot.Z = r.Pos[2]; robot.Yaw = r.Pos[3];
                    break;
                }

                case "cancel":
                {
                    if (!allowed || r.Robot < 0 || r.Robot >= S.Robots.Count) return;
                    var robot = S.Robots[r.Robot];
                    if (robot.Current == null || !robot.Current.CancelAllowed) return;
                    var back = SpawnScrapAtBench(r.Robot, robot.Current.InputItem, robot.Current.InputValue);
                    if (back != null) Net.ReplyTo(sender, new Reply { Type = "grab", Item = robot.Current.InputItem, NetId = back.NetworkObjectId });
                    Net.NoticeAll($"{robot.Name} stopped researching and returned the {robot.Current.InputItem}.");
                    robot.Current = null;
                    break;
                }

                case "make":
                {
                    // a robot makes unlocked gear for free; it takes until the deadline day and repeats
                    if (!allowed || !AtCompany || r.Robot < 0 || r.Robot >= S.Robots.Count) return;
                    var robot = S.Robots[r.Robot];
                    var g = Catalog.Get(r.GearId);
                    if (robot.Busy || g == null || g.Id == "robot" || !Rules.On(g.Id) || !S.Progress(g.Id).Unlocked) return;
                    robot.Making = new Production { GearId = g.Id, FinishQuota = FinishQuotaFor(1) };
                    Net.NoticeAll($"{robot.Name} is making {g.Name}: {Yield(g.Id)} ready on the deadline day.");
                    break;
                }

                case "stopmake":
                {
                    if (!allowed || r.Robot < 0 || r.Robot >= S.Robots.Count || S.Robots[r.Robot].Making == null) return;
                    S.Robots[r.Robot].Making = null;
                    break;
                }

                case "use":
                    if (r.Pos == null || r.Pos.Length < 3 || !Rules.On(r.GearId)) return;
                    GearUse.OnHost(r);
                    return; // nothing saved changes

                case "packup":
                    TrapItems.OnHost(r, sender);
                    return; // nothing saved changes

                case "beam":
                    // a ray gun's shot: everyone sees the beam
                    if (r.Pos != null && r.Pos.Length >= 6) Net.NoticeAllRaw(new Reply { Type = "beam", Item = r.GearId, Pos = r.Pos, Slot = r.Slot });
                    return;

                case "lamp":
                    Net.NoticeAllRaw(new Reply { Type = "lamp", NetId = (ulong)r.Slot, Slot = r.Value });
                    return;

                case "despawn":
                {
                    // an item used up for research that the game couldn't delete from the player's slot itself
                    if (ulong.TryParse(r.Name, out var did) && NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(did, out var dobj) && dobj.IsSpawned)
                    { dobj.Despawn(true); TestLog.Log("RESEARCH", $"despawned id={did}"); }
                    return;
                }

                case "spend":
                {
                    // the host keeps each gear item's real number of uses (it's what gets saved) and tells everyone
                    if (!ulong.TryParse(r.Name, out var nid) || !NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(nid, out var nobj)) return;
                    var gi = nobj.GetComponent<GearItem>();
                    if (gi == null) return;
                    if (gi.UsesLeft < 0) gi.UsesLeft = GearUse.UsesFor(gi.GearId, S.Progress(gi.GearId).DurationLevel);
#if DEBUG
                    if (!S.DebugUnlimited)
#endif
                    if (gi.UsesLeft != int.MaxValue) gi.UsesLeft = Mathf.Max(0, gi.UsesLeft - 1);
                    Net.NoticeAllRaw(new Reply { Type = "uses", NetId = nid, Slot = gi.UsesLeft });
                    return;
                }

                case "take":
                {
                    // free: one this robot made, picked up off its bench
                    var g = Catalog.Get(r.GearId);
                    if (g == null || !Rules.On(g.Id) || !AtCompany || string.IsNullOrEmpty(r.Player) || r.Robot < 0 || r.Robot >= S.Robots.Count) return;
                    var p = S.Progress(g.Id);
                    var ready = S.Robots[r.Robot].Ready;
                    if (!p.Unlocked || !ready.TryGetValue(g.Id, out var have) || have <= 0) return;
                    if (Rules.IsGlobal(g.Id) && !WouldImprove(r.Player, g))
                    {
                        Net.ReplyTo(sender, new Reply { Type = "notice", Text = $"The crew already has {g.Name}, and it's at least as good. This one stays on the bench for later." });
                        return;
                    }
                    if (have == 1) ready.Remove(g.Id); else ready[g.Id] = have - 1;
                    Give(r.Player, g, p);
                    Net.ReplyTo(sender, new Reply { Type = "notice", Text = $"You took {g.Name} ({DurationName(g, p.DurationLevel)})." });
                    break;
                }

                case "buy":
                {
                    // CRD STORE on the ship's terminal, from anywhere; it comes by dropship (the user, 2026-11-28)
                    if (!Shop.Buy(r, sender)) return;
                    break;
                }

                case "usekit":
                    if (!Kits.OnHost(r, sender)) return;
                    break;

                default: return;
            }
            Store.Save();
            Net.BroadcastState();
        }

        /// <summary>Gives a player a piece of gear at its current level and duration (replacing any they had).</summary>
        static void Give(string player, GearDef g, GearProgress p)
        {
            if (UsableItems.IsItemGear(g.Id) || g.SpawnItem != null)
            {
                // usable gear and weapons are real items: they appear at the player's feet
                var pl = StartOfRound.Instance?.allPlayerScripts?.FirstOrDefault(x => x != null && x.isPlayerControlled && Effects.PlayerKey(x) == player);
                var at = pl != null ? pl.transform.position : (StartOfRound.Instance?.elevatorTransform.position ?? Vector3.zero);
                if (g.SpawnItem != null)
                {
                    UsableItems.SpawnByName(g.SpawnItem, at);
                    for (int i = 0; i < g.SpawnExtraCount; i++) UsableItems.SpawnByName(g.SpawnExtra, at);
                }
                else UsableItems.SpawnFor(g.Id, at);
                return;
            }
            GiveEffect(player, g, p);
        }

        /// <summary>Turns passive gear on for a player (replacing any they had).</summary>
        internal static void GiveEffect(string player, GearDef g, GearProgress p)
        {
            var list = Store.S.EffectsOf(player);
            list.RemoveAll(e => e.GearId == g.Id);
            list.Add(NewEffect(g, p, FinishQuotaFor(1)));
        }

        /// <summary>Would turning this on now be stronger or last longer than what the player (or, if it's Global, the crew)
        /// has? Every game can answer.</summary>
        internal static bool WouldImprove(string player, GearDef g)
        {
            var fresh = NewEffect(g, Store.S.Progress(g.Id), Store.S.NextDeadline);
            return !Effects.Affecting(player, g.Id).Any(e => e.Level >= fresh.Level && Lasting(e) >= Lasting(fresh));
        }

        /// <summary>For comparing how long effects last: moons, then quotas, then permanent.</summary>
        internal static int Lasting(ActiveEffect e) => e.Permanent ? int.MaxValue : e.UntilQuota >= 0 ? 1000 + e.UntilQuota : e.MoonsLeft;

        static ActiveEffect NewEffect(GearDef g, GearProgress p, int nextDeadline)
        {
            var eff = new ActiveEffect { GearId = g.Id, Level = p.EffectLevel };
            int quotas = Quotas(g.Id, p.DurationLevel);
            if (quotas >= Permanent) eff.Permanent = true;
            else if (quotas <= 0) eff.MoonsLeft = 1;
            else eff.UntilQuota = nextDeadline + quotas - 1;
            return eff;
        }

        public static int Price(GearDef g, GearProgress p) =>
            Mathf.RoundToInt(g.BasePrice * (1 + 0.5f * Rules.Steps(g.Id, "duration", p.DurationLevel)) * Rules.Current.Price
                * (Rules.IsGlobal(g.Id) ? Rules.GlobalPriceNow : 1f));

        /// <summary>Host, when the ship lands or goes into orbit: count the players, for the price of Global upgrades.</summary>
        public static void CountPlayers()
        {
            if (!Net.IsHost || StartOfRound.Instance == null) return;
            int n = StartOfRound.Instance.connectedPlayersAmount + 1;
            TestLog.Log("SHOP", $"players_counted={n} before={Store.S.PricePlayers}");
            if (n == Store.S.PricePlayers) return;
            Store.S.PricePlayers = n;
            Store.Save(); Net.BroadcastState();
        }

        /// <summary>How many a production run makes: one per player in the lobby (TECH-TREE P1).</summary>
        public static int Yield() => Mathf.Max(1, StartOfRound.Instance != null ? StartOfRound.Instance.connectedPlayersAmount + 1 : 1);
        public static int Yield(string gearId) { var g = Catalog.Get(gearId); return Yield() + (g != null && Catalog.Has(g, "yield") ? ExtraYield(gearId, Store.S.Progress(gearId).YieldLevel) : 0); }

        /// <summary>What researching this track changes, in plain words, now -> after (the user, 2026-11-27: labels like
        /// "effect" didn't say what they meant). Also how many copies of the item it takes.</summary>
        public static string Explain(GearDef g, string track)
        {
            if (track == "repair") return "Turns the broken robot into a new research robot";
            if (track == "unlock") return g.Effect;
            var p = Store.S.Progress(g.Id);
            int level, have;
            string label;
            Func<int, string> at;
            switch (track)
            {
                case "effect":
                    level = p.EffectLevel; have = p.EffectCopies; label = "";
                    string At(int l) => g.DescribeLevel != null ? g.DescribeLevel(Rules.Effect(g.Id, l)) : "";
                    if (g.Vanilla != null && (At(level) == "" || At(level) == g.Effect)) { label = g.Effect + " "; at = l => $"level {l}"; }
                    else at = At;
                    break;
                case "duration":
                    level = p.DurationLevel; have = p.DurationCopies;
                    if (g.Id == "v_shotgun") { label = "Shells it holds: "; at = l => VanillaUpgrades.Shells(l).ToString(); }
                    else if (g.Vanilla != null) { label = "Battery, fuel or contents last (times as long): "; at = l => $"{VanillaUpgrades.Lasts(g, l):0.##}x"; }
                    else if (g.Look != null) { label = "Uses per item: "; at = l => UsesName(g.Id, l); }
                    else { label = "How long it lasts once bought: "; at = l => DurationName(g, l); }
                    break;
                case "yield":
                    level = p.YieldLevel; have = p.YieldCopies;
                    label = "How many you get per purchase or production run: "; at = l => (1 + ExtraYield(g.Id, l)).ToString();
                    break;
                case "cooldown":
                    level = p.CooldownLevel; have = p.CooldownCopies;
                    if (g.Battery > 0) { label = "Shots per battery charge: "; at = l => Weapons.Shots(g, l).ToString(); }
                    else if (g.Vanilla != null) { label = "How much faster it swings, reloads or works: "; at = l => $"{100 * (1 - VanillaUpgrades.TimeShare(g, l)):0.#}%"; }
                    else { label = "Wait between uses: "; at = l => $"{CooldownFor(g, l):0.##} s"; }
                    break;
                default: return "";
            }
            string now = at(level);
            // with a small gain, a step can change nothing you'd notice yet: say how many it takes
            int steps = 1;
            while (steps < 50 && at(level + steps) == now) steps++;
            string text = steps == 1 ? $"{label}{now} -> {at(level + 1)}"
                : steps < 50 ? $"{label}{now} -> {at(level + steps)} after {steps} steps"
                : $"{label}{now} (a very small step)";
            int need = CopiesNeeded(g.Id, track, track == "effect" ? level : level + 1);
            return need > 1 ? $"{text} ({have}/{need} copies so far)" : text;
        }

        public static string TrackName(string t) => t == "unlock" ? "unlock" : t == "effect" ? "improve effect" : t == "repair" ? "repair"
            : t == "yield" ? "improve yield" : t == "cooldown" ? "improve cooldown" : "improve duration";

        // ---------------- time passing ----------------
        /// <summary>Called on the host every couple of seconds.</summary>
        public static void Tick()
        {
            if (!Net.IsHost || TimeOfDay.Instance == null || !AfterFired()) return;
            bool changed = Store.S.NextDeadline != FinishQuotaFor(1);
            Store.S.NextDeadline = FinishQuotaFor(1);
            foreach (var robot in Store.S.Robots.ToList())   // a finished repair adds a robot to the list
            {
                var pr = robot.Current;
                if (pr == null || !QuotaReached(pr.FinishQuota)) continue;
                Complete(robot, pr);
                robot.Current = null;
                changed = true;
            }
            foreach (var robot in Store.S.Robots)
            {
                var mk = robot.Making;
                if (mk != null && !Rules.On(mk.GearId)) { robot.Making = mk = null; changed = true; } // turned off since it started
                if (mk == null || !QuotaReached(mk.FinishQuota)) continue;
                var g = Catalog.Get(mk.GearId);
                int n = Yield(mk.GearId);
                robot.Ready.TryGetValue(mk.GearId, out var have);
                robot.Ready[mk.GearId] = have + n;
                Net.NoticeAll($"{robot.Name} made {n} {g?.Name}. They're on its bench.", Store.S.Robots.IndexOf(robot), "Celebrate");
                if (mk.Repeat) mk.FinishQuota = FinishQuotaFor(1); else robot.Making = null;
                changed = true;
            }
            foreach (var list in Store.S.Players.Values)
                changed |= list.RemoveAll(e => e.UntilQuota >= 0 && QuotaReached(e.UntilQuota)) > 0;
            if (changed) { Store.Save(); Net.BroadcastState(); }
        }

        static void Complete(Robot robot, Project pr)
        {
            if (pr.Track == "repair")
            {
                var fixedBot = new Robot { Name = Names.Random(), Palette = string.IsNullOrEmpty(pr.Palette) ? "factory" : pr.Palette };
                Store.S.Robots.Add(fixedBot);
                Net.NoticeAll($"{robot.Name} repaired the broken robot! Meet {fixedBot.Name}.", Store.S.Robots.IndexOf(robot), "Celebrate");
                return;
            }
            var g = Catalog.Get(pr.GearId);
            var p = Store.S.Progress(pr.GearId);
            string what;
            if (pr.Track == "unlock") { p.Unlocked = true; what = $"{g.Name} is unlocked"; }
            else if (pr.Track == "effect")
            {
                p.EffectCopies++;
                int need = CopiesNeeded(g.Id, "effect", p.EffectLevel);
                if (p.EffectCopies >= need) { p.EffectLevel++; p.EffectCopies = 0; what = $"{g.Name} effect is now level {p.EffectLevel}"; }
                else what = $"{g.Name} effect: {p.EffectCopies}/{need} samples toward level {p.EffectLevel + 1}";
            }
            else if (pr.Track == "yield")
            {
                p.YieldCopies++;
                int need = CopiesNeeded(g.Id, "yield", p.YieldLevel + 1);
                if (p.YieldCopies >= need) { p.YieldLevel++; p.YieldCopies = 0; what = $"{g.Name} now comes {AtATime(g, p)} at a time"; }
                else what = $"{g.Name} yield: {p.YieldCopies}/{need} samples toward +{p.YieldLevel + 1}";
            }
            else if (pr.Track == "cooldown")
            {
                p.CooldownCopies++;
                int need = CopiesNeeded(g.Id, "cooldown", p.CooldownLevel + 1);
                if (p.CooldownCopies >= need)
                {
                    p.CooldownLevel++; p.CooldownCopies = 0;
                    what = g.Battery > 0 ? $"{g.Name} now gets {Weapons.Shots(g, p.CooldownLevel)} shots per charge" : $"{g.Name} now recharges in {CooldownFor(g, p.CooldownLevel):0.#} s";
                }
                else what = $"{g.Name} {(g.Battery > 0 ? "battery" : "cooldown")}: {p.CooldownCopies}/{need} samples toward the next level";
            }
            else
            {
                p.DurationCopies++;
                int need = CopiesNeeded(g.Id, "duration", p.DurationLevel + 1);
                if (p.DurationCopies >= need) { p.DurationLevel++; p.DurationCopies = 0; what = $"{g.Name} now {(UsableItems.IsItemGear(g.Id) ? "has " : "lasts ")}{DurationName(g, p.DurationLevel)}"; }
                else what = $"{g.Name} duration: {p.DurationCopies}/{need} samples toward {DurationName(g, p.DurationLevel + 1)}";
            }
            Net.NoticeAll($"{robot.Name} finished! {what}.", Store.S.Robots.IndexOf(robot), "Celebrate");
            TestLog.Log("RESEARCH", $"complete gear={g.Id} track={pr.Track} effect={p.EffectLevel} duration={p.DurationLevel} yield={p.YieldLevel} cooldown={p.CooldownLevel} unlocked={p.Unlocked}");
        }

        /// <summary>Ship left a moon. Clears cancel rights and counts down one-moon effects.</summary>
        public static void OnShipLeft(bool leftCompany)
        {
            if (!Net.IsHost) return;
            foreach (var r in Store.S.Robots) if (r.Current != null) r.Current.CancelAllowed = false;
            if (!leftCompany)
                foreach (var list in Store.S.Players.Values)
                {
                    foreach (var e in list) if (e.MoonsLeft > 0) e.MoonsLeft--;
                    list.RemoveAll(e => !e.Permanent && e.UntilQuota < 0 && e.MoonsLeft <= 0);
                }
            Store.Save(); Net.BroadcastState();
        }

        /// <summary>Host: once the game's count of quotas met has gone back to 0, everything that was kept gets the same number
        /// of quotas left as before (2026-11-29: end dates used to stay several quotas away). Returns false while the crew is
        /// being fired, when nothing should finish. If the game crashed partway through, this runs after the save is loaded:
        /// if the count didn't reset, the crew wasn't fired after all, so the dates don't move.</summary>
        static bool AfterFired()
        {
            int met = Store.S.FiredFrom;
            if (met < 0) return true;
            if (StartOfRound.Instance == null || StartOfRound.Instance.firingPlayersCutsceneRunning) return false;
            Store.S.FiredFrom = -1;
            if (met == 0 || QuotaIndex < met)
            {
                int Left(int end) => Mathf.Max(0, end - met);
                bool restart = Plugin.Config2.FiredResearch.Value == ResearchOnFiring.Restart;
                foreach (var r in Store.S.Robots)
                {
                    if (r.Current != null) r.Current.FinishQuota = restart ? 0 : Left(r.Current.FinishQuota);
                    if (r.Making != null) r.Making.FinishQuota = Left(r.Making.FinishQuota);
                }
                foreach (var e in Store.S.Players.Values.SelectMany(l => l))
                    if (e.UntilQuota >= 0) e.UntilQuota = Left(e.UntilQuota);
                Plugin.Log.LogInfo($"Fired after {met} quotas: end dates moved to match");
            }
            Store.Save(); Net.BroadcastState();
            return true;
        }

        public static void OnFired()
        {
            if (!Net.IsHost) return;
            var c = Plugin.Config2;
            if (!c.KeepUpgrades.Value) Store.S.Gear.Clear();
            if (!c.KeepGear.Value) Store.S.Players.Clear();
            CompanyStorage.OnFired();
            Delivery.OnFired();
            foreach (var r in Store.S.Robots)
            {
                if (r.Current == null) continue;
                if (c.FiredResearch.Value == ResearchOnFiring.Delete) r.Current = null;
            }
            // The game only sets its count of quotas met back to 0 about 25 s from now (in ResetShip). Moving the dates
            // before then could finish everything straight away, so AfterFired does it once the count has reset.
            Store.S.FiredFrom = QuotaIndex;
            Store.Save(); Net.BroadcastState();
        }

        // ---------------- helpers ----------------
        static NetworkObject SpawnScrapAtBench(int robot, string itemName, int value)
        {
            var item = StartOfRound.Instance?.allItemsList?.itemsList?.FirstOrDefault(i => i.itemName == itemName);
            if (item?.spawnPrefab == null) { Plugin.Log.LogWarning($"Can't return {itemName}: item not found"); return null; }
            var pos = (Stations.ScrapSpot(robot) ?? StartOfRound.Instance.localPlayerController.transform.position + Vector3.up) + Vector3.up * 0.1f;
            var go = UnityEngine.Object.Instantiate(item.spawnPrefab, pos, Quaternion.identity);
            var grab = go.GetComponent<GrabbableObject>();
            grab.fallTime = 0f;
            var no = go.GetComponent<NetworkObject>();
            no.Spawn();
            grab.SetScrapValue(value);
            RoundManager.Instance.SyncScrapValuesClientRpc(new NetworkObjectReference[] { no }, new[] { value });
            return no;
        }
    }
}
