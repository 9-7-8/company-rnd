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
            OtherMods.Foreign.Add(id);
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
            OtherMods.Foreign.Add(id);
            Catalog.Gear.Add(new GearDef { Id = id, Name = name, Effect = effect ?? "", Tags = tags ?? new string[0], Items = items ?? new string[0],
                MaxEffect = 1, SpawnItem = spawnItem, BasePrice = basePrice, Requires = requires });
            ScrapMatch.Reset();
            Plugin.Log.LogInfo($"Another mod added an item project: {name} ({id}), sold as {spawnItem}");
            return true;
        }

        /// <summary>The same as the other AddItemGear, but the project keeps being researched after the unlock, up to
        /// maxLevel (5hd: Company Armor's Weighted boots get stronger). Read the level with <see cref="GetLevel"/>.</summary>
        public static bool AddItemGear(string id, string name, string effect, string[] tags, string[] items, string spawnItem, int basePrice, string requires, int maxLevel)
        {
            if (!AddItemGear(id, name, effect, tags, items, spawnItem, basePrice, requires)) return false;
            Catalog.Get(id).MaxEffect = UnityEngine.Mathf.Max(1, maxLevel);
            return true;
        }

        /// <summary>For another mod: adds a research project for the whole crew that, once unlocked, can be researched
        /// further up to maxLevel (5hd: Company Armor's wards against one-shot kills, her Q58 answer). "requires" is
        /// another project's id that must be researched first, or null. Read the level with <see cref="GetLevel"/>.
        /// maxLevel 0 (or less) means no cap: it can be researched forever, like Company R&amp;D's own passive gear (0.14.0).
        /// Call it from your plugin's Awake. False if the id is taken or something needed is missing.</summary>
        public static bool AddLevels(string id, string name, string effect, string[] tags, string[] items, int maxLevel, string requires)
        {
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(name) || Catalog.Get(id) != null) return false;
            if (requires != null && Catalog.Get(requires) == null) return false;
            OtherMods.Foreign.Add(id);
            Catalog.Gear.Add(new GearDef { Id = id, Name = name, Effect = effect ?? "", Tags = tags ?? new string[0], Items = items ?? new string[0],
                MaxEffect = UnityEngine.Mathf.Max(0, maxLevel), Requires = requires });
            ScrapMatch.Reset();
            levelsByMods.Add(id);
            Plugin.Log.LogInfo($"Another mod added a project with levels: {name} ({id}), " + (maxLevel > 0 ? $"up to {maxLevel}" : "no cap"));
            return true;
        }

        /// <summary>The level the crew has researched a project to: 0 if it isn't researched (or is turned off in the
        /// settings), else 1 and up, never above its cap. On a client this is the host's research, as last sent.</summary>
        public static int GetLevel(string id)
        {
            var g = id != null ? Catalog.Get(id) : null;
            if (g == null || !Rules.On(id) || !Store.S.Gear.TryGetValue(id, out var p) || p == null || !p.Unlocked) return 0;
            return UnityEngine.Mathf.Max(1, Rules.Whole(Rules.Effect(id, p.EffectLevel)));
        }

        /// <summary>For another mod: turns a project off (or back on) as if its setting were off, for example when that mod's
        /// own project does the same thing better (5hj). A project that's off can't be found, researched, bought or used, and
        /// its progress comes back when it's on again. The host's call counts; it's sent to the clients. False if there's no
        /// such project.</summary>
        public static bool TurnOff(string id, bool off)
        {
            if (id == null || Catalog.Get(id) == null) return false;
            Rules.SetOffByMod(id, off);
            return true;
        }

        /// <summary>For another mod: changes how far a project added with <see cref="AddLevels"/> can be researched, once that
        /// mod knows (5hj: Lategame Upgrades builds its upgrade list after the plugins load). 0 = no cap. Levels already
        /// researched stay in the save; a lower cap only stops further research and caps what <see cref="GetLevel"/> says.
        /// False if there's no such project or it isn't another mod's levels project.</summary>
        public static bool SetMaxLevel(string id, int maxLevel)
        {
            var g = id != null ? Catalog.Get(id) : null;
            if (g == null || !levelsByMods.Contains(g.Id)) return false;
            int max = UnityEngine.Mathf.Max(0, maxLevel);
            if (g.MaxEffect == max) return true;
            g.MaxEffect = max;
            ScrapMatch.Reset(); // whether it's open-ended can change
            return true;
        }

        /// <summary>Is this project on (its setting, and no mod turned it off)? On a client these are the host's rules.</summary>
        public static bool IsOn(string id) => id != null && Catalog.Get(id) != null && Rules.On(id);

        /// <summary>Has the crew researched this project? On a client this is the host's research, as last sent.</summary>
        public static bool IsResearched(string id) => id != null && Store.S.Gear.TryGetValue(id, out var p) && p != null && p.Unlocked;

        static readonly HashSet<string> levelsByMods = new HashSet<string>();

        static IEnumerable<GearDef> Carried() =>
            Catalog.Active.Where(g => g.Id != "robot" && g.Vanilla == null && ItemName(g) != null);

        // not Store.S.Progress: that adds an entry to the save if there isn't one
        static GearProgress Progress(GearDef g) => Store.S.Gear.TryGetValue(g.Id, out var p) && p != null ? p : new GearProgress();

        static string ItemName(GearDef g) => g.SpawnItem ?? (UsableItems.IsItemGear(g.Id) ? g.Name : null);
    }
}
