using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

namespace CompanyRnD
{
    // Self-test on a moon: each weapon and gadget, and the helpers they use. See SelfTestMoon.cs.
    internal static partial class SelfTest
    {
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
