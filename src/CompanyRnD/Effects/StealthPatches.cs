using System.Linq;
using GameNetcodeStuff;
using HarmonyLib;
using UnityEngine;

namespace CompanyRnD
{
    // ---------------- Hushed Steps: noises you make reach less far ----------------
    [HarmonyPatch(typeof(RoundManager), nameof(RoundManager.PlayAudibleNoise))]
    internal static class HushedStepsPatch
    {
        static void Prefix(Vector3 noisePosition, ref float noiseRange, ref float noiseLoudness)
        {
            var players = StartOfRound.Instance?.allPlayerScripts;
            if (players == null) return;
            foreach (var pl in players)
            {
                if (pl == null || !pl.isPlayerControlled || (pl.transform.position - noisePosition).sqrMagnitude > 2.25f) continue;
                float lvl = Effects.LevelOf(pl, "hushed");
                if (lvl <= 0) return;
                float m = GearEffects.HushedMult(lvl);
                noiseRange *= m; noiseLoudness *= m;
                return;
            }
        }
    }

    // ---------------- Low Profile: enemies have to be closer to see you ----------------
    [HarmonyPatch(typeof(EnemyAI))]
    internal static class LowProfilePatch
    {
        static bool Hidden(EnemyAI ai, PlayerControllerB pl, int range)
        {
            if (pl == null) return false;
            if (Specimens.Unseen(pl)) { TestLog.Log("UNSEEN", $"enemy={TestLog.E(ai)} ignored_player={pl.playerClientId} (cloak or spore cloud)", 2f, "unseen" + ai.NetworkObjectId); return true; }
            float lvl = Effects.LevelOf(pl, "lowprofile");
            if (lvl <= 0) return false;
            var eye = ai.eye != null ? ai.eye.position : ai.transform.position;
            return Vector3.Distance(eye, pl.gameplayCamera.transform.position) > range * GearEffects.LowProfileMult(lvl);
        }

        // The game's four "which players can this monster see" checks: a hidden player is taken out of each answer.
        [HarmonyPostfix, HarmonyPatch(nameof(EnemyAI.CheckLineOfSightForPlayer))]
        static void One(EnemyAI __instance, int range, ref PlayerControllerB __result)
        { if (Hidden(__instance, __result, range)) __result = null; }

        // The closest-player check: a hidden player isn't the answer.
        [HarmonyPostfix, HarmonyPatch(nameof(EnemyAI.CheckLineOfSightForClosestPlayer))]
        static void Closest(EnemyAI __instance, int range, ref PlayerControllerB __result)
        { if (Hidden(__instance, __result, range)) __result = null; }

        // The all-players check that fills an array: hidden players are taken out and the rest moved up.
        [HarmonyPostfix, HarmonyPatch(nameof(EnemyAI.GetAllPlayersInLineOfSightNonAlloc),
            new[] { typeof(PlayerControllerB[]), typeof(float), typeof(int), typeof(Transform), typeof(float), typeof(int) })]
        static void AllNonAlloc(EnemyAI __instance, PlayerControllerB[] playersArray, int range, ref int __result)
        {
            if (playersArray == null || __result <= 0) return;
            int n = 0;
            for (int i = 0; i < __result && i < playersArray.Length; i++)
                if (!Hidden(__instance, playersArray[i], range)) playersArray[n++] = playersArray[i];
            for (int i = n; i < __result && i < playersArray.Length; i++) playersArray[i] = null;
            __result = n;
        }

        // The all-players check that returns a new array (null when it sees nobody, as the game does).
        [HarmonyPostfix, HarmonyPatch(nameof(EnemyAI.GetAllPlayersInLineOfSight))]
        static void All(EnemyAI __instance, int range, ref PlayerControllerB[] __result)
        {
            if (__result == null) return;
            var kept = __result.Where(p => !Hidden(__instance, p, range)).ToArray();
            __result = kept.Length > 0 ? kept : null;
        }
    }
}
