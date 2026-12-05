using System;
using System.Collections;
using System.Diagnostics;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CompanyRnD
{
    /// <summary>Stored items after a real crash, or really quitting (tools/reload_test.sh). It takes two launches.
    /// --rnd-reload-crash and --rnd-reload-quit start a new throwaway save, set things up and then end the game in the middle
    /// of a visit to the Company, keeping the save. --rnd-reload-check loads that save and counts everything, then deletes it.
    /// The game doesn't save the ship's items during a visit, so everything should go back to where it was in orbit.</summary>
    internal static partial class SelfTest
    {
        static bool HasFlag(string f) => Environment.GetCommandLineArgs().Any(a => a.Equals(f, StringComparison.OrdinalIgnoreCase));
        internal static bool ReloadCrash => HasFlag("--rnd-reload-crash");
        internal static bool ReloadQuit => HasFlag("--rnd-reload-quit");
        internal static bool ReloadCheck => HasFlag("--rnd-reload-check");
        /// <summary>The second one is on deadline day, with Restart: the usual time to be fired, and when things could finish early.</summary>
        internal static bool FiredOnDeadline => HasFlag("--rnd-reload-fired-deadline");
        internal static bool ReloadFired => HasFlag("--rnd-reload-fired") || FiredOnDeadline;
        internal static bool Reload => ReloadCrash || ReloadQuit || ReloadCheck || ReloadFired;

        static bool keepSave;   // the next launch needs it

        // Stored at the Company: A and B. In the ship at the last save: C, with 2 uses left.
        static string ItemA => UsableItems.CoreName;
        static string ItemB => UsableItems.ThrusterName;
        static string ItemC => Catalog.Get("recall").Name;

        /// <summary>Where each copy of an item is, so a lost or doubled one can't be missed.</summary>
        static string Where(string item)
        {
            var all = Object.FindObjectsOfType<GrabbableObject>().Where(g => g.itemProperties != null && g.itemProperties.itemName == item && g.NetworkObject != null && g.NetworkObject.IsSpawned).ToList();
            int ship = all.Count(g => g.isInShipRoom);
            return $"{ship} in the ship, {all.Count - ship} outside";
        }

        static IEnumerator ReloadSetup()
        {
            var sor = StartOfRound.Instance;
            Check("reload: it's a new save", () => StoredOnDisk().Count == 0 && Where(ItemA) == "0 in the ship, 0 outside" && Where(ItemC) == "0 in the ship, 0 outside" ? null : $"stored {StoredNames(StoredOnDisk())}; {ItemA}: {Where(ItemA)}; {ItemC}: {Where(ItemC)}");
            var made = DebugCommands.SpawnInShip(ItemC, 1, quiet: true);
            yield return new WaitForSecondsRealtime(3f);
            var c = made.FirstOrDefault()?.GetComponent<GearItem>();
            if (c == null) { Fail("reload: put C in the ship", "couldn't"); Finish(); yield break; }
            c.UsesLeft = 2;

            // first visit: leave A and B outside
            yield return BackToCompany();
            if (!WikiSpot(out var spot)) { Fail("reload: a clear spot", "none found"); Finish(); yield break; }
            UsableItems.SpawnByName(ItemA, spot + Vector3.left);
            UsableItems.SpawnByName(ItemB, spot + Vector3.right);
            yield return new WaitForSecondsRealtime(3f);
            yield return LeaveMoon("the Company (reload, first visit)");
            yield return new WaitForSecondsRealtime(5f);
            string both = $"[{ItemA}, {ItemB}]";
            Check("reload: A and B are saved in orbit", () => StoredNames(StoredOnDisk()) == both ? null : StoredNames(StoredOnDisk()));

            // second visit: swap A and C over, which the game doesn't save
            yield return BackToCompany();
            Check("reload: A and B came back, and C is in the ship", () => Where(ItemA) == "0 in the ship, 1 outside" && Where(ItemB) == "0 in the ship, 1 outside" && Where(ItemC) == "1 in the ship, 0 outside"
                ? null : $"A: {Where(ItemA)}; B: {Where(ItemB)}; C: {Where(ItemC)}");
            var a = Outside(ItemA);
            c = Object.FindObjectsOfType<GearItem>().FirstOrDefault(g => g.itemProperties.itemName == ItemC && g.isInShipRoom);
            if (a == null || c == null) { Fail("reload: swap A and C", "one is missing"); Finish(); yield break; }
            a.transform.SetParent(sor.elevatorTransform, true);
            a.transform.position = sor.elevatorTransform.position + sor.elevatorTransform.rotation * new Vector3(-1f, 0.5f, -5f);
            a.isInShipRoom = a.isInElevator = true;
            c.transform.SetParent(RoundManager.Instance.spawnedScrapContainer, true);
            c.transform.position = spot + Vector3.forward;
            c.isInShipRoom = c.isInElevator = false;
            yield return new WaitForSecondsRealtime(1f);
            Store.Save(); // the mod saves its file often, such as when research changes
            Check("reload: swapped over, with one of each", () => Where(ItemA) == "1 in the ship, 0 outside" && Where(ItemC) == "0 in the ship, 1 outside" ? null : $"A: {Where(ItemA)}; C: {Where(ItemC)}");
            Check("no Company R&D errors in the log", () => errors.Count == 0 ? null : $"{errors.Count} error(s); first: {errors[0]}");
            if (failed > 0) { Finish(); yield break; }

            keepSave = true;
            if (ReloadCrash)
            {
                WriteResults();
                yield return new WaitForSecondsRealtime(1f);
                Process.GetCurrentProcess().Kill(); // a real crash: nothing gets to save or tidy up, and only this game is ended
                yield break;
            }
            // the same as choosing to leave in the menu
            Plugin.Log.LogInfo("[SELFTEST] leaving the game, as the menu does");
            GameNetworkManager.Instance.Disconnect();
            for (float t = 0; t < 30 && Object.FindObjectOfType<MenuManager>() == null; t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);
            Check("reload: back at the main menu", () => Object.FindObjectOfType<MenuManager>() != null ? null : "it never came up");
            Finish();
        }

        static IEnumerator ReloadCheckRun()
        {
            // C was in the ship, and A and B were at the Company. Whatever was done during the visit is undone
            string both = $"[{ItemA}, {ItemB}]";
            Check("after loading: A and B are still in the saved list", () => StoredNames(StoredOnDisk()) == both ? null : StoredNames(StoredOnDisk()));
            Check("after loading, in orbit: only C is in the ship", () => Where(ItemC) == "1 in the ship, 0 outside" && Where(ItemA) == "0 in the ship, 0 outside" && Where(ItemB) == "0 in the ship, 0 outside"
                ? null : $"A: {Where(ItemA)}; B: {Where(ItemB)}; C: {Where(ItemC)}");
            Check("after loading: C still has 2 uses", () =>
            {
                var c = Object.FindObjectsOfType<GearItem>().FirstOrDefault(g => g.itemProperties.itemName == ItemC);
                return c == null ? "it's gone" : c.UsesLeft == 2 ? null : $"{c.UsesLeft} uses";
            });
            yield return BackToCompany();
            Check("after loading, at the Company: A and B are outside, C is in the ship, and there's one of each", () =>
                Where(ItemA) == "0 in the ship, 1 outside" && Where(ItemB) == "0 in the ship, 1 outside" && Where(ItemC) == "1 in the ship, 0 outside" ? null : $"A: {Where(ItemA)}; B: {Where(ItemB)}; C: {Where(ItemC)}");
            yield return LeaveMoon("the Company (after loading)");
            yield return new WaitForSecondsRealtime(5f);
            Check("after loading, back in orbit: the list still has A and B", () => StoredNames(StoredOnDisk()) == both ? null : StoredNames(StoredOnDisk()));
            Check("no Company R&D errors in the log", () => errors.Count == 0 ? null : $"{errors.Count} error(s); first: {errors[0]}");
            Finish();
        }

        /// <summary>Being fired, with the default settings (the game's own way to eject the crew runs the same sequence).
        /// Stored items should be kept, and the ship's items lost. Projects, robots' jobs and quota effects should have as many
        /// quotas left as before, and none of them should finish while the crew is being fired. Restart starts projects again.</summary>
        static IEnumerator FiredRun()
        {
            var sor = StartOfRound.Instance;
            string both = $"[{ItemA}, {ItemB}]";
            Check("fired: the settings are the defaults", () => Plugin.Config2.KeepScrap.Value && Plugin.Config2.KeepGear.Value && Plugin.Config2.KeepUpgrades.Value
                && Plugin.Config2.FiredResearch.Value == ResearchOnFiring.Keep ? null : "they've been changed");
            yield return BackToCompany();
            if (!WikiSpot(out var spot)) { Fail("fired: a clear spot", "none found"); Finish(); yield break; }
            UsableItems.SpawnByName(ItemA, spot + Vector3.left);
            UsableItems.SpawnByName(ItemB, spot + Vector3.right);
            yield return new WaitForSecondsRealtime(3f);
            yield return LeaveMoon("the Company (fired)");
            yield return new WaitForSecondsRealtime(5f);
            Check("fired: A and B are stored first", () => StoredNames(StoredOnDisk()) == both ? null : StoredNames(StoredOnDisk()));
            DebugCommands.SpawnInShip(ItemC, 1, quiet: true);
            yield return new WaitForSecondsRealtime(3f);
            Check("fired: C is in the ship first", () => Where(ItemC) == "1 in the ship, 0 outside" ? null : Where(ItemC));

            // five quotas met, with a project, a robot's job and a quota effect all due at this quota's deadline
            NeverFired();
            TimeOfDay.Instance.timesFulfilledQuota = 5;
            if (FiredOnDeadline)
            {
                Plugin.Config2.FiredResearch.ConfigFile.SaveOnConfigSet = false; // only for this run, not in the profile's settings file
                Plugin.Config2.FiredResearch.Value = ResearchOnFiring.Restart;
                TimeOfDay.Instance.timeUntilDeadline = 0f;
                TimeOfDay.Instance.UpdateProfitQuotaCurrentTime();
                yield return new WaitForSecondsRealtime(1f);
                Check("fired: it's deadline day", () => Research.IsDeadlineDay ? null : $"{TimeOfDay.Instance.daysUntilDeadline} days left");
            }
            int due = Research.FinishQuotaFor(1), left = due - 5; // on deadline day, new things finish at the next one
            Store.S.Robots[0].Making = null;
            Store.S.Robots[0].Current = new Project { GearId = "plating", Track = "unlock", InputItem = "Metal sheet", FinishQuota = due };
            var second = new Robot { Name = "Second", Making = new Production { GearId = "flare", FinishQuota = due } };
            Store.S.Robots.Add(second);
            // finished but not confirmed: counts as research in progress (the user, 2026-12-05, Q6)
            var ug = UnconfirmedGear();
            var third = ug == null ? null : new Robot { Name = "Third", Current = new Project { GearId = ug.Id, Track = "unlock", InputItem = ug.Items[0], FinishQuota = 4, Done = true } };
            if (third != null) Store.S.Robots.Add(third);
            var effect = new ActiveEffect { GearId = "plating", Level = 1, UntilQuota = due };
            Store.S.EffectsOf(MyKey).Add(effect);
            Store.S.EffectsOf(MyKey).Add(new ActiveEffect { GearId = "featherfall", Level = 1, UntilQuota = 7 });
            Store.Save();
            yield return new WaitForSecondsRealtime(1f);
            Check("fired: the quotas and end dates are set up", () => Research.QuotaIndex == 5 && due == (FiredOnDeadline ? 6 : 5) && Store.S.Robots[0].Current != null && second.Making != null
                && Store.S.EffectsOf(MyKey).Contains(effect) ? null : $"quotas {Research.QuotaIndex}, due {due}");

            sor.ManuallyEjectPlayersServerRpc();
            yield return new WaitForSecondsRealtime(3f);
            Check("fired: it has started", () => sor.firingPlayersCutsceneRunning ? null : "it hasn't");
            bool early = false; float resetAt = -1f, began = Time.realtimeSinceStartup;
            for (float t = 0; t < 90 && (sor.firingPlayersCutsceneRunning || !sor.inShipPhase); t += 0.5f)
            {
                early |= Store.S.Robots[0].Current == null || second.Making == null || second.Ready.Count > 0 || !Store.S.EffectsOf(MyKey).Contains(effect);
                if (resetAt < 0f && Research.QuotaIndex == 0) resetAt = Time.realtimeSinceStartup - began;
                yield return new WaitForSecondsRealtime(0.5f);
            }
            Note($"fired: the count went back to 0 after about {resetAt + 3f:0} s");
            Check("fired: nothing finished while the crew was being fired", () => early ? "something did" : null);
            yield return new WaitForSecondsRealtime(8f);
            Check("fired: it has finished, and the crew is back in orbit", () => !sor.firingPlayersCutsceneRunning && sor.inShipPhase ? null : "it's still going");
            Check("fired: the game's number of quotas met goes back to 0", () => Research.QuotaIndex == 0 ? null : $"it's {Research.QuotaIndex}");
            Check("fired: the ship's items are lost", () => Where(ItemC) == "0 in the ship, 0 outside" ? null : Where(ItemC));
            Check("fired: the saved list still has A and B", () => StoredNames(StoredOnDisk()) == both ? null : StoredNames(StoredOnDisk()));
            var r0 = Store.S.Robots.FirstOrDefault(); var r1 = Store.S.Robots.FirstOrDefault(r => r.Name == "Second");
            var e = Store.S.EffectsOf(MyKey).FirstOrDefault(x => x.GearId == "plating");
            Note($"fired: quotas met {Research.QuotaIndex}. Due at: project {r0?.Current?.FinishQuota.ToString() ?? "gone"}, robot's job {r1?.Making?.FinishQuota.ToString() ?? "gone"}, effect {e?.UntilQuota.ToString() ?? "gone"}");
            var f = Store.S.EffectsOf(MyKey).FirstOrDefault(x => x.GearId == "featherfall");
            int want = FiredOnDeadline ? 0 : left; // Restart: the first deadline day
            Check($"fired: the project is now due at {want}", () => r0?.Current == null ? "it's gone" : r0.Current.FinishQuota == want ? null : $"it's {r0.Current.FinishQuota}");
            Check($"fired: the robot's job is now due at {left}, and nothing has been made", () => r1?.Making == null ? "it's gone" : r1.Ready.Count > 0 ? "it made something" : r1.Making.FinishQuota == left ? null : $"it's {r1.Making.FinishQuota}");
            Check($"fired: the effect now lasts until {left}", () => e == null ? "it's gone" : e.UntilQuota == left ? null : $"it's {e.UntilQuota}");
            Check("fired: the longer effect still has 2 quotas left", () => f == null ? "it's gone" : f.UntilQuota == 2 ? null : $"it's {f.UntilQuota}");
            if (third != null)
                Check($"fired: the finished but unconfirmed research isn't applied, and {(FiredOnDeadline ? "starts again (Restart)" : "still waits to be confirmed (Keep)")}", () =>
                {
                    var t3 = Store.S.Robots.FirstOrDefault(r => r.Name == "Third");
                    if (Store.S.Progress(ug.Id).Unlocked) return "the result was applied";
                    if (t3?.Current == null) return "it's gone";
                    return FiredOnDeadline ? (!t3.Current.Done && t3.Current.FinishQuota == 0 ? null : $"done={t3.Current.Done} due={t3.Current.FinishQuota}")
                        : t3.Current.Done ? null : "it's no longer waiting";
                });
            Check("fired: the dates only move once", () => Store.S.FiredFrom == -1 ? null : $"it's still waiting ({Store.S.FiredFrom})");
            var file = Newtonsoft.Json.JsonConvert.DeserializeObject<SaveState>(System.IO.File.ReadAllText(System.IO.Path.Combine(Application.persistentDataPath, "CompanyRnD", SaveName + ".json")));
            Check("fired: the new dates are saved", () => file.Robots[0].Current?.FinishQuota == want && file.FiredFrom == -1 ? null : $"{file.Robots[0].Current?.FinishQuota}, {file.FiredFrom}");

            // a crash partway through: if the count didn't reset, they weren't fired, and if it did, the dates still move
            effect.UntilQuota = 9; e.UntilQuota = 9;
            Store.S.FiredFrom = 0 + Research.QuotaIndex + 4;
            TimeOfDay.Instance.timesFulfilledQuota = 4;
            Research.Tick();
            Check("fired: after a crash before the count reset, the dates stay the same", () => e.UntilQuota == 9 && Store.S.FiredFrom == -1 ? null : $"{e.UntilQuota}, {Store.S.FiredFrom}");
            TimeOfDay.Instance.timesFulfilledQuota = 0;
            Store.S.FiredFrom = 4;
            Research.Tick();
            Check("fired: after a crash once it had reset, the dates move", () => e.UntilQuota == 5 && Store.S.FiredFrom == -1 ? null : $"{e.UntilQuota}, {Store.S.FiredFrom}");

            yield return BackToCompany();
            Check("fired: A and B are still at the Company, with one of each", () => Where(ItemA) == "0 in the ship, 1 outside" && Where(ItemB) == "0 in the ship, 1 outside"
                ? null : $"A: {Where(ItemA)}; B: {Where(ItemB)}");
            yield return LeaveMoon("the Company (after being fired)");
            yield return new WaitForSecondsRealtime(5f);
            Check("fired: the next save still has A and B", () => StoredNames(StoredOnDisk()) == both ? null : StoredNames(StoredOnDisk()));
            Check("no Company R&D errors in the log", () => errors.Count == 0 ? null : $"{errors.Count} error(s); first: {errors[0]}");
            Finish();
        }
    }
}
