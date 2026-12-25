using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using HarmonyLib;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Test log: one line per thing that happened, each starting "[RNDTEST]", so a test run
    /// can be checked afterwards from BepInEx\LogOutput.log. Format:
    ///   [RNDTEST] t=123.4 host|client AREA event key=value key=value
    /// Switched by [Debug] TestLog (on by default while the mod is in testing). Noisy events are rate-limited per key.</summary>
    internal static class TestLog
    {
        static readonly Dictionary<string, float> lastAt = new Dictionary<string, float>();
        static string session;
        static string KeptPath => System.IO.Path.Combine(BepInEx.Paths.BepInExRootPath, "CompanyRnD-tests.log");
        public static bool On => Plugin.Config2?.TestLog?.Value ?? false;

        public static void Log(string area, string what, float every = 0f, string key = null)
        {
            if (!On) return;
            if (every > 0f)
            {
                key = area + ":" + (key ?? what);
                if (lastAt.TryGetValue(key, out var t) && Time.realtimeSinceStartup - t < every) return;
                lastAt[key] = Time.realtimeSinceStartup;
            }
            var line = $"[RNDTEST] t={Time.realtimeSinceStartup:0.0} {(Net.IsHost ? "host" : "client")} {area} {what}";
            Plugin.Log.LogInfo(line);
            // also kept across launches (LogOutput.log is wiped every time the game starts)
            try
            {
                if (session == null) { session = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"); System.IO.File.AppendAllText(KeptPath, $"\n===== session {session} =====\n"); }
                System.IO.File.AppendAllText(KeptPath, $"{System.DateTime.Now:HH:mm:ss} {line}\n");
            }
            catch { /* the kept copy is a convenience: the line is already in the game's log */ }
        }

        public static string P(Vector3 v) => $"({v.x:0.0},{v.y:0.0},{v.z:0.0})";
        public static string E(EnemyAI e) => e == null ? "none" : $"{e.enemyType?.enemyName ?? e.name}#{e.NetworkObjectId}";

        /// <summary>Start of a session: what loaded, so a missing piece shows up straight away.</summary>
        public static void Startup()
        {
            if (!On) return;
            Log("STARTUP", $"version={Plugin.Version} bundle={(Stations.Bundle != null)} gear={Catalog.Gear.Count}");
            var patched = Harmony.GetAllPatchedMethods().Count(m => Harmony.GetPatchInfo(m)?.Owners?.Contains(Plugin.Guid) == true);
            Log("STARTUP", $"harmony_patched_methods={patched}");
        }

        // ---------------- enemy damage: every hit, with HP before and after ----------------
        [HarmonyPatch(typeof(EnemyAI), nameof(EnemyAI.HitEnemyOnLocalClient))]
        internal static class EnemyHitLog
        {
            static void Prefix(EnemyAI __instance, int force, PlayerControllerB playerWhoHit)
            {
                if (!On || __instance == null) return;
                var held = playerWhoHit?.currentlyHeldObjectServer?.itemProperties?.itemName ?? "none";
                Log("DAMAGE", $"enemy={E(__instance)} force={force} hp_before={__instance.enemyHP} weapon=\"{held}\" frozen={FreezeRay.IsFrozen(__instance)}");
            }
        }

        // The patches from here down only write test-log lines (Debug builds, with the test log on); none changes the game.
        [HarmonyPatch(typeof(EnemyAI), nameof(EnemyAI.KillEnemy))]
        internal static class EnemyDeathLog
        {
            static void Prefix(EnemyAI __instance, bool destroy) { if (On) Log("DAMAGE", $"enemy_killed={E(__instance)} destroy={destroy}"); }
        }

        // Logs each stun and how long it lasts.
        [HarmonyPatch(typeof(EnemyAI), nameof(EnemyAI.SetEnemyStunned))]
        internal static class StunLog
        {
            static void Postfix(EnemyAI __instance, bool setToStunned, float setToStunTime)
            {
                if (On && setToStunned) Log("STUN", $"enemy={E(__instance)} seconds={setToStunTime:0.0} timer={__instance.stunNormalizedTimer:0.00}", 0.5f, E(__instance));
            }
        }

        // ---------------- player damage: shows Plating / Featherfall at work ----------------
        [HarmonyPatch(typeof(PlayerControllerB), nameof(PlayerControllerB.DamagePlayer))]
        internal static class PlayerDamageLog
        {
            [HarmonyPriority(Priority.Last)]
            static void Prefix(PlayerControllerB __instance, int damageNumber, bool fallDamage, CauseOfDeath causeOfDeath)
            {
                if (!On || __instance != GameNetworkManager.Instance?.localPlayerController) return;
                Log("PLAYER", $"damage_taken={damageNumber} fall={fallDamage} cause={causeOfDeath} hp={__instance.health} plating={Effects.LevelOf(__instance, "plating")} featherfall={Effects.LevelOf(__instance, "featherfall")}");
            }
        }

        // Logs the local player's death and its cause.
        [HarmonyPatch(typeof(PlayerControllerB), "KillPlayer")]
        internal static class PlayerDeathLog
        {
            static void Prefix(PlayerControllerB __instance, CauseOfDeath causeOfDeath)
            {
                if (On && __instance == GameNetworkManager.Instance?.localPlayerController) Log("PLAYER", $"died cause={causeOfDeath} at={P(__instance.transform.position)}");
            }
        }

        // ---------------- landmines: placed, armed, exploded ----------------
        [HarmonyPatch(typeof(Landmine), nameof(Landmine.Detonate))]
        internal static class MineLog
        {
            static void Prefix(Landmine __instance) { if (On) Log("MINE", $"detonated at={P(__instance.transform.position)} ours={(__instance.GetComponentInParent<Weapons.EnemyTripsMine>() != null)}"); }
        }

        // Logs a landmine being switched on or off.
        [HarmonyPatch(typeof(Landmine), "ToggleMineEnabledLocalClient")]
        internal static class MineToggleLog
        {
            static void Postfix(Landmine __instance, bool enabled) { if (On) Log("MINE", $"armed={enabled} at={P(__instance.transform.position)}"); }
        }

        // Logs a turret being switched on or off.
        [HarmonyPatch(typeof(Turret), "ToggleTurretEnabledLocalClient")]
        internal static class TurretToggleLog
        {
            static void Postfix(Turret __instance, bool enabled) { if (On) Log("TURRET", $"active={enabled} at={P(__instance.transform.position)}"); }
        }

        // Logs a door being unlocked.
        [HarmonyPatch(typeof(DoorLock), nameof(DoorLock.UnlockDoor))]
        internal static class DoorLog
        {
            static void Prefix(DoorLock __instance) { if (On) Log("DOOR", $"unlocked at={P(__instance.transform.position)}"); }
        }

        // ---------------- the shotgun: shells and reloads ----------------
        [HarmonyPatch(typeof(ShotgunItem), "ShootGun")]
        internal static class ShotLog
        {
            static void Postfix(ShotgunItem __instance) { if (On) Log("SHOTGUN", $"fired shells_left={__instance.shellsLoaded} max={VanillaUpgrades.MaxShells()} holder={(__instance.playerHeldBy != null ? "player" : "none (nutcracker or a misfire)")}"); }
        }

        // Logs each reload with the shell count.
        [HarmonyPatch(typeof(ShotgunItem), "ReloadGunEffectsClientRpc")]
        internal static class ReloadLog
        {
            static void Postfix(ShotgunItem __instance) { if (On) Log("SHOTGUN", $"reloaded shells={__instance.shellsLoaded} max={VanillaUpgrades.MaxShells()}"); }
        }

        // ---------------- holding things: what's in hand, weight ----------------
        static GrabbableObject lastHeld;
        public static void TickHeld(PlayerControllerB p)
        {
            if (!On || p == null) return;
            var h = p.currentlyHeldObjectServer;
            if (h == lastHeld) return;
            lastHeld = h;
            if (h == null) return;
            var gi = h as GearItem;
            var rends = h.GetComponentsInChildren<Renderer>(true);
            Log("HOLD", $"item=\"{h.itemProperties?.itemName}\" gear={(gi != null ? gi.GearId : "-")} uses={(gi != null ? gi.UsesLeft.ToString() : "-")} " +
                        $"renderers={rends.Length} visible_renderers={rends.Count(r => r.enabled && r.gameObject.activeInHierarchy)} " +
                        $"pink={rends.Any(r => r.sharedMaterials.Any(m => m != null && m.shader != null && !m.shader.isSupported))} carry_weight={p.carryWeight:0.00}");
        }
    }
}
