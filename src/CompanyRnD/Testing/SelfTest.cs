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
            Check("catalog", CatalogOk);
            Check("every scrap can be researched", ScrapOk);
            Check("names", NamesOk);
            Check("save round trip", SaveRoundTrip);
            yield return ShipSaveFlow();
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
            yield return LooksFlow();
            yield return RepairFlow();
            yield return StorageFlow();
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
            yield return new WaitForSecondsRealtime(WikiPlay || Arrivals ? 1800f : WikiOnly ? 1200f : Deadline);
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

        /// <summary>Every scrap in this game (modded too) has a project that never runs out, and every upgradeable vanilla
        /// item can be researched from scrap that isn't itself.</summary>
        static string ScrapOk()
        {
            var problems = new List<string>();
            var all = ScrapMatch.All();
            var known = new HashSet<string>(ScrapMatch.VanillaNames.Select(Catalog.Norm));
            foreach (var name in all)
            {
                var feeds = Catalog.GearFedBy(name).ToList();
                if (!feeds.Any(ScrapMatch.OpenEnded)) problems.Add($"{name}: nothing it can always go towards");
                if (!feeds.Any(g => Catalog.AllTracks(g).Append("unlock").Any(t => Research.CanResearch(g, t)))) problems.Add($"{name}: nothing to research right now");
                if (feeds.Any(g => !Catalog.Feeds(g, name)) || feeds.Distinct().Count() != feeds.Count) problems.Add($"{name}: the bench and the host disagree, or it's listed twice");
                if (known.Contains(Catalog.Norm(name)))
                {
                    if (ScrapMatch.Extra(name).Count > 0) problems.Add($"{name}: vanilla scrap shouldn't need a closest match");
                }
                else
                {
                    var closest = ScrapMatch.Extra(name);
                    Note($"scrap \"{name}\": {string.Join(", ", feeds.Select(g => g.Name))}{(closest.Count > 0 ? " (closest match)" : "")}");
                }
            }
            var here = new HashSet<string>(all.Select(Catalog.Norm));
            var gone = ScrapMatch.VanillaNames.Where(v => !here.Contains(Catalog.Norm(v))).ToList();
            if (gone.Count > 0) problems.Add("vanilla scrap not in the game: " + string.Join(", ", gone));
            foreach (var g in Catalog.Gear.Where(x => x.Vanilla != null))
                if (!g.Items.Any(i => Catalog.Norm(i) != Catalog.Norm(g.Vanilla) && here.Contains(Catalog.Norm(i)))) problems.Add($"{g.Vanilla}: no scrap of its own");
            foreach (var (item, metal, twoHanded, want) in new[] { ("Cracked Magic Orb", false, false, "Magic 7 ball"), ("Rusty Register", true, true, "Cash register"), ("Zzyx", true, true, "") })
            {
                var got = ScrapMatch.Closest(item, metal, twoHanded);
                if (got == null || want != "" && got != want || got == "Apparatus" || got == "Shotgun" || got == "Kitchen knife") problems.Add($"closest match for {item}: {got ?? "none"}");
                else Note($"closest match for a made-up \"{item}\": {got}");
            }
            var used = new HashSet<string>(Catalog.Gear.SelectMany(g => g.Tags));
            if (Catalog.Patches.Count < 400) problems.Add($"only {Catalog.Patches.Count} scrap mod patches loaded");
            foreach (var p in Catalog.Patches.Where(p => !p.Value.Any(t => Catalog.Gear.Any(g => g.Tags.Contains(t) && ScrapMatch.OpenEnded(g))) || p.Value.Any(t => !used.Contains(t))))
                problems.Add($"patch {p.Key} has an unknown tag, or nothing it can always go towards");
            Note($"scrap mod patches: {Catalog.Patches.Count}");
            if (ScrapMatch.IsScrap("Body")) problems.Add("players' bodies count as scrap");
            Note($"scrap: {all.Count} kinds, {all.Count(a => !known.Contains(Catalog.Norm(a)))} not vanilla");
            return problems.Count == 0 ? null : string.Join("; ", problems.Take(8));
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

        /// <summary>Our items in the ship are really saved and loaded by the game itself: each kind of item prefab, spawned
        /// in the ship, saved by SaveItemsInShip, removed, and loaded back by LoadShipGrabbableItems (throwaway save only).</summary>
        static IEnumerator ShipSaveFlow()
        {
            var sor = StartOfRound.Instance;
            string gearName = Catalog.Get("recall").Name;
            var names = new[] { BrokenRobotItem.ItemName, UsableItems.CoreName, TrapItems.TurretName, TrapItems.MineName, Specimens.Kinds[0].Item, gearName, Weapons.HammerName, Kits.NameFor(Catalog.Get("plating")) };
            var made = new List<NetworkObject>();
            foreach (var n in names) made.AddRange(DebugCommands.SpawnInShip(n, 1, quiet: true));
            yield return new WaitForSecondsRealtime(2f);
            var found = UnityEngine.Object.FindObjectsOfType<GrabbableObject>();
            Check("ship save: the game's searches find our items", () =>
            {
                var lost = made.Where(no => no == null || !found.Contains(no.GetComponent<GrabbableObject>())).Select(no => no == null ? "(gone)" : no.GetComponent<GrabbableObject>().itemProperties.itemName).ToList();
                return made.Count != names.Length ? $"only {made.Count} of {names.Length} spawned" : lost.Count == 0 ? null : "not found: " + string.Join(", ", lost);
            });
            var gear = made.Select(no => no != null ? no.GetComponent<GearItem>() : null).FirstOrDefault(g => g != null);
            if (gear != null) gear.UsesLeft = 2;
            string err = null;
            try { GameNetworkManager.Instance.SaveItemsInShip(); } catch (Exception e) { err = e.GetBaseException().Message; }
            foreach (var no in made) if (no != null && no.IsSpawned) no.Despawn(true);
            yield return new WaitForSecondsRealtime(1f);
            var before = new HashSet<NetworkObject>(NetworkManager.Singleton.SpawnManager.SpawnedObjects.Values);
            if (err == null) try { sor.LoadShipGrabbableItems(); } catch (Exception e) { err = e.GetBaseException().Message; }
            yield return new WaitForSecondsRealtime(2f);
            var back = NetworkManager.Singleton.SpawnManager.SpawnedObjects.Values.Where(no => no != null && !before.Contains(no) && no.GetComponent<GrabbableObject>() != null).ToList();
            Check("ship save: our items come back after saving and loading", () =>
            {
                if (err != null) return err;
                var missing = names.Where(n => !back.Any(no => no.GetComponent<GrabbableObject>().itemProperties.itemName == n)).ToList();
                return missing.Count == 0 ? null : "missing: " + string.Join(", ", missing);
            });
            Check("ship save: gear keeps its uses", () =>
            {
                var g = back.Select(no => no.GetComponent<GearItem>()).FirstOrDefault(x => x != null && x.itemProperties.itemName == gearName);
                return g == null ? "no gear came back" : g.UsesLeft == 2 ? null : $"{g.UsesLeft} uses, expected 2";
            });
            foreach (var no in back) if (no != null && no.IsSpawned) no.Despawn(true); // the loaded copies of everything
            yield return new WaitForSecondsRealtime(1f);
        }

        /// <summary>Gear and scrap left outside at the Company are written down, with the gear's uses. (Putting them back
        /// happens on the next landing, which isn't tested here.)</summary>
        static IEnumerator StorageFlow()
        {
            string gearName = Catalog.Get("recall").Name;
            var made = DebugCommands.SpawnInShip(gearName, 1, quiet: true);
            made.AddRange(DebugCommands.SpawnInShip(UsableItems.CoreName, 1, quiet: true));
            yield return new WaitForSecondsRealtime(2f);
            foreach (var no in made)
            {
                var g = no.GetComponent<GrabbableObject>();
                g.isInShipRoom = g.isInElevator = false; // as if it had been left outside
                if (g is GearItem gi) gi.UsesLeft = 2;
            }
            var kept = CompanyStorage.Snapshot();
            Check("Company storage: keeps our items, and gear's uses", () =>
            {
                var gear = kept.FirstOrDefault(s => s.Name == gearName);
                return !kept.Any(s => s.Name == UsableItems.CoreName) ? "the scrap isn't kept" : gear == null ? "the gear isn't kept" : gear.Data == 2 ? null : $"kept with {gear.Data?.ToString() ?? "no"} uses";
            });
            foreach (var no in made) if (no != null && no.IsSpawned) no.Despawn(true);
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

        /// <summary>CRD STORE: a wrong total is refused, a real order is charged and queued (nothing is given yet), the
        /// dropship comes and opens by itself at the Company, and the kit it brings turns the effect on once and shows on
        /// the effects list. It sends the kit's request itself instead of picking the kit up and clicking.</summary>
        static IEnumerator BuyFlow(GearDef g, Terminal term)
        {
            var S = Store.S;
            S.EffectsOf(MyKey).RemoveAll(e => e.GearId == g.Id);
            var entry = Shop.Entries().FirstOrDefault(e => e.Id == g.Id);
            var kitName = Kits.NameFor(g);
            Check("store: lists unlocked gear, and finds it by name", () => entry == null ? "not listed"
                : !Shop.Find(g.Name.Substring(0, 5)).Any(e => e.Id == g.Id) ? "not found by the start of its name"
                : entry.Items.SequenceEqual(new[] { kitName }) ? null : "would deliver: " + string.Join(", ", entry.Items));
            Check("store: not in the game's own store", () =>
            {
                var sold = term.buyableItemsList.Where(i => i != null && Kits.Passive.Any(k => Kits.NameFor(k) == i.itemName || k.Name == i.itemName)).Select(i => i.itemName).ToList();
                return sold.Count == 0 ? null : string.Join(", ", sold);
            });
            if (entry == null) yield break;
            Delivery.Orders.Clear();
            Research.Handle(new Request { Type = "buy", GearId = g.Id, Value = 1, Slot = entry.Price + 1 }, Me);
            Check("store: refuses an order whose price changed", () => term.groupCredits == 5000 && Delivery.Orders.Count == 0 ? null : $"credits {term.groupCredits}, {Delivery.Orders.Count} ordered");
            Research.Handle(new Request { Type = "buy", GearId = g.Id, Value = 1, Slot = entry.Price }, Me);
            yield return new WaitForSecondsRealtime(1f);
            Check($"buy {g.Id}: charged and ordered, not given yet", () => term.groupCredits != 5000 - entry.Price ? $"credits {term.groupCredits}, expected {5000 - entry.Price}"
                : Delivery.Orders.Count + Delivery.Aboard.Count != 1 ? $"{Delivery.Orders.Count} waiting, {Delivery.Aboard.Count} aboard"
                : S.EffectsOf(MyKey).Any(e => e.GearId == g.Id) ? "the effect was given straight away" : null);
            S.Orders.Clear();
            Delivery.OnGameSaved();
            Check("store: orders aren't saved while landed (credits aren't either)", () => S.Orders.Count == 0 ? null : $"{S.Orders.Count} saved");

            KitItem kit = null;
            for (float t = 0; t < 120 && kit == null; t += 1f)
            {
                yield return new WaitForSecondsRealtime(1f);
                kit = UnityEngine.Object.FindObjectsOfType<KitItem>().FirstOrDefault(k => k.GearId == g.Id);
            }
            Check("dropship: lands and delivers the kit", () => kit == null ? $"no kit after 2 minutes ({Delivery.Orders.Count} waiting, {Delivery.Aboard.Count} aboard)"
                : Delivery.Orders.Count + Delivery.Aboard.Count + S.OnTheWay != 0 ? "still counted as on the way" : null);
            if (kit == null) yield break;
            Check("kit: visible, and not research scrap", () => !kit.GetComponentsInChildren<Renderer>().Any(r => r.enabled) ? "invisible" : Runner.Researchable(kit) ? "counts as research scrap" : null);
            var use = new Request { Type = "usekit", Name = kit.NetworkObjectId.ToString(), Player = MyKey, Slot = 0 };
            Research.Handle(use, Me);
            Check("kit: turns the effect on", () => Effects.LevelOf(P, g.Id) > 0f ? null : "no effect");
            Check("effects list: shows it and the time left", () =>
            {
                var line = EffectsHud.Lines(P).FirstOrDefault(l => l.StartsWith(g.Name));
                return line == null ? "not listed" : line.Contains("left") || line.Contains("permanent") ? null : line;
            });
            S.EffectsOf(MyKey).RemoveAll(e => e.GearId == g.Id);
            Research.Handle(use, Me);
            Check("kit: works only once", () => S.EffectsOf(MyKey).Any(e => e.GearId == g.Id) ? "worked twice" : null);
            EffectsHud.Start("stim", 10f);
            Check("effects list: counts down seconds", () => EffectsHud.Lines(P).Any(l => l == Catalog.Get("stim").Name + ": 10 s") ? null : string.Join(" | ", EffectsHud.Lines(P)));
            Check("effects list: moons, quotas and permanent", () =>
            {
                S.NextDeadline = Research.FinishQuotaFor(1);
                return First(
                    Same("one moon", EffectsHud.Left(new ActiveEffect { MoonsLeft = 1 }), "1 moon left"),
                    Same("one quota", EffectsHud.Left(new ActiveEffect { UntilQuota = Research.FinishQuotaFor(1) }), "1 quota left"),
                    Same("three quotas", EffectsHud.Left(new ActiveEffect { UntilQuota = Research.FinishQuotaFor(3) }), "3 quotas left"),
                    Same("permanent", EffectsHud.Left(new ActiveEffect { Permanent = true }), "permanent"));
            });
            if (kit != null && kit.NetworkObject.IsSpawned) kit.NetworkObject.Despawn(true);
        }

        static IEnumerator BuyAndMake()
        {
            var g = FirstPlainGear();
            var S = Store.S;
            if (g == null || !S.Progress(g.Id).Unlocked) { Fail("buy", "nothing unlocked to buy"); yield break; }
            var term = UnityEngine.Object.FindObjectOfType<Terminal>();
            term.groupCredits = 5000; term.SyncGroupCreditsClientRpc(5000, term.numberOfItemsInDropship);
            yield return BuyFlow(g, term);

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

        /// <summary>Picks up each item that has its own model (with the game's own grab), checks that the model is the only
        /// thing showing, and saves a screenshot of it in hand and one of the effects list, for a person to look at
        /// (BepInEx/CompanyRnD-looks). Also notes which way the player faces in the item's own axes, to work out turns.</summary>
        static IEnumerator LooksFlow()
        {
            var dir = Path.Combine(BepInEx.Paths.BepInExRootPath, "CompanyRnD-looks");
            try { if (Directory.Exists(dir)) Directory.Delete(dir, true); Directory.CreateDirectory(dir); }
            catch (Exception e) { Fail("looks: screenshot folder", e.GetBaseException().Message); yield break; }
            var want = new List<(string item, string model)> { ("Shovel", null), ("Stun grenade", null), ("Pro-flashlight", null) }; // to compare with
            want.AddRange(new[] { "scare", "flare", "arc", "shrink", "freeze", "decoy", "sporebomb", "slimetrap", "cloak", "stasis" }.Select(id => (Catalog.Get(id).Name, Catalog.Get(id).Model)));
            want.AddRange(new[] { (Weapons.HammerName, "BreachingHammer"), (Weapons.FragName, "FragGrenade"), (Weapons.MineName, "PortableMine"),
                (Kits.NameFor(Catalog.Get("plating")), "GearKit"), (Specimens.TissueItems[0], "SampleVial") });
            var p = P;
            foreach (var w in want)
            {
                if (p.currentlyHeldObjectServer != null) { p.DiscardHeldObject(); yield return new WaitForSecondsRealtime(1f); }
                var it = UsableItems.SpawnByName(w.item, p.transform.position + p.transform.forward * 1.2f);
                if (it == null) { Fail($"look: {w.item}", "couldn't make one"); continue; }
                yield return new WaitForSecondsRealtime(1.5f);
                yield return Runner.GrabReturned(p, it.NetworkObjectId);
                for (float t = 0; t < 5 && p.currentlyHeldObjectServer != it; t += 0.25f) yield return new WaitForSecondsRealtime(0.25f);
                if (p.currentlyHeldObjectServer != it) Fail($"look: {w.item}", "couldn't pick it up");
                else
                {
                    yield return new WaitForSecondsRealtime(1.5f);
                    var cam = p.gameplayCamera.transform;
                    var inv = Quaternion.Inverse(it.transform.rotation);
                    Note($"look: {w.item}: ahead {(inv * cam.forward).ToString("F2")}, up {(inv * cam.up).ToString("F2")}, size {UsableItems.MeshBounds(it.gameObject)?.size.ToString("F2")}, scale {it.transform.lossyScale.ToString("F2")}");
                    if (w.model != null)
                        Check($"look: {w.item} shows only its own model", () =>
                        {
                            var names = it.GetComponentsInChildren<MeshRenderer>().Where(r => r.enabled).Select(r => r.GetComponent<MeshFilter>()?.sharedMesh?.name ?? "(no mesh)").Distinct().ToList();
                            return names.Count == 1 && names[0] == w.model ? null : "shows " + string.Join(", ", names);
                        });
                    if (w.model == "SampleVial") yield return new WaitForSecondsRealtime(7f); // until the research tip has gone
                    ScreenCapture.CaptureScreenshot(Path.Combine(dir, w.item.Replace(" ", "") + ".png"));
                    yield return new WaitForSecondsRealtime(0.75f);
                    if (Weapons.IsCopy(w.item)) Check($"look: {w.item} isn't research scrap", () => Runner.Researchable(it) ? "the bench would take it" : null);
                    p.DiscardHeldObject();
                    yield return new WaitForSecondsRealtime(2f);
                    // on the ground: is it the right way up, and touching the floor?
                    var rends = it != null ? it.GetComponentsInChildren<MeshRenderer>().Where(r => r.enabled).ToList() : new List<MeshRenderer>();
                    if (rends.Count > 0)
                    {
                        var b = rends[0].bounds; foreach (var r in rends) b.Encapsulate(r.bounds);
                        var look = it.transform.Find("Look");
                        float? gap = Physics.Raycast(b.center + Vector3.up * 0.3f, Vector3.down, out var floor, 4f, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore)
                            ? b.min.y - floor.point.y : (float?)null;
                        if (w.model != null)
                            Check($"ground: {w.item} rests on the floor, the right way up", () => gap == null ? "no floor found"
                                : gap < -0.05f || gap > 0.06f ? $"{gap:0.00} m off the floor"
                                : UsableItems.RestUp.TryGetValue(w.model, out var up) && (look == null || Vector3.Dot(look.TransformDirection(up), Vector3.up) < 0.95f) ? "wrong side up" : null);
                        Note($"ground: {w.item}: gap {(gap == null ? "?" : gap.Value.ToString("F2"))}, model's up is {(look != null ? look.up.ToString("F2") : "?")}, size {b.size.ToString("F2")}");
                    }
                }
                if (it != null && it.NetworkObject.IsSpawned) it.NetworkObject.Despawn(true);
            }
            EffectsHud.Start("stim", 30f); EffectsHud.Start("jammer", 12f);
            yield return new WaitForSecondsRealtime(1f);
            ScreenCapture.CaptureScreenshot(Path.Combine(dir, "EffectsList.png"));
            yield return new WaitForSecondsRealtime(1f);
            Check("looks: screenshots saved", () => Directory.GetFiles(dir, "*.png").Length > want.Count / 2 ? null : $"only {Directory.GetFiles(dir, "*.png").Length}");
        }

        /// <summary>The whole repair, as a player does it: pick up a real broken robot, hand it in at a bench, wait for
        /// deadline day (the mod's own timer finishes the repair), then check the new robot works: its looks, its bench,
        /// research, making gear and being saved.</summary>
        static IEnumerator RepairFlow()
        {
            var S = Store.S;
            var p = P;
            var time = TimeOfDay.Instance;
            int before = S.Robots.Count, days = time.daysUntilDeadline;
            time.daysUntilDeadline = 2; // not deadline day yet

            // pick up a real one, with the game's own grab
            if (p.currentlyHeldObjectServer != null) { p.DiscardHeldObject(); yield return new WaitForSecondsRealtime(1.5f); }
            // follow the exact one that was made, and say what happens to it
            var from = p.transform.position + p.transform.forward * 1.2f;
            var broken = UsableItems.SpawnScrapByName(BrokenRobotItem.ItemName, from);
            Note($"repair: made a broken robot at {from}: {(broken == null ? "no object" : $"{broken.GetType().Name} \"{broken.itemProperties?.itemName}\" active={broken.gameObject.activeInHierarchy}")}; player at {p.transform.position}, in the ship={p.isInHangarShipRoom}");
            for (int i = 0; i < 8; i++)
            {
                yield return new WaitForSecondsRealtime(0.25f);
                if (broken == null) { Note($"repair: it was destroyed within {(i + 1) * 0.25f:0.00} s"); break; }
            }
            if (broken != null) Note($"repair: after 2 s it's at {broken.transform.position}, active={broken.gameObject.activeInHierarchy}, spawned={broken.IsSpawned}, name \"{broken.itemProperties?.itemName}\", findable={UnityEngine.Object.FindObjectsOfType<GrabbableObject>().Contains(broken)}");
            if (broken == null) { time.daysUntilDeadline = days; Fail("repair: spawn a broken robot", "it didn't stay (see the notes above)"); yield break; }
            ulong id = broken.NetworkObjectId;
            string colour = BrokenRobotItem.PaletteFor(id);
            yield return Runner.GrabReturned(p, id);
            for (float t = 0; t < 5 && p.currentlyHeldObjectServer != broken; t += 0.25f) yield return new WaitForSecondsRealtime(0.25f);
            Check("repair: pick up a broken robot", () => p.currentlyHeldObjectServer == broken ? null : $"holding {p.currentlyHeldObjectServer?.itemProperties?.itemName ?? "nothing"}");
            if (p.currentlyHeldObjectServer != broken) { if (broken.NetworkObject.IsSpawned) broken.NetworkObject.Despawn(true); time.daysUntilDeadline = days; yield break; }

            // hand it in: the bench's own choice of project, and the request its E key sends
            var options = Runner.Researchable(broken) ? Runner.Options(broken.itemProperties.itemName) : new List<(GearDef g, string track, string label)>();
            Check("repair: the bench offers it", () => options.Count == 1 && options[0].g.Id == "robot" && options[0].track == "repair" ? null : $"{options.Count} options");
            int slot = p.currentItemSlot;
            Net.Send(new Request { Type = "start", Robot = 0, GearId = "robot", Track = "repair", Item = broken.itemProperties.itemName, Value = broken.scrapValue, Slot = slot, Palette = colour });
            yield return new WaitForSecondsRealtime(3f);
            Check("repair: starts in its own colour", () => S.Robots[0].Current?.Track == "repair" && S.Robots[0].Current.Palette == colour ? null : $"track {S.Robots[0].Current?.Track ?? "none"}, colour {S.Robots[0].Current?.Palette}, expected {colour}");
            Check("repair: the broken robot leaves your hands", () => broken != null && p.ItemSlots.Contains(broken) ? "still carried" : p.currentlyHeldObjectServer != null ? "still holding something" : null);
            Check("repair: it's shown on the bench", () => Stations.All[0].ScrapVisual != null ? null : "nothing on the bench");
            yield return new WaitForSecondsRealtime(5f);
            Check("repair: waits for deadline day", () => S.Robots.Count == before && S.Robots[0].Current != null ? null : "it finished early");

            // deadline day: the mod's own timer has to finish it
            time.daysUntilDeadline = 0;
            for (float t = 0; t < 10 && S.Robots.Count == before; t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);
            time.daysUntilDeadline = 2;
            Check("repair a broken robot", () => S.Robots.Count == before + 1 ? null : $"robots {before} -> {S.Robots.Count}");
            if (S.Robots.Count != before + 1) { time.daysUntilDeadline = days; yield break; }
            Check("repair: the first robot is free again", () => S.Robots[0].Busy ? "still busy" : null);

            // the new robot itself
            int n = before;
            var bot = S.Robots[n];
            for (float t = 0; t < 15 && !(Stations.All.Count > n && Stations.All[n].Root.activeInHierarchy && bot.Placed); t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);
            yield return new WaitForSecondsRealtime(2f);
            Check("new robot gets a station", () => Stations.All.Count >= S.Robots.Count ? null : $"{Stations.All.Count} stations for {S.Robots.Count} robots");
            Check("new robot: name and colour", () => string.IsNullOrEmpty(bot.Name) ? "no name" : bot.Palette == colour ? null : $"colour {bot.Palette}, expected {colour}");
            if (Stations.All.Count <= n) { time.daysUntilDeadline = days; yield break; }
            var st = Stations.All[n];
            Check("new robot: standing there, painted and animated", () =>
                !st.Root.activeInHierarchy ? "not shown" : !bot.Placed ? "has no saved spot"
                : st.Palette != colour ? $"painted {st.Palette}" : !st.Root.GetComponentsInChildren<Renderer>().Any(r => r.enabled) ? "invisible"
                : st.Anim == null ? "no animator" : !st.Anim.isActiveAndEnabled ? "not animated" : null);
            Check("new robot: has its own spot", () =>
            {
                for (int i = 0; i < Stations.All.Count; i++)
                    if (i != n && Vector3.Distance(Stations.All[i].Root.transform.position, st.Root.transform.position) < 0.35f) return $"it overlaps station {i}";
                return null;
            });
            Check("new robot: its bench can be looked at", () =>
            {
                if (st.BenchCol == null || !st.BenchCol.enabled) return "no bench collider";
                var at = st.BenchCol.bounds.center;
                return st.BenchCol.Raycast(new Ray(at + Vector3.up * 2f, Vector3.down), out _, 3f) ? null : "looking at it does nothing";
            });

            // it does real work: research with scrap (a dust pan, for the shovel)...
            var shovel = S.Progress("v_shovel");
            int level = shovel.EffectLevel, copies = shovel.EffectCopies;
            Net.Send(new Request { Type = "start", Robot = n, GearId = "v_shovel", Track = "effect", Item = "Dust pan", Value = 10, Slot = -1 });
            yield return new WaitForSecondsRealtime(2f);
            Check("new robot: starts research", () => bot.Current?.GearId == "v_shovel" ? S.Robots[0].Busy ? "it made the first robot busy too" : null : "didn't start");
            Check("new robot: works at its bench", () => st.ScrapVisual == null ? "no scrap on its bench" : st.State != "Working" ? $"animation is {st.State}" : null);
            time.daysUntilDeadline = 0;
            for (float t = 0; t < 10 && bot.Current != null && bot.Current.FinishQuota >= 0; t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);
            time.daysUntilDeadline = 2;
            Check("new robot: finishes research", () => bot.Current != null ? "still researching" : shovel.EffectLevel > level || shovel.EffectCopies > copies ? null : "nothing improved");

            // ...and making gear
            var make = FirstPlainGear();
            Net.Send(new Request { Type = "make", Robot = n, GearId = make.Id });
            yield return new WaitForSecondsRealtime(1.5f);
            Check("new robot: starts making gear", () => bot.Making?.GearId == make.Id ? null : "didn't start");
            time.daysUntilDeadline = 0;
            for (float t = 0; t < 10 && !bot.Ready.ContainsKey(make.Id); t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);
            time.daysUntilDeadline = days;
            yield return new WaitForSecondsRealtime(1f);
            Check("new robot: makes gear, ready on its bench", () => !bot.Ready.TryGetValue(make.Id, out var have) || have < 1 ? "nothing ready" : st.ReadyVisual == null ? "no package on its bench" : null);
            Research.Handle(new Request { Type = "stopmake", Robot = n }, Me);

            Check("new robot: is saved", () =>
            {
                Store.Save();
                var path = System.IO.Path.Combine(Application.persistentDataPath, "CompanyRnD", GameNetworkManager.Instance.currentSaveFileName + ".json");
                var saved = Newtonsoft.Json.JsonConvert.DeserializeObject<SaveState>(System.IO.File.ReadAllText(path));
                return saved.Robots.Count == before + 1 && saved.Robots[n].Name == bot.Name && saved.Robots[n].Palette == colour && saved.Robots[n].Placed ? null : "the save doesn't match it";
            });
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

        /// <summary>Removes the throwaway save (the game's file and Company R&D's) so it never shows in the save list.</summary>
        static void DeleteTestSave()
        {
            foreach (var f in new[] { Path.Combine(Application.persistentDataPath, SaveName), Path.Combine(Application.persistentDataPath, "CompanyRnD", SaveName + ".json") })
                try { if (File.Exists(f)) File.Delete(f); } catch { }
        }
    }
}
