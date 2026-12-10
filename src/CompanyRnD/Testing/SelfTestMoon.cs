using HarmonyLib;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>The self-test's second half: leave the Company, land on a real moon (Experimentation), and use the gear
    /// there: every battery weapon on a spawned Hoarding bug, the Specimen Jar, every usable gadget outside, the Lidar
    /// and Jammer inside the facility, the Relay Beacon and the Recall Beacon; then leave and check that one-moon effects
    /// ran out. The local player can't die while it runs.</summary>
    internal static partial class SelfTest
    {
        static PlayerControllerB P => StartOfRound.Instance.localPlayerController;
        static readonly string[] Gadgets = { "lidar", "jammer", "scare", "stim", "flare", "sporebomb", "slimetrap", "stasis", "decoy", "cloak" };   // the Portable Mine is a thrown stun-grenade copy, not a GearItem

        static string moonScene; // a test that needs another moon (--rnd-mines: Offense)

        static int MoonIndex()
        {
            var sor = StartOfRound.Instance;
            if (moonScene != null) { int m = Array.FindIndex(sor.levels, l => l.sceneName == moonScene); if (m >= 0) return m; }
            int moon = Array.FindIndex(sor.levels, l => l.sceneName == "Level1Experimentation");
            return moon >= 0 ? moon : Array.FindIndex(sor.levels, l => l.sceneName != Research.CompanyScene && l.spawnEnemiesAndScrap);
        }

        /// <summary>Routes to the moon (if needed) and lands. Returns whether the ship landed and the facility generated.</summary>
        static bool retried;

        static IEnumerator LandOnMoon(string testName, bool[] ok)
        {
            var sor = StartOfRound.Instance;
            for (float t = 0; t < 60 && UnityEngine.SceneManagement.SceneManager.sceneCount > 1; t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);
            int moon = MoonIndex();
            if (sor.currentLevelID != moon)
            {
                var term = UnityEngine.Object.FindObjectOfType<Terminal>();
                sor.ChangeLevelServerRpc(moon, term != null ? term.groupCredits : 0);
                yield return new WaitForSecondsRealtime(2f);
                for (float t = 0; t < 30 && sor.travellingToNewLevel; t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);
                yield return new WaitForSecondsRealtime(4f);
            }
            int errs = errors.Count;
            sor.StartGameServerRpc();
            for (float t = 0; t < 120; t += 1f)
            {
                if (sor.shipHasLanded && RoundManager.Instance.dungeonCompletedGenerating) break;
                yield return new WaitForSecondsRealtime(1f);
            }
            ok[0] = sor.shipHasLanded && RoundManager.Instance.dungeonCompletedGenerating;
            if (!ok[0] && !retried)
            {
                // once: wait for the stuck landing to finish or give up, take off and try again
                retried = true;
                Note($"{testName}: hung (landed={sor.shipHasLanded} facility={RoundManager.Instance.dungeonCompletedGenerating}); trying once more");
                for (float t = 0; t < 60 && !sor.shipHasLanded; t += 1f) yield return new WaitForSecondsRealtime(1f);
                if (sor.shipHasLanded) yield return LeaveMoon("the hung landing");
                yield return new WaitForSecondsRealtime(10f);
                yield return LandOnMoon(testName + " (second try)", ok);
                retried = false;
                yield break;
            }
            if (ok[0]) Pass(testName, sor.currentLevel.PlanetName);
            else Fail(testName, $"level={sor.currentLevel?.PlanetName} landed={sor.shipHasLanded} facility={RoundManager.Instance.dungeonCompletedGenerating}");
            yield return new WaitForSecondsRealtime(5f);
        }

        /// <summary>First thing after hosting: land on a moon and use the gear there.</summary>
        static IEnumerator MoonLeg()
        {
            var sor = StartOfRound.Instance;
            sor.allowLocalPlayerDeath = false;
            Store.S.DebugUnlimited = true;

            // no chance of a broken robot by luck, so one can only be there because every moon gets one
            var robots = sor.levels.Where(l => l?.spawnableScrap != null).SelectMany(l => l.spawnableScrap)
                .Where(s => s?.spawnableItem == BrokenRobotItem.Item).Select(s => (entry: s, was: s.rarity)).ToList();
            foreach (var r in robots) r.entry.rarity = 0;
            var ok = new bool[1];
            yield return LandOnMoon("land on a moon", ok);
            foreach (var r in robots) r.entry.rarity = r.was;
            if (ok[0])
            {
                yield return new WaitForSecondsRealtime(15f); // the game sends scrap values about 11 s after spawning it
                RobotCheck("a moon with no chance of a broken robot still has one", exactlyOne: true);
                // scrap made during the day (specimens, samples, packed-up traps) leaves the moon's totals alone
                var rm = RoundManager.Instance;
                var total = rm.totalScrapValueInLevel; var collected = rm.scrapCollectedInLevel; var found = rm.valueOfFoundScrapItems;
                rm.scrapCollectedInLevel = 7; rm.valueOfFoundScrapItems = 8;
                var made = UsableItems.SpawnScrapByName(Specimens.Kinds[0].Item, P.transform.position + P.transform.forward);
                yield return new WaitForSecondsRealtime(2f);
                Check("new specimens don't change the moon's scrap totals", () => made == null || made.scrapValue <= 0 ? "no specimen, or it's worth nothing"
                    : rm.totalScrapValueInLevel != total ? $"total {total} -> {rm.totalScrapValueInLevel}"
                    : rm.scrapCollectedInLevel != 7 || rm.valueOfFoundScrapItems != 8 ? $"collected 7, 8 -> {rm.scrapCollectedInLevel}, {rm.valueOfFoundScrapItems}" : null);
                rm.scrapCollectedInLevel = collected; rm.valueOfFoundScrapItems = found;
                if (made != null && made.NetworkObject.IsSpawned) made.NetworkObject.Despawn(true);
            }
            if (!ok[0]) { if (!sor.inShipPhase) yield return LeaveMoon("the moon"); yield break; }

            // outside, on open ground near the ship
            Teleport(OpenGround(), inside: false);
            yield return new WaitForSecondsRealtime(1f);
            foreach (var gun in new[] { "arc", "smg", "shrink", "freeze" })
                yield return WeaponTest(gun);
            yield return JarTest();
            foreach (var id in Gadgets)
                yield return GadgetTest(id, "outside");
            yield return RelayTest();
            yield return TrapTest();
            yield return SafeTrapsTest();

            // inside the facility
            var node = RoundManager.Instance.insideAINodes?.FirstOrDefault(n => n != null);
            if (node == null) Fail("go inside the facility", "no inside nodes");
            else
            {
                Teleport(node.transform.position, inside: true);
                yield return new WaitForSecondsRealtime(1.5f);
                Check("go inside the facility", () => P.isInsideFactory ? null : "not inside");
                yield return GadgetTest("lidar", "inside");
                yield return GadgetTest("jammer", "inside");
                yield return RecallTest();
            }
            yield return LeaveMoon(sor.currentLevel.PlanetName);
            sor.allowLocalPlayerDeath = true;
        }

        /// <summary>After the Company: leave it, land on a moon again (the step that failed when the moon came after the
        /// Company), and check a one-moon effect bought at the Company runs out.</summary>
        static IEnumerator AfterCompany()
        {
            var sor = StartOfRound.Instance;
            // kits aren't sold any more (passives are permanent once researched, 2026-12-05): a one-moon effect from an old save
            var oneMoon = Store.S.EffectsOf(MyKey).FirstOrDefault(e => !e.Permanent && e.UntilQuota < 0 && e.MoonsLeft > 0);
            if (oneMoon == null) Store.S.EffectsOf(MyKey).Add(oneMoon = new ActiveEffect { GearId = "hushed", Level = 1, MoonsLeft = 1 });
            Note($"watching one-moon effect '{oneMoon.GearId}' (moons left {oneMoon.MoonsLeft})");
            yield return LeaveMoon("the Company");
            if (!sor.inShipPhase) yield break;
            if (oneMoon != null) Check("leaving the Company doesn't use up a one-moon effect", () => Store.S.EffectsOf(MyKey).Contains(oneMoon) ? null : "it was removed");
            var ok = new bool[1];
            // a high chance, so the game spawns some by itself: they must be moved near an entrance too (2026-12-05)
            var robots = sor.levels.Where(l => l?.spawnableScrap != null).SelectMany(l => l.spawnableScrap)
                .Where(s => s?.spawnableItem == BrokenRobotItem.Item).Select(s => (entry: s, was: s.rarity)).ToList();
            foreach (var r in robots) r.entry.rarity = 300;
            yield return LandOnMoon("land on a moon after the Company", ok);
            foreach (var r in robots) r.entry.rarity = r.was;
            if (ok[0])
            {
                yield return new WaitForSecondsRealtime(15f);
                RobotCheck("a moon with a high chance: broken robots, one of them near an entrance", exactlyOne: false);
                // the Wayfinder's marks use the terminal font on a moon too, not TextMeshPro's default (the user, 2026-12-05)
                Check("Wayfinder marks use the terminal font on a moon", () =>
                {
                    var marks = Wayfinder.TestMarks();
                    if (GameFont.Terminal == null) return "the terminal font couldn't be found";
                    var bad = marks.Where(m => !GameFont.Uses(m)).Select(m => m.font != null ? m.font.name : "none").ToList();
                    return bad.Count == 0 ? null : $"{bad.Count} of {marks.Count} marks use {string.Join(", ", bad.Distinct())}";
                });
                // the user, 2026-12-05 (Q22): "only one needs to spawn close ... The rest can spawn anywhere."
                Check("of the broken robots the game spawned by chance, exactly one was moved near an entrance", () =>
                    BrokenRobotOnEveryMoon.ByChanceLast > 0 && BrokenRobotOnEveryMoon.MovedLast == 1 && BrokenRobotOnEveryMoon.AddedLast == 0 ? null
                    : $"by chance {BrokenRobotOnEveryMoon.ByChanceLast}, moved {BrokenRobotOnEveryMoon.MovedLast}, added {BrokenRobotOnEveryMoon.AddedLast}");
            }
            yield return LeaveMoon("the moon");
            if (oneMoon != null && ok[0]) Check("a one-moon effect runs out after a moon", () => Store.S.EffectsOf(MyKey).Contains(oneMoon) ? $"still there (moons left {oneMoon.MoonsLeft})" : null);
        }

        /// <summary>Is there a broken robot out on the moon (not in the ship), worth something, counted in the moon's total
        /// and on ground you can walk on?</summary>
        static void RobotCheck(string name, bool exactlyOne) => Check(name, () =>
        {
            var found = UnityEngine.Object.FindObjectsOfType<GrabbableObject>().Where(g => g.itemProperties == BrokenRobotItem.Item && !g.isInShipRoom).ToList();
            if (found.Count == 0) return "none";
            if (exactlyOne && found.Count != 1) return $"{found.Count} of them";
            var g0 = found[0];
            // near an entrance (the user, 2026-12-05): a walk of at most NearEntrance.MaxDistance, so never further in a straight line
            var doors = NearEntrance.Entrances().Select(e => e.entrancePoint != null ? e.entrancePoint.position : e.transform.position).ToList();
            float Nearest(GrabbableObject g) => doors.Count == 0 ? -1f : doors.Min(d => Vector3.Distance(d, g.transform.position));
            Note($"broken robots on the moon: {found.Count} (by chance: {BrokenRobotOnEveryMoon.ByChanceLast}, moved near an entrance: {BrokenRobotOnEveryMoon.MovedLast}, added: {BrokenRobotOnEveryMoon.AddedLast}); "
                + $"straight-line distance to the nearest entrance: {string.Join(", ", found.Select(g => Nearest(g).ToString("0.0") + " m"))}; the first is at {g0.transform.position}, worth {g0.scrapValue}; the moon's total is {RoundManager.Instance.totalScrapValueInLevel}");
            if (doors.Count == 0) return "no facility entrances found";
            // one near an entrance is enough; the rest can be anywhere (the user, 2026-12-05, Q22)
            if (!found.Any(g => Nearest(g) <= NearEntrance.MaxDistance + 1f))
                return $"none near an entrance (nearest {found.Min(Nearest):0.0} m, at most {NearEntrance.MaxDistance} m wanted)";
            return found.Any(g => g.scrapValue <= 0) ? "worth nothing"
                : RoundManager.Instance.totalScrapValueInLevel < found.Sum(g => g.scrapValue) ? "not counted in the moon's total"
                // the one the mod placed must be on walkable ground; the rest are where the game put them (Q22)
                : BrokenRobotOnEveryMoon.PlacedLast is Vector3 at && !UnityEngine.AI.NavMesh.SamplePosition(at, out _, 2f, UnityEngine.AI.NavMesh.AllAreas) ? $"the one the mod placed isn't near walkable ground ({at})" : null;
        });

        static IEnumerator LeaveMoon(string where)
        {
            var sor = StartOfRound.Instance;
            sor.EndGameServerRpc((int)P.playerClientId);
            for (float t = 0; t < 90 && !sor.inShipPhase; t += 1f) yield return new WaitForSecondsRealtime(1f);
            yield return new WaitForSecondsRealtime(6f);
            if (sor.inShipPhase) Pass($"take off from {where}", ""); else Fail($"take off from {where}", "still not in orbit after 90 s");
        }

        /// <summary>Packing up traps: only when they're off (by the Trap Jammer or the terminal), never a Portable Mine.
        /// Checks the prompt's own aiming, the host's decision, that the trap goes and the item appears, and what it's for.</summary>
        static IEnumerator TrapTest()
        {
            yield return TrapCase("turret", TrapItems.Prefab<Turret>(), TrapItems.TurretName, "smg", byTerminal: false);
            yield return TrapCase("landmine", TrapItems.Prefab<Landmine>(), TrapItems.MineName, "mine", byTerminal: true);

            // our own mine: free to make, so it can't become scrap
            var old = new HashSet<Landmine>(UnityEngine.Object.FindObjectsOfType<Landmine>());
            Weapons.PlaceMine(P.transform.position + P.transform.forward * 1.8f);
            yield return new WaitForSecondsRealtime(1f);
            var ours = UnityEngine.Object.FindObjectsOfType<Landmine>().FirstOrDefault(m => !old.Contains(m));
            if (ours == null) { Fail("pack up: Portable Mine", "it wasn't placed"); yield break; }
            ours.ToggleMineServerRpc(false);
            yield return new WaitForSecondsRealtime(1f);
            Net.Send(new Request { Type = "packup", Name = ours.NetworkObjectId.ToString() });
            yield return new WaitForSecondsRealtime(1.5f);
            Check("pack up: a Portable Mine is refused", () => ours != null && ours.NetworkObject.IsSpawned ? null : "it was packed up");
            if (ours != null && ours.NetworkObject.IsSpawned) ours.NetworkObject.Despawn(true);
        }

        /// <summary>Setting a packed-up trap back down (5hn, her answer Q51): the prompt while you hold it, the trap at your feet
        /// facing where you look, off for SetDownDelay seconds and then on, and packing it up again gives back the same value.</summary>
        static IEnumerator SetDownCase(string name, GrabbableObject it, string itemName, bool byTerminal)
        {
            TrapItems.Tick(P);
            var prompt = TrapItems.Prompt;
            Check($"set down a {name}: holding it shows the prompt", () => prompt != null && prompt.StartsWith("Set down " + name) ? null : prompt ?? "no prompt");
            var keepDelay = Plugin.Config2.SetDownDelay.Value;
            Plugin.Config2.SetDownDelay.Value = 4f;
            int value = it.scrapValue;
            var cam = P.gameplayCamera.transform; var keep = cam.rotation;
            float yaw = cam.eulerAngles.y;
            var feet = P.transform.position;
            var old = new HashSet<NetworkObject>(UnityEngine.Object.FindObjectsOfType<NetworkObject>());
            TrapItems.SetDownNow(P);
            yield return new WaitForSecondsRealtime(1.5f);
            var made = UnityEngine.Object.FindObjectsOfType<NetworkObject>().FirstOrDefault(n => !old.Contains(n) && (n.GetComponentInChildren<Turret>(true) != null || n.GetComponentInChildren<Landmine>(true) != null));
            Check($"set down a {name}: it leaves your hands", () => P.currentlyHeldObjectServer == null && (it == null || !it.NetworkObject.IsSpawned) ? null : "still held or still there");
            Check($"set down a {name}: the trap is at your feet", () => made == null ? "no trap" : Vector3.Distance(made.transform.position, feet) < 1.5f ? null : $"{Vector3.Distance(made.transform.position, feet):0.0} m away");
            if (made == null) { Plugin.Config2.SetDownDelay.Value = keepDelay; yield break; }
            var t = made.GetComponentInChildren<Turret>(true);
            var m = made.GetComponentInChildren<Landmine>(true);
            Check($"set down a {name}: it faces where you look", () => Mathf.Abs(Mathf.DeltaAngle(made.transform.eulerAngles.y, yaw)) < 5f ? null : $"faces {made.transform.eulerAngles.y:0}, you look {yaw:0}");
            Check($"set down a {name}: off at first, so players can clear out", () => (t != null ? t.turretActive : m.mineActivated) ? "already on" : null);
            yield return new WaitForSecondsRealtime(4f);
            Check($"set down a {name}: on once the delay is over", () => (t != null ? t.turretActive : m.mineActivated) ? null : "still off");
            if (m != null) Check($"set down a {name}: monsters set it off too", () => made.GetComponent<Weapons.EnemyTripsMine>() != null ? null : "it only reacts to players");
            Plugin.Config2.SetDownDelay.Value = keepDelay;
            string safeGear = t != null ? SafeTraps.TurretId : SafeTraps.MineId;
            bool keepSafe = Store.S.Progress(safeGear).Unlocked;
            yield return SafeCase(name, made, t, m);
            cam.rotation = keep;
            // switch it off again and pack it back up: the same value comes back
            if (t != null) t.ToggleTurretServerRpc(false); else m.ToggleMineServerRpc(false);
            yield return new WaitForSecondsRealtime(1f);
            Store.S.Progress(safeGear).Unlocked = keepSafe;
            var before = new HashSet<GrabbableObject>(UnityEngine.Object.FindObjectsOfType<GrabbableObject>());
            Net.Send(new Request { Type = "packup", Name = made.NetworkObjectId.ToString() });
            yield return new WaitForSecondsRealtime(2f);
            var back = UnityEngine.Object.FindObjectsOfType<GrabbableObject>().FirstOrDefault(g => !before.Contains(g) && g.itemProperties.itemName == itemName);
            Check($"set down a {name}: packing it up again gives back the same value", () => back == null ? "nothing came back" : back.scrapValue != value ? $"{back.scrapValue}, was {value}" : null);
            if (back != null && back.NetworkObject.IsSpawned) back.NetworkObject.Despawn(true);
            if (made != null && made.IsSpawned) made.Despawn(true);
        }

        /// <summary>5ht: Safe Turrets / Safe Landmines. Before the research the set-down trap is the game's own; after it, it
        /// leaves the player alone (no target, no trigger, a blast that doesn't hurt) and a turret shoots a monster.</summary>
        static IEnumerator SafeCase(string name, NetworkObject made, Turret t, Landmine m)
        {
            string gear = t != null ? SafeTraps.TurretId : SafeTraps.MineId;
            var p = Store.S.Progress(gear);
            p.Unlocked = false;
            NetworkBehaviour trap = (NetworkBehaviour)t ?? m;
            Check($"safe {name}: the game's own trap until researched", () => SafeTraps.Safe(trap, gear) ? "safe already" : null);
            p.Unlocked = true;
            Check($"safe {name}: researched, a set-down {name} leaves players alone", () => SafeTraps.Safe(trap, gear) ? null : "not safe");
            if (t != null)
            {
                Check($"safe {name}: never picks a player as a target", () => t.CheckForPlayersInLineOfSight(3f) == null ? null : "it targets a player");
                var at = t.aimPoint.position + t.forwardFacingPos.forward * 4f;
                if (Physics.Raycast(at + Vector3.up, Vector3.down, out var floor, 6f, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore)) at = floor.point;
                var bug = SpawnBug(at, t.transform.eulerAngles.y + 180f);
                int hp = bug != null ? bug.enemyHP : 0;
                float until = Time.realtimeSinceStartup + 8f;
                bool fired = false;
                while (bug != null && !bug.isEnemyDead && Time.realtimeSinceStartup < until)
                {
                    fired |= t.turretMode == TurretMode.Firing;
                    yield return null;
                }
                Check($"safe {name}: shoots a monster in front of it", () => bug == null ? "no Hoarding bug to spawn"
                    : bug.isEnemyDead || bug.enemyHP < hp ? null : $"fired={fired} {State(bug)}");
                Kill(bug);
                yield return new WaitForSecondsRealtime(1.5f);
                Check($"safe {name}: goes back to watching once the monster's gone", () => t.turretMode == TurretMode.Detection ? null : t.turretMode.ToString());
            }
            else
            {
                var body = P.GetComponent<Collider>();
                AccessTools.Method(typeof(Landmine), "OnTriggerExit").Invoke(m, new object[] { body }); // the test player was standing on it before it was safe
                Check($"safe {name}: a player already on it can step off", () => m.localPlayerOnMine || m.hasExploded ? "it went off" : null);
                AccessTools.Method(typeof(Landmine), "OnTriggerEnter").Invoke(m, new object[] { body });
                Check($"safe {name}: stepping on it does nothing", () => m.localPlayerOnMine ? "it clicked under the player" : null);
                int health = P.health;
                m.Detonate();
                yield return new WaitForSecondsRealtime(0.5f);
                Check($"safe {name}: its blast doesn't hurt a player standing on it", () => P.isPlayerDead ? "the player died" : P.health < health ? $"health {health} -> {P.health}" : null);
            }
            // research stays on until the caller has switched the trap off again
        }

        static IEnumerator TrapCase(string name, GameObject prefab, string itemName, string gear, bool byTerminal)
        {
            if (prefab == null) { Fail($"pack up a {name}", "the game has none to copy"); yield break; }
            var at = P.transform.position + P.transform.forward * 1.8f;
            if (Physics.Raycast(at + Vector3.up * 2f, Vector3.down, out var floor, 6f, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore)) at = floor.point;
            var go = UnityEngine.Object.Instantiate(prefab, at, Quaternion.identity, RoundManager.Instance.mapPropsContainer?.transform);
            var no = go.GetComponent<NetworkObject>();
            no.Spawn(true);
            yield return new WaitForSecondsRealtime(2f);
            ulong id = no.NetworkObjectId;
            string why = null;
            Check($"pack up a {name}: not while it's on", () => TrapItems.ItemFor(no, out why) == itemName && why != null ? null : $"item {TrapItems.ItemFor(no, out _) ?? "none"}, reason {why ?? "none"}");
            Net.Send(new Request { Type = "packup", Name = id.ToString() });
            yield return new WaitForSecondsRealtime(1.5f);
            Check($"pack up a {name}: the host refuses while it's on", () => no != null && no.IsSpawned ? null : "it was packed up");
            if (no == null || !no.IsSpawned) yield break;

            if (byTerminal)
            {
                var code = go.GetComponentInChildren<TerminalAccessibleObject>(true);
                if (code == null) { Fail($"pack up a {name}: terminal", "it has no terminal code"); no.Despawn(true); yield break; }
                code.CallFunctionFromTerminal();
            }
            else GearUse.OnHost(new Request { Type = "use", GearId = "jammer", Value = 1, Pos = new[] { at.x, at.y, at.z } });
            yield return new WaitForSecondsRealtime(1f);
            why = null;
            Check($"pack up a {name}: ready once the {(byTerminal ? "terminal" : "Trap Jammer")} switches it off", () => TrapItems.ItemFor(no, out why) == itemName && why == null ? null : why ?? "can't be packed up");

            // the prompt's own aiming: look straight at it
            var cam = P.gameplayCamera.transform; var keep = cam.rotation;
            var turret = go.GetComponentInChildren<Turret>(true);
            var middle = turret != null && turret.centerPoint != null ? turret.centerPoint.position : go.GetComponentInChildren<Landmine>(true)?.transform.position ?? at;
            cam.rotation = Quaternion.LookRotation(middle - cam.position);
            var aimed = TrapItems.Target(P, refresh: true);
            cam.rotation = Quaternion.LookRotation(cam.position - middle);
            var away = TrapItems.Target(P);
            cam.rotation = keep;
            Check($"pack up a {name}: found when you look at it, not away", () => aimed != no ? $"looking at it finds {(aimed == null ? "nothing" : aimed.name)} ({Vector3.Distance(cam.position, middle):0.0} m away)" : away == no ? "found while looking away" : null);

            var old = new HashSet<GrabbableObject>(UnityEngine.Object.FindObjectsOfType<GrabbableObject>());
            Net.Send(new Request { Type = "packup", Name = id.ToString() });
            Net.Send(new Request { Type = "packup", Name = id.ToString() }); // twice, as if two players finished together
            yield return new WaitForSecondsRealtime(2.5f);
            var items = UnityEngine.Object.FindObjectsOfType<GrabbableObject>().Where(g => !old.Contains(g) && g.itemProperties.itemName == itemName).ToList();
            Check($"pack up a {name}: the trap is gone", () => go == null && !NetworkManager.Singleton.SpawnManager.SpawnedObjects.ContainsKey(id) ? null : "still there");
            Check($"pack up a {name}: the game's searches find it", () => items.Count == 0 ? "not found" : null);
            Check($"pack up a {name}: exactly one item appears", () => items.Count == 1 ? null : $"{items.Count} items");
            if (items.Count > 0)
            {
                var it = items[0];
                var box = it.GetComponent<BoxCollider>();
                var rends = it.GetComponentsInChildren<MeshRenderer>().Where(r => r.enabled).ToList();
                Check($"pack up a {name}: it looks right, and is heavy scrap worth something", () =>
                    rends.Count == 0 ? "invisible" : rends.Any(r => r.sharedMaterials.Any(m => m == null || m.shader == null || m.shader.name.Contains("Error"))) ? "pink"
                    : it.transform.Find("Look")?.GetComponent<MeshFilter>() != null ? "still the stand-in box"
                    : !it.itemProperties.twoHanded || !it.itemProperties.isScrap || it.scrapValue <= 0 ? $"two-handed {it.itemProperties.twoHanded}, scrap {it.itemProperties.isScrap}, value {it.scrapValue}"
                    : box.size.magnitude > 2.5f || box.size.magnitude < 0.15f ? $"odd size {box.size}" : null);
                Check($"pack up a {name}: it stays near where the trap was", () => Vector3.Distance(it.transform.position, at) < 2.5f ? null : $"{Vector3.Distance(it.transform.position, at):0.0} m away");
                Note($"{itemName}: size {box.size}, value {it.scrapValue}, {Vector3.Distance(it.transform.position, at):0.0} m from the trap");

                // really pick it up
                if (P.currentlyHeldObjectServer != null) { P.DiscardHeldObject(); yield return new WaitForSecondsRealtime(1.5f); }
                yield return Runner.GrabReturned(P, it.NetworkObjectId);
                for (float t = 0; t < 4 && P.currentlyHeldObjectServer != it; t += 0.25f) yield return new WaitForSecondsRealtime(0.25f);
                Check($"pack up a {name}: you can carry it", () => P.currentlyHeldObjectServer == it ? null : "couldn't pick it up");
                if (P.currentlyHeldObjectServer == it) yield return SetDownCase(name, it, itemName, byTerminal);
                if (P.currentlyHeldObjectServer == it) { P.DiscardHeldObject(); yield return new WaitForSecondsRealtime(1.5f); }
                if (it != null && it.NetworkObject.IsSpawned) it.NetworkObject.Despawn(true);
            }
            Check($"pack up a {name}: it researches into the right gear", () =>
                !Catalog.GearFedBy(itemName).Any(g => g.Id == gear) ? $"doesn't feed {gear}" : null);
            if (!byTerminal) yield return new WaitForSecondsRealtime(10f); // the jammer tries to switch the packed-up turret back on: that must not cause an error
            if (no != null && no.IsSpawned) no.Despawn(true);
        }
    }
}
