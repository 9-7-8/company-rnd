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

        /// <summary>The effects from this gear that work for a player: their own, or anyone's if it's Global.</summary>
        public static IEnumerable<ActiveEffect> Affecting(string playerKey, string gearId)
        {
            if (Rules.IsGlobal(gearId)) return Store.S.Players.Values.SelectMany(l => l).Where(e => e.GearId == gearId);
            return playerKey != null && Store.S.Players.TryGetValue(playerKey, out var mine) ? mine.Where(e => e.GearId == gearId) : Enumerable.Empty<ActiveEffect>();
        }

        /// <summary>The level a player's gear works at (0 = they don't have it, or it's turned off).</summary>
        public static float LevelOf(PlayerControllerB p, string gearId)
        {
            if (!Rules.On(gearId)) return 0f;
            var key = PlayerKey(p);
            if (key == null) return 0f;
            int level = Affecting(key, gearId).Select(e => e.Level).DefaultIfEmpty(0).Max();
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

    /// <summary>Show our prompt in the game's own crosshair hover tip (same font, place and icon as "Grab : [E]").</summary>
    [HarmonyPatch(typeof(PlayerControllerB), "SetHoverTipAndCurrentInteractTrigger")]
    internal static class HoverTipPatch
    {
        static void Postfix(PlayerControllerB __instance)
        {
            var tip = Runner.HoverTip;
            if (tip == null || __instance != GameNetworkManager.Instance?.localPlayerController || __instance.cursorTip == null) return;
            __instance.cursorTip.text = tip;
            if (__instance.cursorIcon != null) { __instance.cursorIcon.enabled = true; __instance.cursorIcon.sprite = __instance.grabItemIcon; }
        }
    }

    [HarmonyPatch(typeof(StartOfRound), "Start")]
    internal static class StartPatch
    {
        static void Postfix()
        {
            if (Net.IsHost) Store.Load(); else Store.S = Store.NewState();
            CompanyStorage.StartSession();
            Rules.StartSession();
            Delivery.StartSession();
            if (Net.IsHost && Store.S.PricePlayers <= 0) Store.S.PricePlayers = StartOfRound.Instance.connectedPlayersAmount + 1; // nothing sent or saved while the game is still loading: a new save, or one from before this was counted
            Net.Init();
            Runner.LogItemNamesOnce();
        }
    }

    [HarmonyPatch(typeof(DeleteFileButton), nameof(DeleteFileButton.DeleteFile))]
    internal static class DeleteSavePatch
    {
        static void Postfix() => Store.CleanUpOrphans();
    }

    [HarmonyPatch(typeof(GameNetworkManager), nameof(GameNetworkManager.SaveGame))]
    internal static class SavePatch
    {
        static void Postfix() { if (Net.IsHost) { Delivery.OnGameSaved(); Store.Save(); } }
    }

    [HarmonyPatch(typeof(StartOfRound), nameof(StartOfRound.ShipHasLeft))]
    internal static class ShipLeftPatch
    {
        static void Postfix() { Research.OnShipLeft(Research.AtCompany); Research.CountPlayers(); }
    }

    [HarmonyPatch(typeof(StartOfRound), "OnShipLandedMiscEvents")]
    internal static class ShipLandedPatch
    {
        static void Postfix() => Research.CountPlayers();
    }

    [HarmonyPatch(typeof(StartOfRound), "playersFiredGameOver")]
    internal static class FiredPatch
    {
        static void Prefix() => Research.OnFired();
    }
}
