using System.Collections;
using System.Linq;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    // Frag Grenade, upgraded Stun grenade and Portable Mine. See Weapons.cs.
    internal static partial class Weapons
    {
        // ---------------- grenades ----------------
        static bool fragExploding;

        /// <summary>A Portable Mine skips the grenade's explosion entirely (sound, flash, effect): when its timer runs out it
        /// quietly arms a landmine where it lies. 0.20.7: the empty casing stays (a step short of the mine, toward whoever
        /// threw it), to be reloaded with a Mine Charge.</summary>
        [HarmonyPatch(typeof(StunGrenadeItem), "ExplodeStunGrenade")]
        internal static class MineArmsPatch
        {
            [HarmonyPriority(Priority.First)]
            static bool Prefix(StunGrenadeItem __instance)
            {
                if (!Is(__instance, MineName)) return true;
                if (__instance.hasExploded) return false;
                __instance.hasExploded = true;
                if (Net.IsHost) PlaceMine(SafeSpot(__instance));
                if (__instance.playerThrownBy != null) __instance.playerThrownBy.activatingItem = false;
                Spent(__instance);
                return false;
            }
        }

        [HarmonyPatch(typeof(StunGrenadeItem), "ExplodeStunGrenade")]
        internal static class GrenadePatch
        {
            static void Prefix(StunGrenadeItem __instance, out bool __state)
            {
                __state = !__instance.hasExploded; // only act on the real explosion
                if (__state && Is(__instance, FragName)) fragExploding = true; // no flash
            }

            static System.Exception Finalizer(System.Exception __exception) { fragExploding = false; return __exception; }

            static void Postfix(StunGrenadeItem __instance, bool __state)
            {
                fragExploding = false;
                if (__state && Is(__instance, FragName)) Spent(__instance); // 0.20.7: the casing stays, to reload
                if (!__state) return;
                var at = __instance.transform.position + Vector3.up * 0.2f;
                if (Is(__instance, FragName))
                {
                    float lvl = Level("frag");
                    // every player's game runs this, the way landmines do: each handles its own player and the enemies
                    TestLog.Log("FRAG", $"exploded at={TestLog.P(at)} kill_m={2f + 0.5f * lvl:0.0} hurt_m={5f + lvl:0} lvl={lvl} enemies_within_hurt={Object.FindObjectsOfType<EnemyAI>().Count(x => !x.isEnemyDead && Vector3.Distance(x.transform.position, at) < 5f + lvl)}");
                    Landmine.SpawnExplosion(at, true, 2f + 0.5f * lvl, 5f + lvl, Rules.Whole(40 + 10 * lvl), 0f, null, false);
                }
                else if (__instance.itemProperties?.itemName == "Stun grenade") VanillaUpgrades.OnStunGrenade(__instance, at);

            }
        }

        /// <summary>Our grenades are gone once they go off (the user, 2026-11-27: thrown ones were left lying there). A thrown
        /// grenade isn't in anyone's hand, so the game's own clean-up doesn't remove it: hide it in every game at once, and
        /// the host deletes it a moment later (after its sound).</summary>
        static void Vanish(GrabbableObject g)
        {
            if (g == null) return;
            foreach (var r in g.GetComponentsInChildren<Renderer>()) r.enabled = false;
            g.grabbable = false; g.grabbableToEnemies = false;
            foreach (var c in g.GetComponentsInChildren<Collider>()) c.enabled = false;
            TestLog.Log("GRENADE", $"vanished item=\"{g.itemProperties?.itemName}\" held={g.isHeld}");
            if (Net.IsHost) StartOfRound.Instance.StartCoroutine(DespawnLater(g, 2f));
        }

        static IEnumerator DespawnLater(GrabbableObject g, float seconds)
        {
            yield return new WaitForSeconds(seconds);
            if (g != null && g.NetworkObject != null && g.NetworkObject.IsSpawned && !g.isHeld) g.NetworkObject.Despawn(true);
        }

        /// <summary>A frag grenade blows up instead of flashing.</summary>
        [HarmonyPatch(typeof(StunGrenadeItem), "StunExplosion")]
        internal static class NoFlashPatch
        {
            static bool Prefix() => !fragExploding;
        }

        // ---------------- Portable Mine ----------------
        static GameObject minePrefab;
        /// <summary>Where a Portable Mine arms (the user, 2026-11-27: it armed under her and killed her). If it never left the
        /// thrower's hands, or landed right by them, it goes 2.5 m ahead of them instead (short of any wall).</summary>
        static Vector3 SafeSpot(StunGrenadeItem g)
        {
            var at = g.transform.position;
            var who = g.playerThrownBy ?? g.playerHeldBy ?? Nearest(at);
            if (who == null) return at;
            var feet = who.transform.position;
            if (!g.isHeld && Vector3.Distance(new Vector3(at.x, feet.y, at.z), feet) > 2f) { TestLog.Log("MINE", $"lands_where_thrown at={TestLog.P(at)} from_player={Vector3.Distance(at, feet):0.0}"); return Beyond(at, feet); }
            TestLog.Log("MINE", $"moved_ahead held={g.isHeld} landed={TestLog.P(at)} player={TestLog.P(feet)}");
            var fwd = Vector3.ProjectOnPlane(who.transform.forward, Vector3.up).normalized;
            float dist = 2.5f;
            if (Physics.Raycast(feet + Vector3.up * 0.5f, fwd, out var wall, dist, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore))
                dist = Mathf.Max(1.3f, wall.distance - 0.4f);
            return feet + fwd * dist + Vector3.up * 0.3f;
        }

        /// <summary>0.20.7: the mine arms 1.5 m past where its casing landed, away from the thrower (short of any wall), so the
        /// empty casing can be picked up without stepping on it.</summary>
        static Vector3 Beyond(Vector3 at, Vector3 from)
        {
            var dir = Vector3.ProjectOnPlane(at - from, Vector3.up);
            if (dir.sqrMagnitude < 0.01f) return at;
            dir.Normalize();
            float dist = 1.5f;
            if (Physics.Raycast(at + Vector3.up * 0.3f, dir, out var wall, dist + 0.4f, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore))
                dist = Mathf.Max(0f, wall.distance - 0.4f);
            return at + dir * dist;
        }

        static GameNetcodeStuff.PlayerControllerB Nearest(Vector3 at) =>
            StartOfRound.Instance?.allPlayerScripts?.Where(pl => pl != null && pl.isPlayerControlled && !pl.isPlayerDead)
                .OrderBy(pl => Vector3.Distance(pl.transform.position, at)).FirstOrDefault();

        public static void PlaceMine(Vector3 at)
        {
            if (!Net.IsHost) return;
            if (minePrefab == null)
                minePrefab = TrapItems.Prefab<Landmine>();
            if (minePrefab == null) { Plugin.Log.LogWarning("Portable Mine: no landmine found in the game's moons"); return; }
            var parent = RoundManager.Instance?.mapPropsContainer != null ? RoundManager.Instance.mapPropsContainer.transform : null;
            if (Physics.Raycast(at + Vector3.up * 0.5f, Vector3.down, out var hit, 3f, StartOfRound.Instance.collidersAndRoomMaskAndDefault)) at = hit.point;
            TestLog.Log("MINE", $"placed at={TestLog.P(at)}");
            var go = Object.Instantiate(minePrefab, at, Quaternion.identity, parent);
            go.GetComponent<NetworkObject>().Spawn(true);
            go.AddComponent<EnemyTripsMine>();
            var mine = go.GetComponentInChildren<Landmine>();
            if (mine != null) StartOfRound.Instance.StartCoroutine(ArmWhenClear(mine));
        }

        /// <summary>A new mine stays off until nobody is standing on or right beside it (up to 10 s), then arms.</summary>
        static IEnumerator ArmWhenClear(Landmine mine)
        {
            mine.ToggleMineServerRpc(false);
            yield return new WaitForSeconds(1f);
            float give = Time.time + 10f;
            while (mine != null && Time.time < give &&
                   StartOfRound.Instance.allPlayerScripts.Any(pl => pl != null && pl.isPlayerControlled && !pl.isPlayerDead && Vector3.Distance(pl.transform.position, mine.transform.position) < 1.6f))
                yield return new WaitForSeconds(0.25f);
            if (mine != null && !mine.hasExploded) mine.ToggleMineServerRpc(true);
        }

        /// <summary>Host only: an enemy standing on one of our mines sets it off (vanilla mines only react to players).</summary>
        internal class EnemyTripsMine : MonoBehaviour
        {
            Landmine mine; float next;
            void Start() { mine = GetComponentInChildren<Landmine>(); }
            void Update()
            {
                if (mine == null || mine.hasExploded || !mine.mineActivated || Time.time < next) return;
                next = Time.time + 0.25f;
                foreach (var e in RoundManager.Instance.SpawnedEnemies)
                    if (e != null && !e.isEnemyDead && Vector3.Distance(e.transform.position, mine.transform.position) < 1.3f)
                    { mine.ExplodeMineServerRpc(); enabled = false; return; }
            }
        }
    }
}
