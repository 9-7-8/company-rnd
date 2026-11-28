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

        public static int CopiesNeeded(int step) =>
            Mathf.Max(1, Mathf.RoundToInt(Mathf.Pow(Mathf.Max(1f, Plugin.Config2.CostCurveBase.Value), step - 1)));


        public const int MaxYield = int.MaxValue; // no cap: each step just costs more

        /// <summary>Seconds between uses of a usable item: 30% shorter per level, never under 1 s (TECH-TREE L3).</summary>
        public static float CooldownFor(GearDef g, int level) => Mathf.Max(1f, (g?.Cooldown ?? 10f) * Mathf.Pow(0.7f, level));

        /// <summary>Duration in words; usable gear counts uses instead.</summary>
        public static string DurationName(GearDef g, int level) =>
            g != null && g.Look != null && g.Battery <= 0 ? UsesName(level) : DurationName(level);
        public static string UsesName(int level) { int u = GearUse.UsesFor(level); return u == int.MaxValue ? "unlimited uses" : u == 1 ? "1 use" : $"{u} uses"; }

        public static string DurationName(int level) =>
            level <= 0 ? "one moon" : level == 1 ? "one quota" : level <= 10 ? $"{level} quotas" : "permanent";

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
                    if (robot.Busy || g == null || !Catalog.Feeds(g, r.Item)) return;
                    var p = S.Progress(g.Id);
                    if (g.Id == "robot") { if (r.Track != "repair") return; }
                    else
                    {
                        if (g.Vanilla != null) { if (r.Track == "unlock") return; }           // vanilla gear needs no unlock
                        else if (r.Track == "unlock" ? p.Unlocked : !p.Unlocked) return;
                        if (g.Vanilla != null && r.Track == "duration" && p.DurationLevel >= VanillaUpgrades.MaxDuration) return;
                        if (g.Vanilla != null && r.Track == "cooldown" && p.CooldownLevel >= VanillaUpgrades.MaxCooldown) return;
                        if (r.Track == "unlock" && g.Requires != null && !S.Progress(g.Requires).Unlocked) return;
                        if (r.Track == "effect" && g.MaxEffect > 0 && p.EffectLevel >= g.MaxEffect) return;
                        if (r.Track == "duration" && p.DurationLevel >= 11) return;
                        if (r.Track != "unlock" && !Catalog.Has(g, r.Track)) return;
                        if (r.Track == "yield" && p.YieldLevel >= MaxYield) return;
                        if (r.Track == "cooldown" && g.Vanilla == null && (g.Battery > 0 ? p.CooldownLevel >= Weapons.MaxBatteryLevel : CooldownFor(g, p.CooldownLevel) <= 1f)) return;
                    }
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
                    var p = S.Progress(g.Id);
                    if (g.Id == "robot") { if (r.Track != "repair") return; }
                    else if (g.Vanilla != null) { if (r.Track == "unlock" || !Catalog.Has(g, r.Track)) return; }
                    else if (r.Track == "unlock") { if (p.Unlocked || (g.Requires != null && !S.Progress(g.Requires).Unlocked)) return; }
                    else if (!p.Unlocked || !Catalog.Has(g, r.Track)) return;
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
                    if (robot.Busy || g == null || g.Id == "robot" || !S.Progress(g.Id).Unlocked) return;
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
                    if (r.Pos == null || r.Pos.Length < 3) return;
                    GearUse.OnHost(r);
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
                    if (gi.UsesLeft < 0) gi.UsesLeft = GearUse.UsesFor(S.Progress(gi.GearId).DurationLevel);
                    if (gi.UsesLeft != int.MaxValue && !S.DebugUnlimited) gi.UsesLeft = Mathf.Max(0, gi.UsesLeft - 1);
                    Net.NoticeAllRaw(new Reply { Type = "uses", NetId = nid, Slot = gi.UsesLeft });
                    return;
                }

                case "take":
                {
                    // free: one this robot made, picked up off its bench
                    var g = Catalog.Get(r.GearId);
                    if (g == null || !AtCompany || string.IsNullOrEmpty(r.Player) || r.Robot < 0 || r.Robot >= S.Robots.Count) return;
                    var p = S.Progress(g.Id);
                    var ready = S.Robots[r.Robot].Ready;
                    if (!p.Unlocked || !ready.TryGetValue(g.Id, out var have) || have <= 0) return;
                    if (have == 1) ready.Remove(g.Id); else ready[g.Id] = have - 1;
                    Give(r.Player, g, p);
                    Net.ReplyTo(sender, new Reply { Type = "notice", Text = $"You took {g.Name} ({DurationName(g, p.DurationLevel)})." });
                    break;
                }

                case "buy":
                {
                    // or pay ship credits for one right now (the user, 2026-11-27: both ways)
                    var g = Catalog.Get(r.GearId);
                    var term = UnityEngine.Object.FindObjectOfType<Terminal>();
                    if (g == null || term == null || !AtCompany || string.IsNullOrEmpty(r.Player)) return;
                    var p = S.Progress(g.Id);
                    int price = Price(g, p);
                    if (!p.Unlocked || term.groupCredits < price) return;
                    TestLog.Log("RESEARCH", $"buy gear={g.Id} price={price} credits_before={term.groupCredits}");
                    term.groupCredits -= price;
                    term.SyncGroupCreditsClientRpc(term.groupCredits, term.numberOfItemsInDropship);
                    int n = Catalog.Has(g, "yield") ? 1 + p.YieldLevel : 1;
                    for (int i = 0; i < n; i++) Give(r.Player, g, p);
                    Net.ReplyTo(sender, new Reply { Type = "notice", Text = $"Bought {(n > 1 ? n + " " : "")}{g.Name} for {price} credits ({DurationName(g, p.DurationLevel)})." });
                    break;
                }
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
            var list = Store.S.EffectsOf(player);
            list.RemoveAll(e => e.GearId == g.Id);
            var eff = new ActiveEffect { GearId = g.Id, Level = p.EffectLevel };
            if (p.DurationLevel >= 11) eff.Permanent = true;
            else if (p.DurationLevel == 0) eff.MoonsLeft = 1;
            else eff.UntilQuota = FinishQuotaFor(p.DurationLevel);
            list.Add(eff);
        }

        public static int Price(GearDef g, GearProgress p) =>
            Mathf.RoundToInt(g.BasePrice * (1 + 0.5f * p.DurationLevel) * Plugin.Config2.PriceMultiplier.Value);

        /// <summary>How many a production run makes: one per player in the lobby (TECH-TREE P1).</summary>
        public static int Yield() => Mathf.Max(1, StartOfRound.Instance != null ? StartOfRound.Instance.connectedPlayersAmount + 1 : 1);
        public static int Yield(string gearId) { var g = Catalog.Get(gearId); return Yield() + (g != null && Catalog.Has(g, "yield") ? Store.S.Progress(gearId).YieldLevel : 0); }

        /// <summary>What researching this track changes, in plain words, now -> after (the user, 2026-11-27: labels like
        /// "effect" didn't say what they meant). Also how many copies of the item it takes.</summary>
        public static string Explain(GearDef g, string track)
        {
            var p = Store.S.Progress(g.Id);
            string Copies(int have, int need) => need > 1 ? $" ({have}/{need} copies so far)" : "";
            switch (track)
            {
                case "repair": return "Turns the broken robot into a new research robot";
                case "unlock": return g.Effect;
                case "effect":
                {
                    string now = g.DescribeLevel != null ? g.DescribeLevel(p.EffectLevel) : "", next = g.DescribeLevel != null ? g.DescribeLevel(p.EffectLevel + 1) : "";
                    if (g.Vanilla != null && (string.IsNullOrEmpty(now) || now == g.Effect)) return $"{g.Effect} (level {p.EffectLevel} -> {p.EffectLevel + 1})" + Copies(p.EffectCopies, CopiesNeeded(p.EffectLevel));
                    return $"{now} -> {next}" + Copies(p.EffectCopies, CopiesNeeded(p.EffectLevel));
                }
                case "duration":
                {
                    int need = CopiesNeeded(p.DurationLevel + 1);
                    if (g.Id == "v_shotgun") return $"Shells it holds: {2 + p.DurationLevel} -> {3 + p.DurationLevel}" + Copies(p.DurationCopies, need);
                    if (g.Vanilla != null) return $"Battery, fuel or contents last {VanillaUpgrades.Lasts(g, p.DurationLevel):0.#}x -> {VanillaUpgrades.Lasts(g, p.DurationLevel + 1):0.#}x as long" + Copies(p.DurationCopies, need);
                    if (g.Look != null) return $"Uses per item: {UsesName(p.DurationLevel)} -> {UsesName(p.DurationLevel + 1)}" + Copies(p.DurationCopies, need);
                    return $"How long it lasts once bought: {DurationName(p.DurationLevel)} -> {DurationName(p.DurationLevel + 1)}" + Copies(p.DurationCopies, need);
                }
                case "yield":
                    return $"How many you get per purchase or production run: {1 + p.YieldLevel} -> {2 + p.YieldLevel}" + Copies(p.YieldCopies, CopiesNeeded(p.YieldLevel + 1));
                case "cooldown":
                {
                    int need = CopiesNeeded(p.CooldownLevel + 1);
                    if (g.Battery > 0) return $"Shots per battery charge: {Weapons.Shots(g, p.CooldownLevel)} -> {Weapons.Shots(g, p.CooldownLevel + 1)}" + Copies(p.CooldownCopies, need);
                    if (g.Vanilla != null) return $"Swings, reloads or works {Math.Round(100 * (1 - VanillaUpgrades.TimeShare(p.CooldownLevel)))}% -> {Math.Round(100 * (1 - VanillaUpgrades.TimeShare(p.CooldownLevel + 1)))}% faster" + Copies(p.CooldownCopies, need);
                    return $"Wait between uses: {CooldownFor(g, p.CooldownLevel):0.#} s -> {CooldownFor(g, p.CooldownLevel + 1):0.#} s" + Copies(p.CooldownCopies, need);
                }
            }
            return "";
        }

        public static string TrackName(string t) => t == "unlock" ? "unlock" : t == "effect" ? "improve effect" : t == "repair" ? "repair"
            : t == "yield" ? "improve yield" : t == "cooldown" ? "improve cooldown" : "improve duration";

        // ---------------- time passing ----------------
        /// <summary>Called on the host every couple of seconds.</summary>
        public static void Tick()
        {
            if (!Net.IsHost || TimeOfDay.Instance == null) return;
            bool changed = false;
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
                int need = CopiesNeeded(p.EffectLevel);
                if (p.EffectCopies >= need) { p.EffectLevel++; p.EffectCopies = 0; what = $"{g.Name} effect is now level {p.EffectLevel}"; }
                else what = $"{g.Name} effect: {p.EffectCopies}/{need} samples toward level {p.EffectLevel + 1}";
            }
            else if (pr.Track == "yield")
            {
                p.YieldCopies++;
                int need = CopiesNeeded(p.YieldLevel + 1);
                if (p.YieldCopies >= need) { p.YieldLevel++; p.YieldCopies = 0; what = $"{g.Name} now comes {1 + p.YieldLevel} at a time"; }
                else what = $"{g.Name} yield: {p.YieldCopies}/{need} samples toward +{p.YieldLevel + 1}";
            }
            else if (pr.Track == "cooldown")
            {
                p.CooldownCopies++;
                int need = CopiesNeeded(p.CooldownLevel + 1);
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
                int need = CopiesNeeded(p.DurationLevel + 1);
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

        public static void OnFired()
        {
            if (!Net.IsHost) return;
            var c = Plugin.Config2;
            if (!c.KeepUpgrades.Value) Store.S.Gear.Clear();
            if (!c.KeepGear.Value) Store.S.Players.Clear();
            CompanyStorage.OnFired();
            foreach (var r in Store.S.Robots)
            {
                if (r.Current == null) continue;
                if (c.FiredResearch.Value == ResearchOnFiring.Delete) r.Current = null;
                else if (c.FiredResearch.Value == ResearchOnFiring.Restart) r.Current.FinishQuota = 0; // quota count resets to 0 when fired
            }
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
