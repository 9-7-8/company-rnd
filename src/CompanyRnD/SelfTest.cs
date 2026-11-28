using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameNetcodeStuff;
using Unity.Netcode;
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
            try { File.WriteAllText(ResultsPath, $"RUNNING {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n"); } catch { }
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
            DeleteTestSave();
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

            // 4. a real moon first, before anything else touches the game (after a short settle, as a player would)
            yield return new WaitForSecondsRealtime(10f);
            yield return MoonLeg();
            for (float t = 0; t < 60 && UnityEngine.SceneManagement.SceneManager.sceneCount > 1; t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);

            // 5. checks in orbit
            Check("catalog", CatalogOk);
            Check("names", NamesOk);
            Check("save round trip", SaveRoundTrip);
            yield return SpawnEveryGear();

            // 5. fly to the Company and land
            DebugCommands.GoToCompany();
            for (float t = 0; t < 120 && !(StartOfRound.Instance.shipHasLanded && Research.AtCompany); t += 1f) yield return new WaitForSecondsRealtime(1f);
            if (!Research.AtCompany || !StartOfRound.Instance.shipHasLanded) { Fail("land at Company", $"level={StartOfRound.Instance.currentLevel?.sceneName} landed={StartOfRound.Instance.shipHasLanded}"); Finish(); yield break; }
            yield return new WaitForSecondsRealtime(8f);
            Pass("land at Company", "landed");

            // 6. checks at the Company
            Check("stations", () => Stations.All.Count >= Store.S.Robots.Count ? null : $"{Stations.All.Count} stations for {Store.S.Robots.Count} robots");
            yield return ResearchFlow();
            yield return BuyAndMake();
            yield return RepairFlow();
            yield return RulesFlow();
            Check("save round trip at the Company", SaveRoundTrip);

            // 7. back to a moon after the Company
            yield return AfterCompany();

            yield return new WaitForSecondsRealtime(3f);
            Check("no Company R&D errors in the log", () => errors.Count == 0 ? null : $"{errors.Count} error(s); first: {errors[0]}");
            Finish();
        }

        static IEnumerator Watchdog()
        {
            yield return new WaitForSecondsRealtime(Deadline);
            if (!finished) { Fail("deadline", $"still running after {Deadline:0} s"); Finish(); }
        }

        // ------------------------------------------------------------ checks

        static string CatalogOk()
        {
            var items = StartOfRound.Instance.allItemsList.itemsList.Where(i => i != null).Select(i => i.itemName).ToHashSet();
            var problems = new List<string>();
            foreach (var g in Catalog.Gear)
            {
                if (string.IsNullOrEmpty(g.Id) || string.IsNullOrEmpty(g.Name)) problems.Add($"gear without id/name");
                if (g.Items.Length == 0 && (g.Tags == null || g.Tags.Length == 0)) problems.Add($"{g.Id}: nothing feeds it");
            }
            int dupes = Catalog.Gear.GroupBy(g => g.Id).Count(x => x.Count() > 1);
            if (dupes > 0) problems.Add($"{dupes} duplicate ids");
            var missing = Catalog.Gear.SelectMany(g => g.Items).Distinct().Where(i => !items.Contains(i)).ToList();
            Note($"catalog: {Catalog.Gear.Count} gear; feeding items not in this game: {(missing.Count == 0 ? "none" : string.Join(", ", missing))}");
            return problems.Count == 0 ? null : string.Join("; ", problems);
        }

        static string NamesOk()
        {
            for (int i = 0; i < 50; i++)
            {
                var n = Names.Random();
                if (n.Length != 7 || n[3] != '-') return $"bad random name {n}";
            }
            if (Names.Clean(new string('x', 50)).Length != 36) return "Clean doesn't cut to 36";
            if (Names.Clean("héllo<>") != "hllo<>".Where(c => c < 128 && (char.IsLetterOrDigit(c) || char.IsPunctuation(c) || c == ' ')).Aggregate("", (a, c) => a + c)) return "Clean kept non-ASCII";
            return null;
        }

        static string SaveRoundTrip()
        {
            Store.Save();
            var before = Store.ToJson();
            var path = System.IO.Path.Combine(Application.persistentDataPath, "CompanyRnD", GameNetworkManager.Instance.currentSaveFileName + ".json");
            var onDisk = Newtonsoft.Json.JsonConvert.DeserializeObject<SaveState>(System.IO.File.ReadAllText(path));
            var after = Newtonsoft.Json.JsonConvert.SerializeObject(onDisk);
            return before == after ? null : "the saved file doesn't match the state";
        }

        static IEnumerator SpawnEveryGear()
        {
            var gear = Catalog.Gear.Where(g => UsableItems.IsItemGear(g.Id)).ToList();
            var bad = new List<string>();
            var spawned = new List<NetworkObject>();
            foreach (var g in gear)
            {
                List<NetworkObject> got = null;
                string err = null;
                try { got = DebugCommands.SpawnInShip(g.Name, 1, quiet: true); }
                catch (Exception e) { err = e.GetBaseException().Message; }
                if (err != null) { bad.Add($"{g.Id}: {err}"); continue; }
                if (got == null || got.Count == 0) { bad.Add($"{g.Id}: nothing spawned"); continue; }
                var gi = got[0].GetComponent<GearItem>();
                if (gi == null || gi.GearId != g.Id) bad.Add($"{g.Id}: spawned without its gear id");
                spawned.AddRange(got);
            }
            yield return new WaitForSecondsRealtime(3f);
            foreach (var no in spawned)
            {
                if (no == null) { bad.Add("a spawned item vanished"); continue; }
                if (!no.GetComponentsInChildren<Renderer>().Any(r => r.enabled)) bad.Add($"{no.name}: invisible");
            }
            if (bad.Count == 0) Pass("spawn every gear item", $"{gear.Count} items"); else Fail("spawn every gear item", string.Join("; ", bad));
            foreach (var no in spawned) if (no != null && no.IsSpawned) no.Despawn(true);
        }

        static GearDef FirstPlainGear() => Catalog.Gear.FirstOrDefault(g => g.Id != "robot" && g.Vanilla == null && g.Requires == null && g.Items.Length > 0);

        static ulong Me => NetworkManager.Singleton.LocalClientId;
        static string MyKey => Effects.PlayerKey(StartOfRound.Instance.localPlayerController);

        static void Finish(int robot)
        {
            var pr = Store.S.Robots[robot].Current;
            if (pr != null) pr.FinishQuota = -1;
            try { Research.Tick(); }
            catch (Exception e) { Fail("Research.Tick", e.GetBaseException().GetType().Name + ": " + e.GetBaseException().Message); }
        }

        static IEnumerator ResearchFlow()
        {
            var g = FirstPlainGear();
            if (g == null) { Fail("research", "no plain gear to research"); yield break; }
            var S = Store.S;
            // unlock
            Research.Handle(new Request { Type = "start", Robot = 0, GearId = g.Id, Track = "unlock", Item = g.Items[0], Value = 10 }, Me);
            Check($"start unlock research ({g.Id})", () => S.Robots[0].Current?.GearId == g.Id && S.Robots[0].Current.Track == "unlock" ? null : "robot 0 isn't researching it");
            yield return new WaitForSecondsRealtime(1f);
            Finish(0);
            Check($"finish unlock ({g.Id})", () => S.Progress(g.Id).Unlocked && S.Robots[0].Current == null ? null : $"unlocked={S.Progress(g.Id).Unlocked} busy={S.Robots[0].Busy}");
            // a track after unlocking
            var track = new[] { "effect", "duration", "cooldown", "yield" }.FirstOrDefault(t => Catalog.Has(g, t));
            if (track != null)
            {
                int before = Level(S.Progress(g.Id), track), copiesBefore = Copies(S.Progress(g.Id), track);
                Research.Handle(new Request { Type = "start", Robot = 0, GearId = g.Id, Track = track, Item = g.Items[0], Value = 10 }, Me);
                yield return new WaitForSecondsRealtime(0.5f);
                Finish(0);
                var p = S.Progress(g.Id);
                Check($"finish {track} research ({g.Id})", () => Level(p, track) > before || Copies(p, track) > copiesBefore ? null : $"{track} level {Level(p, track)} copies {Copies(p, track)}, unchanged");
            }
            // cancel gives the scrap back
            Research.Handle(new Request { Type = "start", Robot = 0, GearId = g.Id, Track = track ?? "unlock", Item = g.Items[0], Value = 10 }, Me);
            bool started = S.Robots[0].Current != null;
            Research.Handle(new Request { Type = "cancel", Robot = 0 }, Me);
            Check("cancel research", () => !started ? "couldn't start one to cancel" : S.Robots[0].Current == null ? null : "still researching after cancel");
        }

        static int Level(GearProgress p, string t) => t == "effect" ? p.EffectLevel : t == "duration" ? p.DurationLevel : t == "cooldown" ? p.CooldownLevel : p.YieldLevel;
        static int Copies(GearProgress p, string t) => t == "effect" ? p.EffectCopies : t == "duration" ? p.DurationCopies : t == "cooldown" ? p.CooldownCopies : p.YieldCopies;

        static IEnumerator BuyAndMake()
        {
            var g = FirstPlainGear();
            var S = Store.S;
            if (g == null || !S.Progress(g.Id).Unlocked) { Fail("buy", "nothing unlocked to buy"); yield break; }
            var term = UnityEngine.Object.FindObjectOfType<Terminal>();
            term.groupCredits = 5000; term.SyncGroupCreditsClientRpc(5000, term.numberOfItemsInDropship);
            int price = Research.Price(g, S.Progress(g.Id));
            Research.Handle(new Request { Type = "buy", GearId = g.Id, Player = MyKey }, Me);
            yield return new WaitForSecondsRealtime(1f);
            Check($"buy {g.Id}", () => term.groupCredits == 5000 - price ? null : $"credits {term.groupCredits}, expected {5000 - price}");

            Research.Handle(new Request { Type = "make", Robot = 0, GearId = g.Id }, Me);
            Check("make starts", () => S.Robots[0].Making?.GearId == g.Id ? null : "robot isn't making it");
            if (S.Robots[0].Making != null) S.Robots[0].Making.FinishQuota = -1;
            Research.Tick();
            S.Robots[0].Ready.TryGetValue(g.Id, out var ready);
            Check("make finishes", () => ready >= 1 ? null : "nothing ready on the bench");
            Research.Handle(new Request { Type = "take", Robot = 0, GearId = g.Id, Player = MyKey }, Me);
            S.Robots[0].Ready.TryGetValue(g.Id, out var after);
            Check("take made gear", () => after == ready - 1 ? null : $"ready went {ready} -> {after}");
            Research.Handle(new Request { Type = "stopmake", Robot = 0 }, Me);
            Check("stop making", () => S.Robots[0].Making == null ? null : "still making");
        }

        static IEnumerator RepairFlow()
        {
            var S = Store.S;
            int before = S.Robots.Count;
            Research.Handle(new Request { Type = "start", Robot = 0, GearId = "robot", Track = "repair", Item = BrokenRobotItem.ItemName, Palette = "factory" }, Me);
            bool started = S.Robots[0].Current?.Track == "repair";
            Finish(0);
            yield return new WaitForSecondsRealtime(3f);
            Check("repair a broken robot", () => !started ? "repair didn't start" : S.Robots.Count == before + 1 ? null : $"robots {before} -> {S.Robots.Count}");
            Check("new robot gets a station", () => Stations.All.Count >= S.Robots.Count ? null : $"{Stations.All.Count} stations for {S.Robots.Count} robots");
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
            finished = true;
            var text = $"{(failed == 0 ? "ALL PASSED" : $"{failed} FAILED")}: {passed} passed, {failed} failed  ({DateTime.Now:yyyy-MM-dd HH:mm:ss}, Company R&D {Plugin.Version})\n"
                       + string.Join("\n", results) + "\n"
                       + (errors.Count > 0 ? "\nErrors from Company R&D in the log:\n" + string.Join("\n", errors) + "\n" : "");
            try { File.WriteAllText(ResultsPath, text); } catch (Exception e) { Plugin.Log.LogError($"[SELFTEST] couldn't write results: {e.Message}"); }
            Plugin.Log.LogInfo("[SELFTEST] done: " + text.Split('\n')[0]);
            host.StartCoroutine(Quit());
        }

        static IEnumerator Quit()
        {
            yield return new WaitForSecondsRealtime(2f);
            DeleteTestSave();
            Application.Quit();
        }

        /// <summary>Removes the throwaway save (the game's file and Company R&D's) so it never shows in the save list.</summary>
        static void DeleteTestSave()
        {
            foreach (var f in new[] { Path.Combine(Application.persistentDataPath, SaveName), Path.Combine(Application.persistentDataPath, "CompanyRnD", SaveName + ".json") })
                try { if (File.Exists(f)) File.Delete(f); } catch { }
        }
    }
}
