using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Queue 5ht, her Q51 answer (2026-12-08): "a way for players to research it that each type of trap doesn't
    /// trigger on them, only on monsters". One research per trap type. Once it's done, a trap the crew set down from a
    /// packed-up item (TrapItems.Place) leaves players alone: a Safe Turret never aims at a player and shoots monsters
    /// instead; a Safe Landmine doesn't go off under players and its blast doesn't hurt them. The game's own traps are
    /// unchanged. Every client learns which traps were set down from the host's "setdowntrap" reply.</summary>
    internal static class SafeTraps
    {
        public const string MineId = "safemine", TurretId = "safeturret";
        const float Range = 30f, ShotEvery = 0.5f, LoseAfter = 1f;

        static readonly HashSet<ulong> setDown = new HashSet<ulong>();
        static readonly Dictionary<ulong, EnemyAI> targets = new Dictionary<ulong, EnemyAI>();
        static readonly Dictionary<ulong, float> lastSeen = new Dictionary<ulong, float>(), nextShot = new Dictionary<ulong, float>();
        static float nextLook;

        /// <summary>Every client: this trap was set down by a player (the host's "setdowntrap" reply).</summary>
        public static void Mark(ulong netId) => setDown.Add(netId);

        public static bool On(string gearId) => Rules.On(gearId) && Store.S.Gear.TryGetValue(gearId, out var p) && p != null && p.Unlocked;

        /// <summary>A trap set down by the crew whose kind has been researched to leave players alone.</summary>
        public static bool Safe(NetworkBehaviour trap, string gearId)
            => setDown.Count > 0 && trap != null && trap.NetworkObject != null && setDown.Contains(trap.NetworkObjectId) && On(gearId);

        /// <summary>Every frame on every client (Runner.Update).</summary>
        public static void Tick()
        {
            if (setDown.Count == 0) return;
            var sor = StartOfRound.Instance;
            if (sor == null || sor.inShipPhase) { setDown.Clear(); targets.Clear(); lastSeen.Clear(); nextShot.Clear(); return; }
            if (!On(TurretId)) return;
            var spawned = NetworkManager.Singleton?.SpawnManager?.SpawnedObjects;
            if (spawned == null) return;
            bool look = Time.time >= nextLook;
            if (look) nextLook = Time.time + 0.25f;
            foreach (var id in setDown)
            {
                if (!spawned.TryGetValue(id, out var no) || no == null) continue;
                var t = no.GetComponentInChildren<Turret>();
                if (t == null) continue;
                if (look) Look(id, t);
                targets.TryGetValue(id, out var e);
                if (!t.turretActive) continue;
                if (e != null && t.turretMode == TurretMode.Firing)
                {
                    // every client turns its own copy of the gun; the game's Update rotates the rod toward the compass
                    t.rotationSpeed = 95f;
                    t.turnTowardsObjectCompass.LookAt(Centre(e) - Vector3.up * 0.15f);
                }
                if (!Net.IsHost) continue;
                if (t.turretMode == TurretMode.Detection && e != null)
                {
                    t.SwitchTurretMode(2); t.SetToModeClientRpc(2);
                    TestLog.Log("TRAP", $"safeturret fires at=\"{e.enemyType?.enemyName}\"");
                }
                else if (t.turretMode == TurretMode.Firing)
                {
                    if (e == null) { if (Time.time - (lastSeen.TryGetValue(id, out var s) ? s : 0f) > LoseAfter) { t.SwitchTurretMode(0); t.SetToModeClientRpc(0); } }
                    else if (Time.time >= (nextShot.TryGetValue(id, out var n) ? n : 0f))
                    {
                        nextShot[id] = Time.time + ShotEvery;
                        e.HitEnemyOnLocalClient(1, (Centre(e) - t.aimPoint.position).normalized, null, true, -1);
                    }
                }
            }
        }

        /// <summary>The nearest living monster the turret can see within its swing.</summary>
        static void Look(ulong id, Turret t)
        {
            EnemyAI best = null; float bestDist = Range;
            var mask = StartOfRound.Instance.collidersAndRoomMask;
            foreach (var e in RoundManager.Instance?.SpawnedEnemies ?? new List<EnemyAI>())
            {
                if (e == null || e.isEnemyDead || e.enemyType == null || !e.enemyType.canDie) continue;
                var c = Centre(e);
                float d = Vector3.Distance(c, t.aimPoint.position);
                if (d >= bestDist || Vector3.Angle(c - t.centerPoint.position, t.forwardFacingPos.forward) > t.rotationRange) continue;
                if (Physics.Linecast(t.aimPoint.position, c, mask, QueryTriggerInteraction.Ignore)) continue;
                best = e; bestDist = d;
            }
            targets[id] = best;
            if (best != null) lastSeen[id] = Time.time;
        }

        static Vector3 Centre(EnemyAI e) => e.eye != null ? e.eye.position : e.transform.position + Vector3.up;

        /// <summary>A Safe Landmine's blast: the game's explosion, but players are skipped (each client hurts only the
        /// monsters it owns, as the game does).</summary>
        static void Blast(Landmine m)
        {
            m.mineAudio.pitch = Random.Range(0.93f, 1.07f);
            m.mineAudio.PlayOneShot(m.mineDetonate, 1f);
            var at = m.transform.position + Vector3.up;
            var me = GameNetworkManager.Instance?.localPlayerController;
            if (me != null)
            {
                float d = Vector3.Distance(me.transform.position, at);
                if (d < 14f) HUDManager.Instance.ShakeCamera(ScreenShakeType.Big);
                else if (d < 25f) HUDManager.Instance.ShakeCamera(ScreenShakeType.Small);
            }
            var hurt = new HashSet<EnemyAI>();
            foreach (var c in Physics.OverlapSphere(at, 6f, 2621448, QueryTriggerInteraction.Collide))
            {
                float d = Vector3.Distance(at, c.transform.position);
                if (Physics.Linecast(at, c.transform.position + Vector3.up * 0.3f, out var hit, 1073742080, QueryTriggerInteraction.Ignore)
                    && (hit.collider.gameObject.layer == 30 || d > 4f)) continue;
                if (c.gameObject.layer == 21)
                {
                    var other = c.gameObject.GetComponentInChildren<Landmine>();
                    if (other != null && other != m && !other.hasExploded && d < 6f) other.StartCoroutine(other.TriggerOtherMineDelayed(other));
                }
                else if (c.gameObject.layer == 19)
                {
                    var e = c.gameObject.GetComponentInChildren<EnemyAICollisionDetect>()?.mainScript;
                    if (e != null && e.IsOwner && d < 4.5f && hurt.Add(e)) { e.HitEnemyOnLocalClient(6); e.HitFromExplosion(d); }
                }
            }
            TestLog.Log("TRAP", "safemine blast");
        }

        // ---------------- patches ----------------
        [HarmonyPatch(typeof(Turret), nameof(Turret.CheckForPlayersInLineOfSight))]
        static class NoPlayerTarget
        {
            static bool Prefix(Turret __instance, ref GameNetcodeStuff.PlayerControllerB __result)
            {
                if (!Safe(__instance, TurretId)) return true;
                __result = null;
                return false;
            }
        }

        /// <summary>Players, their bodies and what they drop don't set off a Safe Landmine; monsters still do
        /// (Weapons.EnemyTripsMine).</summary>
        [HarmonyPatch]
        static class NoPlayerTrigger
        {
            static IEnumerable<System.Reflection.MethodBase> TargetMethods()
            {
                yield return AccessTools.Method(typeof(Landmine), "OnTriggerEnter");
                yield return AccessTools.Method(typeof(Landmine), "OnTriggerExit");
            }
            static bool Prefix(Landmine __instance)
            {
                if (!Safe(__instance, MineId)) return true;
                __instance.localPlayerOnMine = false; // someone standing on it when it became safe can step off
                return false;
            }
        }

        [HarmonyPatch(typeof(Landmine), nameof(Landmine.Detonate))]
        static class SparePlayers
        {
            static bool Prefix(Landmine __instance)
            {
                if (!Safe(__instance, MineId)) return true;
                Blast(__instance);
                return false;
            }
        }
    }
}
