using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    // Time passing: finishing projects and production, leaving a moon, getting fired. See Research.cs.
    internal static partial class Research
    {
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
                if (pr == null || pr.Done || !QuotaReached(pr.FinishQuota)) continue;
                changed = true;
                if (ConfirmAtRobot)
                {
                    // the user, 2026-12-04: you walk up to the robot to confirm a finished research, then see it celebrate
                    pr.Done = true; pr.CancelAllowed = false;
                    Net.NoticeAll(DoneNotice(robot));
                    if (pr.Track == "repair")
                        Plugin.Log.LogInfo($"Robot repair finished at {robot.Name} (robot {Store.S.Robots.IndexOf(robot)}): the new robot appears once someone walks up and confirms it there");
                    TestLog.Log("RESEARCH", $"done_waiting robot={Store.S.Robots.IndexOf(robot)} gear={pr.GearId} track={pr.Track}");
                    continue;
                }
                Complete(robot, pr);
                robot.Current = null;
            }
            foreach (var robot in Store.S.Robots)
            {
                var mk = robot.Making;
                // turned off since it started; or a passive upgrade from an old save, which is permanent now (the user, 2026-12-05)
                if (mk != null && (!Rules.On(mk.GearId) || Catalog.IsPassive(Catalog.Get(mk.GearId)))) { robot.Making = mk = null; changed = true; }
                foreach (var id in robot.Ready.Keys.Where(k => Catalog.IsPassive(Catalog.Get(k))).ToList()) { robot.Ready.Remove(id); changed = true; }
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

        /// <summary>Finished research waits at its robot until a player walks up and confirms it there (the user, 2026-12-04).
        /// Set to false to go back to results applying the moment research finishes, wherever the crew is.</summary>
        internal static bool ConfirmAtRobot = true;

        /// <summary>What everyone is told when a research finishes and is waiting to be confirmed (it doesn't say the result).</summary>
        internal static string DoneNotice(Robot robot) =>
            $"{robot.Name} finished its research! Walk up to it at the Company to see the result.";

        /// <summary>Host: a player confirmed a finished research at its robot. The result is applied now, and it celebrates.
        /// 0.18.2: every refusal is logged, with why.</summary>
        internal static bool Confirm(int index)
        {
            if (index < 0 || index >= Store.S.Robots.Count) { Plugin.Log.LogWarning($"Confirm at robot {index}: no such robot ({Store.S.Robots.Count} robots); nothing done"); return false; }
            var robot = Store.S.Robots[index];
            var pr = robot.Current;
            if (pr == null) { Plugin.Log.LogInfo($"Confirm at {robot.Name} (robot {index}): it has no research; nothing done"); return false; }
            if (!pr.Done) { Plugin.Log.LogInfo($"Confirm at {robot.Name} (robot {index}): {Describe(pr)} isn't finished yet ({DueText(pr)}); nothing done"); return false; }
            Complete(robot, pr);
            robot.Current = null;
            return true;
        }

        /// <summary>Host, when the crew is fired: research in progress follows the ResearchInProgress setting. Research that
        /// finished but wasn't confirmed at its robot yet counts as still in progress (the user, 2026-12-05, morning review Q6),
        /// so its result is never applied by the firing: Keep leaves it waiting at the robot to be confirmed, Restart starts
        /// its timer again, Delete removes it.</summary>
        internal static void FiredResearch(ResearchOnFiring how)
        {
            foreach (var r in Store.S.Robots)
            {
                if (r.Current == null) continue;
                if (how == ResearchOnFiring.Delete) r.Current = null;
                else if (how == ResearchOnFiring.Restart && r.Current.Done) r.Current.Done = false; // the new date is set in AfterFired
            }
        }

        static void Complete(Robot robot, Project pr)
        {
            if (pr.Track == "repair")
            {
                var fixedBot = new Robot { Name = Names.Random(), Palette = string.IsNullOrEmpty(pr.Palette) ? "factory" : pr.Palette };
                Store.S.Robots.Add(fixedBot);
                Plugin.Log.LogInfo($"Robot repair confirmed at {robot.Name}: new robot {fixedBot.Name} ({fixedBot.Palette}) added as robot {Store.S.Robots.Count - 1}; its station appears at the Company{(AtCompany ? " now" : " at the next visit")}");
                Net.NoticeAll($"{robot.Name} repaired the broken robot! Meet {fixedBot.Name}.", Store.S.Robots.IndexOf(robot), "Celebrate");
                return;
            }
            var g = Catalog.Get(pr.GearId);
            var p = Store.S.Progress(pr.GearId);
            string what;
            bool passive = Catalog.IsPassive(g);
            if (pr.Track == "unlock")
            {
                p.Unlocked = true;
                what = passive ? $"{g.Name} is researched: {g.DescribeLevel?.Invoke(Rules.Effect(g.Id, p.EffectLevel)) ?? g.Effect} for the whole crew, for the rest of the game"
                    : $"{g.Name} is unlocked";
            }
            else if (pr.Track == "effect")
            {
                p.EffectCopies++;
                int need = CopiesNeeded(g.Id, "effect", p.EffectLevel);
                if (p.EffectCopies >= need)
                {
                    p.EffectLevel++; p.EffectCopies = 0;
                    what = passive ? $"{g.Name} is now level {p.EffectLevel} for the whole crew, for good" : $"{g.Name} effect is now level {p.EffectLevel}";
                }
                else what = $"{g.Name} effect: {p.EffectCopies}/{need} samples toward level {p.EffectLevel + 1}";
            }
            else if (pr.Track == "yield")
            {
                p.YieldCopies++;
                int need = CopiesNeeded(g.Id, "yield", p.YieldLevel + 1);
                if (p.YieldCopies >= need) { p.YieldLevel++; p.YieldCopies = 0; what = $"{g.Name} now costs {Price(g, p)} credits"; }
                else what = $"{g.Name} price: {p.YieldCopies}/{need} samples toward the next drop";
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

        /// <summary>A project in a log line: "Robot repair (repair)".</summary>
        static string Describe(Project pr) => $"{Catalog.Get(pr.GearId)?.Name ?? pr.GearId} ({pr.Track})";

        /// <summary>When a project is due, for the log: its deadline against today's.</summary>
        static string DueText(Project pr) =>
            $"due on the deadline day of quota {pr.FinishQuota + 1}; now quota {QuotaIndex + 1}, {(IsDeadlineDay ? "deadline day" : $"{TimeOfDay.Instance?.daysUntilDeadline} day(s) to the deadline")}";

        /// <summary>Host, once per Company landing (0.18.2): one log line per robot with research, saying whether it's
        /// waiting to be confirmed or when it's due, so a log shows why something did or didn't finish.</summary>
        internal static void LogStatusAtCompany()
        {
            if (!Net.IsHost || Store.S == null) return;
            for (int i = 0; i < Store.S.Robots.Count; i++)
            {
                var r = Store.S.Robots[i];
                if (r.Current == null) continue;
                Plugin.Log.LogInfo($"At the Company, {r.Name} (robot {i}): {Describe(r.Current)} " +
                    (r.Current.Done ? "is finished and waits to be confirmed at the robot" : $"is still running, {DueText(r.Current)}"));
            }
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
            CompanyShelves.OnFired(); // 0.20.8
            Delivery.OnFired();
            FiredResearch(c.FiredResearch.Value);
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
