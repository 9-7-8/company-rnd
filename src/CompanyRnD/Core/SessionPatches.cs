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
        static void Postfix() => Research.OnShipLeft(Research.AtCompany);
    }

    [HarmonyPatch(typeof(StartOfRound), "playersFiredGameOver")]
    internal static class FiredPatch
    {
        static void Prefix() => Research.OnFired();
    }
}
