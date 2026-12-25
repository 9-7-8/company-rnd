using System.Linq;
using HarmonyLib;

namespace CompanyRnD
{
    /// <summary>The one StartOfRound.Start postfix at normal priority. Each part runs on its own, so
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
                CompanyShelves.StartSession();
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
                // what's in force once the save is loaded (a client logs it when the host's research arrives)
                if (Net.IsHost) Plugin.Log.LogInfo($"Research in force after loading this save: {Effects.InForce()}");
                // that line lists passive upgrades only; the gear the store sells is its own line (pack D35's freeze ray)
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

    /// <summary>A game save was deleted in the menu: delete the research file that went with it.</summary>
    [HarmonyPatch(typeof(DeleteFileButton), nameof(DeleteFileButton.DeleteFile))]
    internal static class DeleteSavePatch
    {
        static void Postfix() => Store.CleanUpOrphans();
    }

    /// <summary>Research and orders are saved when the game saves, never at another time, so they can't get ahead of the game's save.</summary>
    [HarmonyPatch(typeof(GameNetworkManager), nameof(GameNetworkManager.SaveGame))]
    internal static class SavePatch
    {
        static void Postfix() { if (Net.IsHost) { Delivery.OnGameSaved(); Store.Save(); } }
    }

    /// <summary>The ship left a moon: cancel rights end and one-moon effects count down.</summary>
    [HarmonyPatch(typeof(StartOfRound), nameof(StartOfRound.ShipHasLeft))]
    internal static class ShipLeftPatch
    {
        static void Postfix() => Research.OnShipLeft(Research.AtCompany);
    }

    /// <summary>The crew was fired: research resets with the rest of the run, before the game wipes the ship.</summary>
    [HarmonyPatch(typeof(StartOfRound), "playersFiredGameOver")]
    internal static class FiredPatch
    {
        static void Prefix() => Research.OnFired();
    }
}
