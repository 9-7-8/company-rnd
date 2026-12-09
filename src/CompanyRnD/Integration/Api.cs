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

        /// <summary>For another mod: adds a research project that unlocks something of that mod for the whole crew, once
        /// (her ask, 2026-12-08: "a control in our mod of whether you want to be able to buy it through the terminal or if it
        /// should be upgraded / researched through company R&amp;D"). Call it from your plugin's Awake, with Company R&amp;D as a
        /// soft dependency so it has loaded first. Scrap with any of the tags (or one of the items, by exact name) feeds it.
        /// False if the id is already taken. Check it with <see cref="IsResearched"/>.</summary>
        public static bool AddUnlock(string id, string name, string effect, string[] tags, string[] items = null)
        {
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(name) || Catalog.Get(id) != null) return false;
            Catalog.Gear.Add(new GearDef { Id = id, Name = name, Effect = effect ?? "", Tags = tags ?? new string[0], Items = items ?? new string[0], MaxEffect = 1 });
            ScrapMatch.Reset();
            Plugin.Log.LogInfo($"Another mod added a research project: {name} ({id})");
            return true;
        }

        /// <summary>For another mod: adds a research project that unlocks one of that mod's items for CRD STORE, where each
        /// player then buys their own (5hd, the armor mod: her Q44 pick, 2026-12-08). "spawnItem" is the item's name as the
        /// game knows it (register it before the save loads). "requires" is another project's id that must be researched
        /// first, or null. "basePrice" is what CRD STORE charges before any discount. Call it from your plugin's Awake, with
        /// Company R&amp;D as a dependency. False if the id is taken or something needed is missing.</summary>
        public static bool AddItemGear(string id, string name, string effect, string[] tags, string[] items, string spawnItem, int basePrice, string requires)
        {
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(spawnItem) || basePrice < 0 || Catalog.Get(id) != null) return false;
            if (requires != null && Catalog.Get(requires) == null) return false;
            Catalog.Gear.Add(new GearDef { Id = id, Name = name, Effect = effect ?? "", Tags = tags ?? new string[0], Items = items ?? new string[0],
                MaxEffect = 1, SpawnItem = spawnItem, BasePrice = basePrice, Requires = requires });
            ScrapMatch.Reset();
            Plugin.Log.LogInfo($"Another mod added an item project: {name} ({id}), sold as {spawnItem}");
            return true;
        }

        /// <summary>Has the crew researched this project? On a client this is the host's research, as last sent.</summary>
        public static bool IsResearched(string id) => id != null && Store.S.Gear.TryGetValue(id, out var p) && p != null && p.Unlocked;

        static IEnumerable<GearDef> Carried() =>
            Catalog.Active.Where(g => g.Id != "robot" && g.Vanilla == null && ItemName(g) != null);

        // not Store.S.Progress: that adds an entry to the save if there isn't one
        static GearProgress Progress(GearDef g) => Store.S.Gear.TryGetValue(g.Id, out var p) && p != null ? p : new GearProgress();

        static string ItemName(GearDef g) => g.SpawnItem ?? (UsableItems.IsItemGear(g.Id) ? g.Name : null);
    }
}
