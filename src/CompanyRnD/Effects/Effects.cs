using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using HarmonyLib;
using UnityEngine;

namespace CompanyRnD
{
    internal static class Effects
    {
        public static float FeatherfallMult(float level) => level >= 5 ? 0f : Mathf.Pow(0.6f, level);
        public static float PlatingMult(float level) => Mathf.Pow(0.85f, level);

        public static string PlayerKey(PlayerControllerB p) =>
            p == null ? null : p.playerSteamId != 0 ? p.playerSteamId.ToString() : p.playerUsername;

        /// <summary>A player's own timed effects from this gear (from kits used before 2026-12-05, kept in old saves).</summary>
        public static IEnumerable<ActiveEffect> Affecting(string playerKey, string gearId) =>
            playerKey != null && Store.S.Players.TryGetValue(playerKey, out var mine) ? mine.Where(e => e.GearId == gearId) : Enumerable.Empty<ActiveEffect>();

        /// <summary>Passive upgrades researched at a robot work for the whole crew for the rest of the save, at the researched
        /// effect level, with nothing to buy or turn back on (the user, 2026-12-05). 0 = not researched, or not passive.
        /// Read from the shared save, so every player (late joiners too, once the host's state arrives) gets the same.</summary>
        public static int ResearchedLevel(string gearId)
        {
            if (gearId == null || !Catalog.IsPassive(Catalog.Get(gearId))) return 0;
            return Store.S.Gear.TryGetValue(gearId, out var p) && p.Unlocked ? Mathf.Max(1, p.EffectLevel) : 0;
        }

        /// <summary>The level a player's gear works at (0 = they don't have it, or it's turned off).</summary>
        public static float LevelOf(PlayerControllerB p, string gearId)
        {
            if (!Rules.On(gearId)) return 0f;
            var key = PlayerKey(p);
            if (key == null) return 0f;
            int level = Mathf.Max(ResearchedLevel(gearId), Affecting(key, gearId).Select(e => e.Level).DefaultIfEmpty(0).Max());
            return level <= 0 ? 0f : Rules.Effect(gearId, level);
        }
    }

    [HarmonyPatch(typeof(PlayerControllerB), nameof(PlayerControllerB.DamagePlayer))]
    internal static class DamagePatch
    {
        // Damage is applied on the client that owns the player, so this runs for the local player.
        static void Prefix(PlayerControllerB __instance, ref int damageNumber, bool fallDamage, CauseOfDeath causeOfDeath)
        {
            if (__instance != GameNetworkManager.Instance?.localPlayerController) return;
            float mult = 1f;
            if (fallDamage || causeOfDeath == CauseOfDeath.Gravity)
            {
                float f = Effects.LevelOf(__instance, "featherfall");
                if (f > 0) mult *= Effects.FeatherfallMult(f);
            }
            float pl = Effects.LevelOf(__instance, "plating");
            if (pl > 0) mult *= Effects.PlatingMult(pl);
            if (mult < 1f) damageNumber = Mathf.Max(0, Mathf.RoundToInt(damageNumber * mult));
        }
    }
}
