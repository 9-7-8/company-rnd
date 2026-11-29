using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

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

        static int MoonIndex()
        {
            var sor = StartOfRound.Instance;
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
            var oneMoon = Store.S.EffectsOf(MyKey).FirstOrDefault(e => !e.Permanent && e.UntilQuota < 0 && e.MoonsLeft > 0);
            Note(oneMoon != null ? $"watching one-moon effect '{oneMoon.GearId}' (moons left {oneMoon.MoonsLeft})" : "no one-moon effect to watch");
            yield return LeaveMoon("the Company");
            if (!sor.inShipPhase) yield break;
            if (oneMoon != null) Check("leaving the Company doesn't use up a one-moon effect", () => Store.S.EffectsOf(MyKey).Contains(oneMoon) ? null : "it was removed");
            var ok = new bool[1];
            Store.S.PricePlayers = 9;
            yield return LandOnMoon("land on a moon after the Company", ok);
            if (ok[0])
            {
                for (float t = 0; t < 10 && Store.S.PricePlayers == 9; t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);
                Check("landing counts the players (for Global prices)", () => Store.S.PricePlayers == 1 ? null : $"{Store.S.PricePlayers}");
            }
            Store.S.PricePlayers = 9;
            if (ok[0]) { yield return new WaitForSecondsRealtime(15f); RobotCheck("a moon with the normal chance has a broken robot", exactlyOne: false); }
            yield return LeaveMoon("the moon");
            if (ok[0]) Check("going into orbit counts the players (for Global prices)", () => Store.S.PricePlayers == 1 ? null : $"{Store.S.PricePlayers}");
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
            Note($"broken robots on the moon: {found.Count}; the first is at {g0.transform.position}, worth {g0.scrapValue}; the moon's total is {RoundManager.Instance.totalScrapValueInLevel}");
            return found.Any(g => g.scrapValue <= 0) ? "worth nothing"
                : RoundManager.Instance.totalScrapValueInLevel < found.Sum(g => g.scrapValue) ? "not counted in the moon's total"
                : !UnityEngine.AI.NavMesh.SamplePosition(g0.transform.position, out _, 2f, UnityEngine.AI.NavMesh.AllAreas) ? $"not near walkable ground ({g0.transform.position})" : null;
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
                if (P.currentlyHeldObjectServer == it) { P.DiscardHeldObject(); yield return new WaitForSecondsRealtime(1.5f); }
                if (it != null && it.NetworkObject.IsSpawned) it.NetworkObject.Despawn(true);
            }
            Check($"pack up a {name}: it researches into the right gear", () =>
                !Catalog.GearFedBy(itemName).Any(g => g.Id == gear) ? $"doesn't feed {gear}" : null);
            if (!byTerminal) yield return new WaitForSecondsRealtime(10f); // the jammer tries to switch the packed-up turret back on: that must not cause an error
            if (no != null && no.IsSpawned) no.Despawn(true);
        }

        // ------------------------------------------------------------ helpers

        static Vector3 OpenGround()
        {
            var ship = StartOfRound.Instance.elevatorTransform.position;
            var nodes = RoundManager.Instance.outsideAINodes?.Where(n => n != null).Select(n => n.transform.position).ToList() ?? new List<Vector3>();
            // a node a little away from the ship, so shots don't hit the ship
            var pick = nodes.Where(n => Vector3.Distance(n, ship) > 15f).OrderBy(n => Vector3.Distance(n, ship)).FirstOrDefault();
            if (pick == default) pick = ship + StartOfRound.Instance.elevatorTransform.forward * 20f;
            return NavMesh.SamplePosition(pick, out var hit, 10f, NavMesh.AllAreas) ? hit.position : pick;
        }

        static void Teleport(Vector3 to, bool inside)
        {
            var p = P;
            p.isInsideFactory = inside;
            StartOfRound.Instance.SwitchIsInsideFactoryRpc((int)p.playerClientId, inside);
            p.isInElevator = false; p.isInHangarShipRoom = false;
            p.TeleportPlayer(to, false, 0f, false, true);
        }

        /// <summary>Turns the player (and their camera) to look level at a point.</summary>
        static void LookAt(Vector3 at)
        {
            var p = P;
            var flat = at - p.transform.position; flat.y = 0;
            if (flat.sqrMagnitude < 0.01f) return;
            p.transform.rotation = Quaternion.LookRotation(flat);
            var cam = p.gameplayCamera.transform;
            var toTarget = (at + Vector3.up * 0.4f) - cam.position;
            float pitch = -Mathf.Asin(Mathf.Clamp(toTarget.normalized.y, -1, 1)) * Mathf.Rad2Deg;
            cam.localEulerAngles = new Vector3(pitch, 0, 0);
            p.cameraUp = pitch;
        }

        static GearItem SpawnGear(string id)
        {
            var g = Catalog.Get(id);
            var got = DebugCommands.SpawnInShip(g.Name, 1, quiet: true);
            var it = got.FirstOrDefault()?.GetComponent<GearItem>();
            if (it == null) return null;
            it.UsesLeft = int.MaxValue;
            it.transform.position = P.transform.position + Vector3.up;
            it.playerHeldBy = P;
            if (it.insertedBattery != null) { it.insertedBattery.charge = 1f; it.insertedBattery.empty = false; }
            return it;
        }

        static void Drop(GearItem it)
        {
            if (it == null) return;
            it.playerHeldBy = null;
            if (it.NetworkObject != null && it.NetworkObject.IsSpawned) it.NetworkObject.Despawn(true);
        }

        static EnemyAI SpawnBug(Vector3 at, float yaw)
        {
            var type = StartOfRound.Instance.levels.SelectMany(l => (l.Enemies ?? new List<SpawnableEnemyWithRarity>()).Concat(l.OutsideEnemies ?? new List<SpawnableEnemyWithRarity>()))
                .Select(s => s?.enemyType).FirstOrDefault(t => t != null && t.enemyName == "Hoarding bug");
            if (type == null) return null;
            var r = RoundManager.Instance.SpawnEnemyGameObject(at, yaw, -1, type);
            return r.TryGet(out var no) ? no.GetComponent<EnemyAI>() : null;
        }

        static void Kill(EnemyAI e)
        {
            if (e != null && e.NetworkObject != null && e.NetworkObject.IsSpawned) e.NetworkObject.Despawn(true);
        }

        static string State(EnemyAI e) => e == null || e.NetworkObject == null || !e.NetworkObject.IsSpawned ? "gone"
            : $"hp={e.enemyHP} dead={e.isEnemyDead} stun={e.stunNormalizedTimer:0.00} scale={e.transform.localScale.x:0.00}";

        // ------------------------------------------------------------ tests

        static IEnumerator WeaponTest(string id)
        {
            var p = P;
            var at = p.transform.position + p.transform.forward * 5f;
            if (NavMesh.SamplePosition(at, out var hit, 4f, NavMesh.AllAreas)) at = hit.position;
            var bug = SpawnBug(at, p.transform.eulerAngles.y + 180f);
            if (bug == null) { Fail($"{id} on a Hoarding bug", "couldn't spawn a Hoarding bug"); yield break; }
            yield return new WaitForSecondsRealtime(1.5f);
            LookAt(bug.transform.position);
            int hp = bug.enemyHP; float scale = bug.transform.localScale.x;
            var it = SpawnGear(id);
            if (it == null) { Fail($"{id} on a Hoarding bug", "gear didn't spawn"); Kill(bug); yield break; }
            int errs = errors.Count;
            string threw = null;
            try { GearUse.Use(it); } catch (Exception e) { threw = e.GetBaseException().Message; }
            yield return new WaitForSecondsRealtime(1.5f);
            var after = State(bug);
            bool changed = bug == null || !bug.NetworkObject.IsSpawned || bug.isEnemyDead || bug.enemyHP < hp || bug.stunNormalizedTimer > 0f || bug.transform.localScale.x < scale - 0.01f;
            if (id == "freeze") changed |= FreezeRay.IsChilled(bug);
            if (threw != null) Fail($"{id} on a Hoarding bug", "threw " + threw);
            else if (errors.Count > errs) Fail($"{id} on a Hoarding bug", errors[errs]);
            else if (!changed) Fail($"{id} on a Hoarding bug", $"no effect: before hp={hp} scale={scale:0.00}, after {after}");
            else Pass($"{id} on a Hoarding bug", after);
            Drop(it); Kill(bug);
            yield return new WaitForSecondsRealtime(0.5f);
        }

        static IEnumerator JarTest()
        {
            var p = P;
            var at = p.transform.position + p.transform.forward * 2f;
            if (NavMesh.SamplePosition(at, out var hit, 3f, NavMesh.AllAreas)) at = hit.position;
            var bug = SpawnBug(at, 0f);
            if (bug == null) { Fail("Specimen Jar", "couldn't spawn a Hoarding bug"); yield break; }
            yield return new WaitForSecondsRealtime(1.5f);
            // stun it first, as a player would
            bug.SetEnemyStunned(true, 5f, p);
            bug.postStunInvincibilityTimer = -1f;
            LookAt(bug.transform.position);
            yield return new WaitForSecondsRealtime(0.3f);
            bool can = Specimens.CanJar(p, Rules.Effect("jar", Store.S.Progress("jar").EffectLevel), out var target, out var why);
            if (!can) { Fail("Specimen Jar", $"can't catch the stunned bug: {why} ({State(bug)}, {Vector3.Distance(p.transform.position, bug.transform.position):0.0} m)"); Kill(bug); yield break; }
            var it = SpawnGear("jar");
            int errs = errors.Count;
            string threw = null;
            try { GearUse.Use(it); } catch (Exception e) { threw = e.GetBaseException().Message; }
            yield return new WaitForSecondsRealtime(2f);
            bool gone = bug == null || bug.NetworkObject == null || !bug.NetworkObject.IsSpawned;
            if (threw != null) Fail("Specimen Jar", "threw " + threw);
            else if (errors.Count > errs) Fail("Specimen Jar", errors[errs]);
            else if (!gone) Fail("Specimen Jar", $"the bug is still there: {State(bug)}");
            else Pass("Specimen Jar catches a stunned Hoarding bug", "");
            Drop(it); Kill(bug);
        }

        static IEnumerator GadgetTest(string id, string where)
        {
            if (Catalog.Get(id) == null) yield break;
            var p = P;
            p.gameplayCamera.transform.localEulerAngles = Vector3.zero;
            var it = SpawnGear(id);
            if (it == null) { Fail($"use {id} {where}", "didn't spawn"); yield break; }
            int errs = errors.Count;
            string threw = null;
            try { GearUse.Use(it); } catch (Exception e) { threw = e.GetBaseException().Message; }
            yield return new WaitForSecondsRealtime(id == "mine" || id == "flare" ? 3f : 1.2f);
            if (threw != null) Fail($"use {id} {where}", "threw " + threw);
            else if (errors.Count > errs) Fail($"use {id} {where}", errors[errs]);
            else if (p.isPlayerDead) Fail($"use {id} {where}", "the player died");
            else Pass($"use {id} {where}", "");
            Drop(it);
        }

        static IEnumerator RelayTest()
        {
            var p = P;
            var it = SpawnGear("relay");
            if (it == null) { Fail("Relay Beacon", "didn't spawn"); yield break; }
            var mark = p.transform.position;
            GearUse.Use(it);                       // marks the spot
            yield return new WaitForSecondsRealtime(0.5f);
            var away = mark + p.transform.right * 6f;
            if (NavMesh.SamplePosition(away, out var hit, 4f, NavMesh.AllAreas)) away = hit.position;
            Teleport(away, inside: false);
            yield return new WaitForSecondsRealtime(1f);
            it.NextUse = 0f;
            int errs = errors.Count;
            GearUse.Use(it);                       // back to the mark
            yield return new WaitForSecondsRealtime(1f);
            float d = Vector3.Distance(p.transform.position, mark);
            if (errors.Count > errs) Fail("Relay Beacon", errors[errs]);
            else if (d > 2f) Fail("Relay Beacon", $"ended {d:0.0} m from the marked spot");
            else Pass("Relay Beacon marks a spot and returns to it", $"{d:0.0} m");
            Drop(it);
        }

        static IEnumerator RecallTest()
        {
            var p = P;
            var it = SpawnGear("recall");
            if (it == null) { Fail("Recall Beacon", "didn't spawn"); yield break; }
            int errs = errors.Count;
            GearUse.Use(it);
            yield return new WaitForSecondsRealtime(3f);
            bool inShip = StartOfRound.Instance.shipInnerRoomBounds != null && StartOfRound.Instance.shipInnerRoomBounds.bounds.Contains(p.transform.position);
            if (errors.Count > errs) Fail("Recall Beacon from inside the facility", errors[errs]);
            else if (!inShip || p.isInsideFactory) Fail("Recall Beacon from inside the facility", $"in ship={inShip} inside facility={p.isInsideFactory}");
            else Pass("Recall Beacon from inside the facility", "back in the ship");
            Drop(it);
        }
    }
}
