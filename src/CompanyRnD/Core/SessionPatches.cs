using System.Linq;
using GameNetcodeStuff;
using HarmonyLib;

namespace CompanyRnD
{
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
