using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Automated self-test. Only runs when the game is started with --rnd-selftest (tools/selftest.sh does that
    /// with the HomeBase-dev profile). It picks LAN, hosts a game on a throwaway save ("RnDSelfTest", deleted again),
    /// runs scripted checks in orbit and at the Company, writes BepInEx/CompanyRnD-selftest.txt and quits the game.
    /// It checks what a script can: state, saves, spawns, research steps, errors in the log. Looks and feel still need
    /// a person.</summary>
    internal static partial class SelfTest
    {
        public const string Flag = "--rnd-selftest";
        const string SaveName = "RnDSelfTest";
        const float Deadline = 900f;   // seconds: whatever happens, write the results and quit by then

        public static bool Requested => Environment.GetCommandLineArgs().Any(a => a.Equals(Flag, StringComparison.OrdinalIgnoreCase));

        static readonly List<string> results = new List<string>();
        static readonly List<string> errors = new List<string>();
        static int passed, failed;
        static bool finished;
        static MonoBehaviour host;

        static string ResultsPath => Path.Combine(BepInEx.Paths.BepInExRootPath, "CompanyRnD-selftest.txt");

        public static void Start(MonoBehaviour runner)
        {
            if (!Requested) return;
            host = runner;
            Application.logMessageReceived += OnLog;
            try { File.WriteAllText(ResultsPath, $"RUNNING {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n"); } catch { /* a missing results file is itself the failure the test runner reports */ }
            runner.StartCoroutine(Run());
            runner.StartCoroutine(Watchdog());
            Plugin.Log.LogInfo("[SELFTEST] started");
        }

        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception) return;
            if (msg.Contains("[SELFTEST]")) return;
            bool ours = msg.Contains("Company R&D") || msg.Contains("CompanyRnD") || (stack != null && stack.Contains("CompanyRnD."));
            if (ours && errors.Count < 50) errors.Add($"{type}: {msg.Split('\n')[0]} | {(stack ?? "").Split('\n').FirstOrDefault(l => l.Contains("CompanyRnD."))?.Trim()}");
        }

        // ------------------------------------------------------------ the run

        static IEnumerator Run()
        {
            // 1. pick LAN on the launch screen
            PreInitSceneScript pre = null;
            for (float t = 0; t < 60 && (pre = UnityEngine.Object.FindObjectOfType<PreInitSceneScript>()) == null; t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);
            if (pre == null) { Fail("launch", "no launch-mode screen"); Finish(); yield break; }
            yield return new WaitForSecondsRealtime(2f);
            pre.ChooseLaunchOption(false);

            // 2. host a LAN game on the throwaway save
            MenuManager menu = null;
            for (float t = 0; t < 60; t += 0.5f)
            {
                menu = UnityEngine.Object.FindObjectOfType<MenuManager>();
                if (menu != null && !menu.isInitScene && GameNetworkManager.Instance != null) break;
                menu = null;
                yield return new WaitForSecondsRealtime(0.5f);
            }
            if (menu == null) { Fail("menu", "main menu never loaded"); Finish(); yield break; }
            yield return new WaitForSecondsRealtime(3f);
            if (!ReloadCheck) DeleteTestSave(); // that one loads what the last launch left
            var gnm = GameNetworkManager.Instance;
            gnm.currentSaveFileName = SaveName;
            gnm.lobbyHostSettings = new HostSettings("RnD self-test", false);
            Plugin.Log.LogInfo($"[SELFTEST] hosting LAN on save {SaveName}");
            gnm.StartHost();   // what the Host button does (it marks this game as the host; skipping it made landings hang)

            // 3. wait for the ship
            for (float t = 0; t < 90; t += 0.5f)
            {
                var sor = StartOfRound.Instance;
                if (sor != null && sor.localPlayerController != null && sor.inShipPhase && TimeOfDay.Instance != null) break;
                yield return new WaitForSecondsRealtime(0.5f);
            }
            if (StartOfRound.Instance?.localPlayerController == null) { Fail("host", "never got into the ship"); Finish(); yield break; }
            yield return new WaitForSecondsRealtime(5f);
            Pass("host", $"in the ship, save {gnm.currentSaveFileName}, host={Net.IsHost}");

            if (MenuShot)
            {
                yield return MenuShotRun();
                Finish();
                yield break;
            }
            if (WeaponsTest)
            {
                yield return new WaitForSecondsRealtime(5f);
                yield return WeaponsRun();
                Finish();
                yield break;
            }
            if (Mines)
            {
                yield return new WaitForSecondsRealtime(5f);
                yield return MinesRun();
                Finish();
                yield break;
            }
            if (Arrivals)
            {
                yield return new WaitForSecondsRealtime(5f);
                yield return ArrivalsRun();
                yield break;
            }
            if (Reload)
            {
                yield return new WaitForSecondsRealtime(5f);
                yield return ReloadFired ? FiredRun() : ReloadCheck ? ReloadCheckRun() : ReloadSetup();
                yield break;
            }
            if (WikiOnly || WikiPlay)
            {
                yield return new WaitForSecondsRealtime(5f);
                yield return WikiPlay ? WikiPlayRun() : WikiRun();
                Check("no Company R&D errors in the log", () => errors.Count == 0 ? null : $"{errors.Count} error(s); first: {errors[0]}");
                Finish();
                yield break;
            }

            // 4. a real moon first, before anything else touches the game (after a short settle, as a player would)
            yield return new WaitForSecondsRealtime(10f);
            yield return MoonLeg();
            for (float t = 0; t < 60 && UnityEngine.SceneManagement.SceneManager.sceneCount > 1; t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);

            // 5. checks in orbit
            // the self-test's save is new every run, so it starts with StartingRobots robots
            Check("a new game starts with StartingRobots robots", () => Store.S.Robots.Count == Plugin.Config2.StartingRobots.Value ? null
                : $"{Store.S.Robots.Count} robots, setting {Plugin.Config2.StartingRobots.Value}");
            Check("catalog", CatalogOk);
            Check("every scrap can be researched", ScrapOk);
            SpreadChecks();
            Check("names", NamesOk);
            Check("save round trip", SaveRoundTrip);
            yield return ShipSaveFlow();
            yield return SpawnEveryGear();

            // 5. fly to the Company and land, as a new install would the first time (no remembered robot spot): the robot
            // has to be standing there during the landing, not only after touchdown
            Stations.ForgetKnownSpot();
            bool unplaced = Store.S.Robots.Count > 0 && !Store.S.Robots[0].Placed;
            bool shownBeforeLanding = false, sawLanding = false;
            // a finished research waiting to be confirmed: landing at the Company shows a reminder
            var waiting = PlantWaitingResearch();
            int remindersBefore = ConfirmReminder.Shown;
            DebugCommands.GoToCompany();
            for (float t = 0; t < 120 && !(StartOfRound.Instance.shipHasLanded && Research.AtCompany); t += 0.25f)
            {
                if (Research.AtCompany && !StartOfRound.Instance.shipHasLanded)
                {
                    sawLanding = true;
                    shownBeforeLanding |= Stations.All.Count > 0 && Stations.All[0].Root != null && Stations.All[0].Root.activeSelf;
                }
                yield return new WaitForSecondsRealtime(0.25f);
            }
            if (!Research.AtCompany || !StartOfRound.Instance.shipHasLanded) { Fail("land at Company", $"level={StartOfRound.Instance.currentLevel?.sceneName} landed={StartOfRound.Instance.shipHasLanded}"); Finish(); yield break; }
            if (!unplaced) Note("robot during the landing: robot 0 was already placed in this save, so this landing doesn't show the first-visit case");
            Check("robot is there during the landing, with no remembered spot", () =>
                !sawLanding ? "never saw the landing" : shownBeforeLanding ? null : "robot 0 only appeared after touchdown");
            Check("robot stands at the built-in spot", () =>
                Stations.All.Count == 0 || Stations.All[0].Root == null ? "no station"
                : Vector3.Distance(Stations.All[0].Root.transform.position, Stations.VanillaSpot.pos) < 0.6f || !unplaced ? null
                : $"at {Stations.All[0].Root.transform.position}, built-in {Stations.VanillaSpot.pos}");
            yield return new WaitForSecondsRealtime(8f);
            Pass("land at Company", "landed");
            yield return ShipBoxCheck();
            if (waiting != null)
            {
                Check("landing with a finished research waiting shows one reminder", () => ConfirmReminder.Shown == remindersBefore + 1 ? null : $"shown {ConfirmReminder.Shown - remindersBefore} times");
                // the style book's header on every game tip
                Check("the reminder tip has the Company R&D header", () => Tips.LastHeader == "Company R&D" ? null : $"header: {Tips.LastHeader}");
                ClearWaitingResearch(waiting);
            }
            else Note("landing reminder: robot 0 was busy, so no research was left waiting for this landing");

            // 6. checks at the Company
            Check("stations", () => Stations.All.Count >= Store.S.Robots.Count ? null : $"{Stations.All.Count} stations for {Store.S.Robots.Count} robots");
            Check("every robot is standing at the Company", () =>
            {
                int shown = Stations.All.Count(s => s.Root != null && s.Root.activeSelf);
                return shown == Store.S.Robots.Count ? null : $"{shown} of {Store.S.Robots.Count} robots placed";
            });
            yield return RobotNamesFlow();
            yield return ResearchFlow();
            yield return FiredBeforeConfirm();
            yield return BuyAndMake();
            yield return PickupFlow();
            yield return LooksFlow();
            yield return RepairFlow();
            yield return StorageFlow();
            yield return RulesFlow();
            yield return ApiUnlockFlow();
            Check("save round trip at the Company", SaveRoundTrip);

            // 7. back to a moon after the Company
            yield return AfterCompany();

            yield return new WaitForSecondsRealtime(3f);
            Check("no Company R&D errors in the log", () => errors.Count == 0 ? null : $"{errors.Count} error(s); first: {errors[0]}");
            Finish();
        }

        static IEnumerator Watchdog()
        {
            yield return new WaitForSecondsRealtime(WikiPlay || Arrivals ? 1800f : WikiOnly ? 1200f : Deadline);
            if (!finished) { Fail("deadline", $"still running after {Deadline:0} s"); Finish(); }
        }

        // ------------------------------------------------------------ results

        static void Check(string name, Func<string> test)
        {
            string problem;
            try { problem = test(); }
            catch (Exception e) { problem = "threw " + e.GetBaseException().GetType().Name + ": " + e.GetBaseException().Message; }
            if (problem == null) Pass(name, ""); else Fail(name, problem);
        }

        static void Pass(string name, string detail) { passed++; Add($"PASS  {name}{(detail == "" ? "" : "  (" + detail + ")")}"); }
        static void Fail(string name, string detail) { failed++; Add($"FAIL  {name}: {detail}"); }
        static void Note(string text) => Add($"NOTE  {text}");

        static void Add(string line)
        {
            results.Add(line);
            Plugin.Log.LogInfo("[SELFTEST] " + line);
        }

        static void Finish()
        {
            if (finished) return;
            WriteResults();
            host.StartCoroutine(Quit());
        }

        static void WriteResults()
        {
            finished = true;
            var text = $"{(failed == 0 ? "ALL PASSED" : $"{failed} FAILED")}: {passed} passed, {failed} failed  ({DateTime.Now:yyyy-MM-dd HH:mm:ss}, Company R&D {Plugin.Version})\n"
                       + string.Join("\n", results) + "\n"
                       + (errors.Count > 0 ? "\nErrors from Company R&D in the log:\n" + string.Join("\n", errors) + "\n" : "");
            try { File.WriteAllText(ResultsPath, text); } catch (Exception e) { Plugin.Log.LogError($"[SELFTEST] couldn't write results: {e.Message}"); }
            Plugin.Log.LogInfo("[SELFTEST] done: " + text.Split('\n')[0]);
        }

        static IEnumerator Quit()
        {
            yield return new WaitForSecondsRealtime(2f);
            if (!keepSave) DeleteTestSave();
            Application.Quit();
        }

        /// <summary>Removes the throwaway save (the game's file and Company R&amp;D's) so it never shows in the save list.</summary>
        static void DeleteTestSave()
        {
            foreach (var f in new[] { Path.Combine(Application.persistentDataPath, SaveName), Path.Combine(Application.persistentDataPath, "CompanyRnD", SaveName + ".json") })
                try { if (File.Exists(f)) File.Delete(f); } catch { /* a left-over test save does no harm: the next run overwrites it */ }
        }
    }
}
