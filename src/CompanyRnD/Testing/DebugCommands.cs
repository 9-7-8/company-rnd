using System.Collections;
using System.Linq;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Test shortcuts typed into the in-game chat (/), e.g. "crd test".
    /// Only when [Debug] Commands = true in the config, and only the host can run them.</summary>
    [HarmonyPatch(typeof(HUDManager), "SubmitChat_performed")]
    internal static class DebugCommands
    {
        // one of every vanilla item that feeds research
        static string[] TestScrap => Catalog.Gear.Where(g => g.Id != "robot").Select(g => g.Items.FirstOrDefault()).Where(i => i != null).Distinct().ToArray();

        static void Prefix(HUDManager __instance)
        {
            if (!Plugin.Config2.DebugCommands.Value || __instance?.chatTextField == null) return;
            var text = __instance.chatTextField.text?.Trim() ?? "";
            if (!text.ToLowerInvariant().StartsWith("crd") && !text.ToLowerInvariant().StartsWith("/crd")) return;
            __instance.chatTextField.text = ""; // don't send it to chat
            var args = text.TrimStart('/').Split(' ').Where(a => a != "").Skip(1).ToArray();
            Run(args);
        }

        static void Say(string msg) => Tips.Show("Debug: " + msg);

        static void Run(string[] a)
        {
            var cmd = a.Length > 0 ? a[0].ToLowerInvariant() : "help";
            if (cmd == "where")
            {
                var me = StartOfRound.Instance?.localPlayerController;
                for (int i = 0; i < Stations.All.Count; i++)
                {
                    var d = me != null ? Vector3.Distance(me.transform.position, Stations.All[i].Root.transform.position) : -1f;
                    var info = Stations.Describe(i);
                    Plugin.Log.LogInfo($"crd where: station {i} {d:0.0} m away, {info}");
                    Say($"Station {i}: {d:0.0} m away. Details are in the log.");
                }
                if (Stations.All.Count == 0) Say("No stations spawned (are you landed at the Company?).");
                return;
            }
            if (cmd != "help" && !Net.IsHost) { Say("Only the host can run debug commands."); return; }
            switch (cmd)
            {
                case "test": TestKit(); GoToCompany(); break;
                case "scrap": SpawnTestScrap(); break;
                case "brokenbot":
                    {
                        int howMany = a.Length > 1 && int.TryParse(a[1], out var c2) ? Mathf.Clamp(c2, 1, 20) : 1;
                        SpawnInShip(BrokenRobotItem.ItemName, howMany);
                        break;
                    }
                case "company": GoToCompany(); break;
                case "finish":
                    int n = 0;
                    foreach (var r in Store.S.Robots) if (r.Current != null) { r.Current.FinishQuota = -1; n++; }
                    Say(n == 0 ? "No research in progress." : $"Finishing {n} project(s) now.");
                    Research.Tick();
                    break;
                case "credits":
                    var term = Object.FindObjectOfType<Terminal>();
                    if (term != null && a.Length > 1 && int.TryParse(a[1], out var c))
                    { term.groupCredits = c; term.SyncGroupCreditsClientRpc(c, term.numberOfItemsInDropship); Say($"Credits set to {c}."); }
                    else Say("Usage: crd credits 1000");
                    break;
                case "here":
                    {
                        // move a station to where you stand, facing the way you look (bench in front of the robot)
                        int idx = a.Length > 1 && int.TryParse(a[1], out var k) ? k : 0;
                        var me = StartOfRound.Instance?.localPlayerController;
                        if (me == null || idx < 0 || idx >= Store.S.Robots.Count) { Say("Usage: crd here [station number]"); break; }
                        var pos = me.transform.position;
                        float yaw = me.transform.eulerAngles.y;
                        Net.Send(new Request { Type = "move", Robot = idx, Pos = new[] { pos.x, pos.y, pos.z, yaw } });
                        Plugin.Log.LogInfo($"crd here: station {idx} -> {pos}, yaw {yaw:0}");
                        Say($"Station {idx} moved to where you're standing.");
                        break;
                    }
                case "paint":
                    {
                        // crd paint <name> [station]: recolour a robot; no name lists them
                        if (a.Length < 2) { Say("Colours: " + string.Join(", ", Stations.PaletteNames)); break; }
                        int idx2 = a.Length > 2 && int.TryParse(a[2], out var k2) ? k2 : 0;
                        if (idx2 < 0 || idx2 >= Store.S.Robots.Count || !Stations.PaletteNames.Contains(a[1].ToLowerInvariant())) { Say("Usage: crd paint rainbow [station]"); break; }
                        Store.S.Robots[idx2].Palette = a[1].ToLowerInvariant();
                        Store.Save(); Net.BroadcastState();
                        Say($"Station {idx2} is now {a[1]}.");
                        break;
                    }
                case "lineup":
                    {
                        // one new robot in every colour, lined up beside the others
                        int added = 0;
                        foreach (var colour in Stations.PalettesNewestFirst.ToList()) // newest colours first
                        {
                            Store.S.Robots.Add(new Robot { Name = Names.Random(), Palette = colour });
                            added++;
                        }
                        Store.Save(); Net.BroadcastState();
                        Say($"Added {added} robots, one in each colour ({Store.S.Robots.Count} now).");
                        break;
                    }
                case "turn":
                    {
                        // turn the model of the gear item you're holding, live, to find the right angle (logged, so it can be saved)
                        var held = StartOfRound.Instance.localPlayerController.currentlyHeldObjectServer;
                        var look = held != null ? held.transform.Find("Look") : null;
                        if (look == null || a.Length < 4 || !float.TryParse(a[1], out var x) || !float.TryParse(a[2], out var y) || !float.TryParse(a[3], out var z))
                        { Say("Hold a gear item, then: crd turn <x> <y> <z> (degrees), e.g. crd turn 90 0 0"); break; }
                        var turn = look.Find("Turn") ?? look; // the turret gun has an inner "Turn"; other models turn whole
                        turn.localRotation = Quaternion.Euler(x, y, z);
                        if (held is GearItem gi && gi.GearId == "smg") UsableItems.TurretTurn = new Vector3(x, y, z);
                        Say($"Turned to {x} {y} {z}.");
                        TestLog.Log("MODEL", $"turn item=\"{held.itemProperties.itemName}\" euler=({x},{y},{z})");
                        break;
                    }
                case "limited":
                    Store.S.DebugUnlimited = false; Store.Save(); Net.BroadcastState();
                    Say("Gear uses count down again.");
                    break;
                case "enemy":
                    {
                        // spawn a creature in front of you to test gear on (any moon, including the Company)
                        var want = string.Join(" ", a.Skip(1)).Trim().ToLowerInvariant();
                        var types = StartOfRound.Instance.levels.SelectMany(l => (l.Enemies ?? new System.Collections.Generic.List<SpawnableEnemyWithRarity>())
                            .Concat(l.OutsideEnemies ?? new System.Collections.Generic.List<SpawnableEnemyWithRarity>())
                            .Concat(l.DaytimeEnemies ?? new System.Collections.Generic.List<SpawnableEnemyWithRarity>()))
                            .Select(s => s?.enemyType).Where(t => t != null && t.enemyPrefab != null).GroupBy(t => t.enemyName).Select(g => g.First()).ToList();
                        var type = want == "" ? null : types.FirstOrDefault(t => t.enemyName.ToLowerInvariant() == want) ?? types.FirstOrDefault(t => t.enemyName.ToLowerInvariant().Contains(want));
                        if (type == null) { Say("crd enemy <name>: " + string.Join(", ", types.Select(t => t.enemyName))); break; }
                        var me = StartOfRound.Instance.localPlayerController;
                        var pos = me.transform.position + me.transform.forward * 4f;
                        RoundManager.Instance.SpawnEnemyGameObject(pos, me.transform.eulerAngles.y + 180f, -1, type);
                        Say($"Spawned a {type.enemyName}.");
                        break;
                    }
                case TrackId.Unlock:
                    foreach (var gd in Catalog.Gear.Where(x => x.Id != "robot")) Store.S.Progress(gd.Id).Unlocked = true;
                    Store.Save(); Net.BroadcastState();
                    Say("Every piece of gear is unlocked.");
                    break;
                case "gear":
                    {
                        var id = a.Length > 1 ? a[1].ToLowerInvariant() : "";
                        var gd = Catalog.Get(id);
                        if (gd == null || (!UsableItems.IsItemGear(id) && gd.SpawnItem == null))
                        { Say("Gear items: " + string.Join(", ", Catalog.Gear.Where(x => UsableItems.IsItemGear(x.Id) || x.SpawnItem != null).Select(x => x.Id))); break; }
                        var here = StartOfRound.Instance.localPlayerController.transform.position;
                        if (gd.SpawnItem != null) UsableItems.SpawnByName(gd.SpawnItem, here);
                        else UsableItems.SpawnFor(id, here);
                        Say($"Here's a {Catalog.Get(id)?.Name}.");
                        break;
                    }
                case "robot":
                    Store.S.Robots.Add(new Robot { Name = Names.Random(), Palette = Stations.PaletteNames.Skip(Random.Range(0, Mathf.Max(1, Stations.PaletteNames.Count()))).FirstOrDefault() ?? "factory" });
                    Store.Save(); Net.BroadcastState();
                    Say($"Added a robot ({Store.S.Robots.Count} now).");
                    break;
                default:
                    Say("crd test = test scrap into the ship + fly to the Company and land\n" +
                        "crd scrap | crd company | crd finish (finish all research now)\n" +
                        "crd brokenbot [n] (broken robot scrap in the ship)\n" +
                        "crd turn <x> <y> <z> (turn the held gear's model) | crd enemy <name> (spawn a creature to test on) | crd limited (uses count again)\n" +
                        "crd unlock (unlock all gear) | crd gear <id> (e.g. recall, lidar, arc, frag)\n" +
                        "crd credits <n> | crd robot (add a robot) | crd where (find the robots) | crd here (move station 0 to you) | crd paint <colour> | crd lineup (one robot per colour)");
                    break;
            }
        }

        /// <summary>crd test: everything TESTING.md still asks for (the user: "in line with what you need me to
        /// test"). Gear is unlocked (so buying, passive gear and the exoskeleton can be tested), credits are set, every
        /// gear item and weapon comes with unlimited uses, plus the vanilla gear that has upgrade or research tests and two
        /// heavy pieces of scrap for the exoskeleton. The full research-scrap set is still "crd scrap".</summary>
        static void TestKit()
        {
            foreach (var gd in Catalog.Gear.Where(x => x.Id != "robot" && x.Vanilla == null)) Store.S.Progress(gd.Id).Unlocked = true;
            Store.Save(); Net.BroadcastState();
            var term = Object.FindObjectOfType<Terminal>();
            if (term != null) { term.groupCredits = Mathf.Max(term.groupCredits, 5000); term.SyncGroupCreditsClientRpc(term.groupCredits, term.numberOfItemsInDropship); }
            SpawnTestGear();
            foreach (var (name, n) in TestVanilla) SpawnInShip(name, n, quiet: true);
            // the Hoarding Exoskeleton is already on, permanently, for whoever typed crd test
            var me = StartOfRound.Instance.localPlayerController;
            if (me != null)
            {
                var list = Store.S.EffectsOf(Effects.PlayerKey(me));
                list.RemoveAll(e => e.GearId == "exo");
                list.Add(new ActiveEffect { GearId = "exo", Level = Mathf.Max(1, Store.S.Progress("exo").EffectLevel), Permanent = true });
                Store.Save(); Net.BroadcastState();
            }
            Say("Test kit: all gear unlocked, 5000 credits, every gear item and weapon (unlimited uses), the vanilla gear to test, and the Hoarding Exoskeleton on. Flying to the Company.");
            TestLog.Log("DEBUG", "crd test kit spawned");
        }

        /// <summary>Vanilla items the remaining tests use: the bench tests (boombox on the belt, shovel R cycle and upgrade),
        /// upgraded vanilla gear in use, the shotgun and stun grenade upgrades, and heavy scrap for the exoskeleton.</summary>
        static readonly (string, int)[] TestVanilla =
        {
            ("Shovel", 3), ("Shotgun", 2), ("Ammo", 4), ("Stun grenade", 2), ("Lockpicker", 1), ("Zap gun", 1),
            ("Flashlight", 1), ("Pro-flashlight", 1), ("Jetpack", 1), ("Walkie-talkie", 1), ("Radar-booster", 1), ("Kitchen knife", 1),
            ("V-type engine", 1), ("Large axle", 1),
        };

        static void SpawnTestScrap()
        {
            foreach (var name in TestScrap) SpawnInShip(name, 1);
        }

        /// <summary>One of every usable gear item in the ship, each with unlimited uses (for testing).
        /// Effect, cooldown and yield still follow the research levels; nothing in the save changes.</summary>
        static void SpawnTestGear()
        {
            Store.S.DebugUnlimited = true; Store.Save(); Net.BroadcastState();
            foreach (var g in Catalog.Gear.Where(x => UsableItems.IsItemGear(x.Id)))
                foreach (var no in SpawnInShip(g.Name, 1, quiet: true))
                    Net.NoticeAllRaw(new Reply { Type = "uses", NetId = no.NetworkObjectId, Slot = int.MaxValue });
            foreach (var g in Catalog.Gear.Where(x => x.SpawnItem != null))
            {
                SpawnInShip(g.SpawnItem, 1, quiet: true);
            }
            Say("Spawned one of every gear item and weapon (usable gear with unlimited uses).");
        }

        /// <summary>Spawns scrap inside the ship the way the game restores saved scrap.</summary>
        internal static System.Collections.Generic.List<NetworkObject> SpawnInShip(string itemName, int count, bool quiet = false)
        {
            var spawned = new System.Collections.Generic.List<NetworkObject>();
            var sor = StartOfRound.Instance;
            var item = sor?.allItemsList?.itemsList?.FirstOrDefault(x => x != null && x.itemName == itemName);
            if (item?.spawnPrefab == null) { Say($"No item called {itemName}."); TestLog.Log("SPAWN", $"missing item=\"{itemName}\""); return spawned; }
            var refs = new System.Collections.Generic.List<NetworkObjectReference>(); var vals = new System.Collections.Generic.List<int>();
            for (int i = 0; i < count; i++)
            {
                var pos = sor.elevatorTransform.position + sor.elevatorTransform.rotation * new Vector3(-2f + (spawnSlot++ % 8) * 0.6f, 0.5f, -5f);
                var go = Object.Instantiate(item.spawnPrefab, pos, Quaternion.identity, sor.elevatorTransform);
                var g = go.GetComponent<GrabbableObject>();
                g.fallTime = 0f; g.isInShipRoom = true; g.isInElevator = true; g.scrapPersistedThroughRounds = true;
                var no = go.GetComponent<NetworkObject>();
                no.Spawn();
                int v = (int)(Random.Range(item.minValue, item.maxValue + 1) * 0.4f);
                g.SetScrapValue(v);
                refs.Add(no); vals.Add(v); spawned.Add(no);
            }
            RoundManager.Instance.SyncScrapValuesClientRpc(refs.ToArray(), vals.ToArray());
            if (!quiet) Say($"Spawned {count} {itemName} in the ship.");
            foreach (var no in spawned) StartOfRound.Instance.StartCoroutine(LogWhereItLands(no, itemName));
            return spawned;
        }
        static int spawnSlot;

        /// <summary>Test log: where a spawned item ended up two seconds later, relative to the ship (to find lost items).</summary>
        static System.Collections.IEnumerator LogWhereItLands(NetworkObject no, string itemName)
        {
            yield return new WaitForSeconds(2f);
            if (no == null) { TestLog.Log("SPAWN", $"gone item=\"{itemName}\""); yield break; }
            var sor = StartOfRound.Instance;
            var local = sor.elevatorTransform.InverseTransformPoint(no.transform.position);
            bool inShip = sor.shipInnerRoomBounds != null && sor.shipInnerRoomBounds.bounds.Contains(no.transform.position);
            var g = no.GetComponent<GrabbableObject>();
            TestLog.Log("SPAWN", $"item=\"{itemName}\" ship_local={TestLog.P(local)} in_ship={inShip} renderers_on={g?.GetComponentsInChildren<Renderer>().Count(r => r.enabled) ?? 0}");
        }

        internal static void GoToCompany()
        {
            var sor = StartOfRound.Instance;
            if (sor == null) return;
            if (!sor.inShipPhase) { Say("The ship has to be in orbit first."); return; }
            var company = System.Array.FindIndex(sor.levels, l => l.sceneName == Research.CompanyScene);
            if (company < 0) { Say("Couldn't find the Company moon."); return; }
            var term = Object.FindObjectOfType<Terminal>();
            if (sor.currentLevelID != company) sor.ChangeLevelServerRpc(company, term != null ? term.groupCredits : 0);
            sor.StartCoroutine(LandWhenArrived());
        }

        static IEnumerator LandWhenArrived()
        {
            var sor = StartOfRound.Instance;
            float give = Time.time + 30f;
            yield return new WaitForSeconds(1f);
            while (sor.travellingToNewLevel && Time.time < give) yield return new WaitForSeconds(0.5f);
            yield return new WaitForSeconds(1f);
            if (sor.inShipPhase) { sor.StartGameServerRpc(); Say("Landing at the Company."); }
        }
    }
}
