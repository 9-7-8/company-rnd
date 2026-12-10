using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    // Self-test: 5ib, safe traps everywhere (not only set-down ones), Safe Spike Traps, and other mods' traps when installed.
    // See SelfTest.cs.
    internal static partial class SelfTest
    {
        static IEnumerator SafeTrapsTest()
        {
            yield return SafeSpawnedMineCase();
            yield return SafeSpikeCase();
            yield return SafeModdedCases();
        }

        static Vector3 FloorNear(float dist, float side = 0f)
        {
            var at = P.transform.position + P.transform.forward * dist + P.transform.right * side;
            if (Physics.Raycast(at + Vector3.up * 2f, Vector3.down, out var floor, 6f, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore)) at = floor.point;
            return at;
        }

        static GameObject SpawnTrap(GameObject prefab, Vector3 at)
        {
            var go = UnityEngine.Object.Instantiate(prefab, at, Quaternion.identity, RoundManager.Instance.mapPropsContainer?.transform);
            go.GetComponent<NetworkObject>()?.Spawn(true);
            return go;
        }

        static void Gone(GameObject go)
        {
            var no = go != null ? go.GetComponent<NetworkObject>() : null;
            if (no != null && no.IsSpawned) no.Despawn(true);
        }

        /// <summary>A landmine nobody set down is safe too once researched, and a monster on it sets it off.</summary>
        static IEnumerator SafeSpawnedMineCase()
        {
            var prefab = TrapItems.Prefab<Landmine>();
            if (prefab == null) { Fail("safe landmine (not set down)", "the game has none to copy"); yield break; }
            var p = Store.S.Progress(SafeTraps.MineId); bool keep = p.Unlocked;
            p.Unlocked = true;
            var at = FloorNear(5f);
            var go = SpawnTrap(prefab, at);
            var m = go.GetComponentInChildren<Landmine>();
            yield return new WaitForSecondsRealtime(2.5f);
            Check("safe landmine (not set down): researched, it leaves players alone", () => SafeTraps.Safe(m, SafeTraps.MineId) ? null : "not safe");
            int health = P.health;
            var bug = SpawnBug(m.transform.position, 0f);
            float until = Time.realtimeSinceStartup + 8f;
            while (m != null && !m.hasExploded && Time.realtimeSinceStartup < until) yield return null;
            yield return new WaitForSecondsRealtime(1f);
            Check("safe landmine (not set down): a monster on it sets it off", () => bug == null ? "no Hoarding bug to spawn" : m != null && m.hasExploded ? null : $"didn't go off, {State(bug)}");
            Check("safe landmine (not set down): its blast spares a player 5 m away", () => P.isPlayerDead ? "the player died" : P.health < health ? $"health {health} -> {P.health}" : null);
            Kill(bug);
            Gone(go);
            p.Unlocked = keep;
            yield return new WaitForSecondsRealtime(0.5f);
        }

        /// <summary>Safe Spike Traps: the spikes pass through a player; a laser-triggered one slams for a monster.</summary>
        static IEnumerator SafeSpikeCase()
        {
            var prefab = TrapItems.Prefab<SpikeRoofTrap>();
            if (prefab == null) { Fail("safe spike trap", "the game has none to copy"); yield break; }
            Check("safe spike trap: a research project", () => Catalog.Get(SafeTraps.SpikeId) != null ? null : "missing");
            var p = Store.S.Progress(SafeTraps.SpikeId); bool keep = p.Unlocked;
            p.Unlocked = false;
            var go = SpawnTrap(prefab, FloorNear(6f));
            var t = go.GetComponentInChildren<SpikeRoofTrap>();
            Check("safe spike trap: the game's own trap until researched", () => SafeTraps.Safe(t, SafeTraps.SpikeId) ? "safe already" : null);
            p.Unlocked = true;
            yield return new WaitForSecondsRealtime(1f);
            // the spikes come down on the player
            t.slammingDown = true;
            t.timeSinceMovingUp = Time.realtimeSinceStartup - 5f;
            t.OnTriggerStay(P.GetComponent<Collider>());
            yield return new WaitForSecondsRealtime(0.3f);
            Check("safe spike trap: researched, the spikes don't crush a player", () => P.isPlayerDead ? "the player died" : null);
            t.slammingDown = false;
            // a laser-triggered one: a monster under the laser
            t.slamOnIntervals = false;
            t.timeSinceMovingUp = Time.realtimeSinceStartup - 5f;
            var under = Physics.Raycast(t.laserEye.position, t.laserEye.forward, out var floor, 10f, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore)
                ? floor.point : t.laserEye.position + t.laserEye.forward * 3f;
            Note($"spike trap: laser eye {t.laserEye.position}, floor under it {under} ({Vector3.Distance(t.laserEye.position, under):0.0} m)");
            var bug = SpawnBug(under, 0f);
            bool slammed = false;
            float until = Time.realtimeSinceStartup + 6f;
            while (!slammed && Time.realtimeSinceStartup < until) { slammed |= t.slammingDown; yield return null; }
            Check("safe spike trap: a laser-triggered one slams for a monster", () => bug == null ? "no Hoarding bug to spawn" : slammed ? null : $"no slam, {State(bug)}");
            Kill(bug);
            yield return new WaitForSecondsRealtime(1f);
            Gone(go);
            p.Unlocked = keep;
        }

        static GameObject NetPrefab(Func<GameObject, bool> match) =>
            NetworkManager.Singleton.NetworkConfig.Prefabs.Prefabs.Select(x => x?.Prefab).FirstOrDefault(g => g != null && match(g));

        /// <summary>Other mods' traps, each only when its mod is installed (the RnD-SelfTest-Traps profile has them).</summary>
        static IEnumerator SafeModdedCases()
        {
            var M = typeof(SafeTraps.Modded);
            Type bertha = SafeTraps.Modded.Bertha, seamine = SafeTraps.Modded.Seamine, corrosion = SafeTraps.Modded.Corrosion, att = SafeTraps.Modded.Attachable;
            Note($"modded traps found: Bertha {bertha != null}, Seamine {seamine != null}, corrosion {corrosion != null}, Bozoros {att != null}; projects {string.Join(", ", SafeTraps.ModdedIds)}");
            if (bertha == null && seamine == null && corrosion == null && att == null) yield break;
            foreach (var (type, id, name) in new[] { (bertha, SafeTraps.BerthaId, "Big Bertha"), (seamine, SafeTraps.SeamineId, "Old Seamine") })
            {
                if (type == null) continue;
                yield return SafeModdedMine(type, id, name);
            }
            if (corrosion != null) yield return SafeCorrosionCase(corrosion);
            if (att != null)
            {
                yield return SafeBozorosCase("BozorosBananaPeel", SafeTraps.PeelId, "banana peel", att);
                yield return SafeBozorosCase("GullibleWriting", SafeTraps.WritingId, "gullible writing", att);
            }
        }

        static IEnumerator SafeModdedMine(Type type, string id, string name)
        {
            Check($"safe {name}: a research project", () => Catalog.Get(id) != null ? null : "missing");
            var prefab = NetPrefab(g => g.GetComponentInChildren(type, true) != null);
            if (prefab == null) { Fail($"safe {name}", "no network prefab to copy"); yield break; }
            var p = Store.S.Progress(id); bool keep = p.Unlocked;
            p.Unlocked = true;
            var go = SpawnTrap(prefab, FloorNear(7f));
            var trap = go.GetComponentInChildren(type);
            var done = AccessTools.Field(type, "hasExploded");
            yield return new WaitForSecondsRealtime(2.5f);
            AccessTools.Method(type, "OnTriggerEnter").Invoke(trap, new object[] { P.GetComponent<Collider>() });
            yield return new WaitForSecondsRealtime(0.5f);
            Check($"safe {name}: stepping on it does nothing", () => (bool)done.GetValue(trap) ? "it went off" : null);
            int health = P.health;
            var trig = go.GetComponentsInChildren<Collider>().Where(c => c.isTrigger).Select(c => $"{c.GetType().Name} {c.bounds.center} {c.bounds.size} on={c.enabled}");
            Note($"{name}: trap at {trap.transform.position}, root at {go.transform.position}, triggers: {string.Join("; ", trig)}");
            var bug = SpawnBug(trap.transform.position, 0f);
            float until = Time.realtimeSinceStartup + 6f;
            while (!(bool)done.GetValue(trap) && Time.realtimeSinceStartup < until) yield return null;
            Check($"safe {name}: a monster on it sets it off", () => bug == null ? "no Hoarding bug to spawn" : (bool)done.GetValue(trap) ? null : $"didn't go off, {State(bug)} at {bug.transform.position}");
            yield return new WaitForSecondsRealtime(8f); // its fuse, then the blast
            Check($"safe {name}: its blast spares a player 7 m away", () => P.isPlayerDead ? "the player died" : P.health < health ? $"health {health} -> {P.health}" : null);
            Note($"{name}: after the blast, {State(bug)}");
            Kill(bug);
            Gone(go);
            p.Unlocked = keep;
        }

        static IEnumerator SafeCorrosionCase(Type type)
        {
            Check("safe corrosion: a research project", () => Catalog.Get(SafeTraps.CorrosionId) != null ? null : "missing");
            var prefab = NetPrefab(g => g.GetComponentInChildren(type, true) != null);
            if (prefab == null) { Fail("safe corrosion", "no network prefab to copy"); yield break; }
            var p = Store.S.Progress(SafeTraps.CorrosionId); bool keep = p.Unlocked;
            p.Unlocked = true;
            var go = SpawnTrap(prefab, FloorNear(5f));
            var trap = go.GetComponentInChildren(type);
            yield return new WaitForSecondsRealtime(2.5f);
            Check("safe corrosion: researched, it leaves players alone", () => SafeTraps.Safe(trap, SafeTraps.CorrosionId) ? null : "not safe");
            var bug = SpawnBug(trap.transform.position, 0f);
            int hp = bug != null ? bug.enemyHP : 0;
            float until = Time.realtimeSinceStartup + 6f;
            while (bug != null && !bug.isEnemyDead && bug.enemyHP >= hp && Time.realtimeSinceStartup < until) yield return null;
            Check("safe corrosion: a monster walking into it is hurt", () => bug == null ? "no Hoarding bug to spawn" : bug.isEnemyDead || bug.enemyHP < hp ? null : State(bug));
            Kill(bug);
            Gone(go);
            p.Unlocked = keep;
        }

        static IEnumerator SafeBozorosCase(string prefabName, string id, string name, Type attachable)
        {
            Check($"safe {name}: a research project", () => Catalog.Get(id) != null ? null : "missing");
            var prefab = NetPrefab(g => g.name == prefabName);
            if (prefab == null) { Fail($"safe {name}", "no network prefab to copy"); yield break; }
            var p = Store.S.Progress(id); bool keep = p.Unlocked;
            p.Unlocked = true;
            GameObject go;
            if (id == SafeTraps.WritingId)
            {
                // it removes itself when it isn't placed on a wall, so here it isn't networked at all and is made
                // harmless directly (the same code Tick runs; finding spawned ones is checked with the banana peel)
                go = UnityEngine.Object.Instantiate(prefab, FloorNear(5f), Quaternion.identity);
                SafeTraps.Tame(go);
            }
            else
            {
                go = SpawnTrap(prefab, FloorNear(5f));
                yield return new WaitForSecondsRealtime(3f);
            }
            if (go == null) { Fail($"safe {name}", "it went away by itself"); p.Unlocked = keep; yield break; }
            var off = AccessTools.Field(attachable, "attachDisabled");
            var parts = go.GetComponentsInChildren(attachable, true);
            Check($"safe {name}: researched, it can't grab or launch a player", () => go == null ? "it's gone" : parts.Length == 0 ? "no player parts found"
                : parts.All(x => (bool)off.GetValue(x)) ? null : $"{parts.Count(x => !(bool)off.GetValue(x))} of {parts.Length} parts still work");
            if (id == SafeTraps.PeelId && go != null)
            {
                SafeTraps.LastSlip = null;
                var bug = SpawnBug(go.transform.position, 0f);
                bool stunned = false;
                float until = Time.realtimeSinceStartup + 6f;
                while (go != null && Time.realtimeSinceStartup < until) { stunned |= bug != null && bug.stunNormalizedTimer > 0f; yield return null; }
                var slipped = SafeTraps.LastSlip;
                Check($"safe {name}: a monster slips on it, and the peel is used up", () => bug == null ? "no Hoarding bug to spawn" : go != null ? $"peel still there, {State(bug)}"
                    : stunned ? null : $"the peel went but the bug wasn't stunned (slipped: {(slipped == null ? "nobody" : slipped == bug ? "the bug" : slipped.enemyType?.enemyName)}, can be stunned {bug.enemyType.canBeStunned})");
                Kill(bug);
            }
            if (go != null && go.GetComponent<NetworkObject>()?.IsSpawned != true) UnityEngine.Object.Destroy(go); else Gone(go);
            p.Unlocked = keep;
        }
    }
}
