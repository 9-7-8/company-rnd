using System.Collections.Generic;
using System.Linq;

namespace CompanyRnD
{
    /// <summary>For other mods: what gear there is to carry, and what it costs. It only reads; nothing here changes the
    /// game. Call it on the host, whose research and settings count, once a save is loaded. Names and parameters here won't
    /// change, so it's safe to find them by reflection ("CompanyRnD.Api").</summary>
    public static class Api
    {
        /// <summary>The item names of gear you carry and use, as CRD STORE sells it: turned on, and unlocked (or not yet
        /// unlocked too, if includeLocked is true). Some, such as the shotgun, are the game's own items. Not robots, passive
        /// gear (or its kits), upgrades for vanilla items or (stock) copies.</summary>
        public static string[] GetCarriedGear(bool includeLocked) =>
            Carried().Where(g => includeLocked || Progress(g).Unlocked).Select(ItemName).Distinct().ToArray();

        /// <summary>What CRD STORE charges now for this gear (or would, if it isn't unlocked yet), by item name. 0 if it
        /// isn't carried gear.</summary>
        public static int GetPrice(string itemName)
        {
            var g = Carried().FirstOrDefault(x => ItemName(x) == itemName);
            return g == null ? 0 : Research.Price(g, Progress(g));
        }

        /// <summary>False for our gear whose battery bar shows its cooldown, so changing its charge does nothing. True for
        /// battery guns, and for anything that isn't ours.</summary>
        public static bool HasCharge(string itemName)
        {
            var g = Catalog.Gear.FirstOrDefault(x => UsableItems.IsItemGear(x.Id) && x.Name == itemName);
            return g == null || g.Battery > 0f;
        }

        static IEnumerable<GearDef> Carried() =>
            Catalog.Active.Where(g => g.Id != "robot" && g.Vanilla == null && ItemName(g) != null);

        // not Store.S.Progress: that adds an entry to the save if there isn't one
        static GearProgress Progress(GearDef g) => Store.S.Gear.TryGetValue(g.Id, out var p) && p != null ? p : new GearProgress();

        static string ItemName(GearDef g) => g.SpawnItem ?? (UsableItems.IsItemGear(g.Id) ? g.Name : null);
    }
}
