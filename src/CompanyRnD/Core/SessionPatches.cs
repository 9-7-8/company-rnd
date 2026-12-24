using System.Linq;
using GameNetcodeStuff;
using HarmonyLib;

namespace CompanyRnD
{
    /// <summary>The one StartOfRound.Start postfix at normal priority (0.14.1: it was three). Each part runs on its own, so
    /// one failing can't stop the others. The modded-weapon list is added later on purpose (WeaponResearch.AddPatch, low
    /// priority, after other mods' Start postfixes).</summary>
    [HarmonyPatch(typeof(StartOfRound), "Start")]
    internal static class StartPatch
    {
        static void Postfix()
        {
            Step("the session", () =>
            {
                if (Net.IsHost) Store.Load(); else Store.S = Store.NewState();
                CompanyStorage.StartSession();
                CompanyShelves.StartSession(); // 0.20.8
                Bought.Chute.StartSession();
                Bought.Chute.TryPatch(new Harmony(Plugin.Guid));
                Rules.StartSession();
                Delivery.StartSession();
                Net.Init();
                Runner.LogItemNamesOnce();
            });
            Step("the effects list", () =>
            {
                EffectsHud.SessionStart();
                // 0.19.3: what's in force once the save is loaded (a client logs it when the host's research arrives)
                if (Net.IsHost) Plugin.Log.LogInfo($"Research in force after loading this save: {Effects.InForce()}");
                // 0.20.7: that line lists passive upgrades only; the gear the store sells is its own line (pack D35's freeze ray)
                if (Net.IsHost) Plugin.Log.LogInfo("Gear unlocked (for sale) after loading this save: " + (string.Join(", ", Shop.Entries().Where(e => !e.Id.StartsWith("stock:") && !e.Id.StartsWith("ammo:")).Select(e => e.Id)) is var ids && ids != "" ? ids : "none"));
            });
            Step("the stations' and broken robot's looks", () => { Stations.FixShaders(); BrokenRobotItem.BorrowFromVanilla(); });
            Step("the usable items' looks", UsableItems.BorrowLooks);
        }

        static void Step(string what, System.Action a)
        {
            try { a(); }
            catch (System.Exception e) { Plugin.Log.LogError($"Couldn't set up {what} at the start of the lobby: {e}"); }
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
