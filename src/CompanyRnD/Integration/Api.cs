using System.Collections.Generic;
using System.Linq;

namespace CompanyRnD
{
    /// <summary>For other mods: what gear there is to carry and what it costs, research projects to add, and the Company
    /// storage. Call it on the host, whose research and settings count, once a save is loaded. Names and parameters here won't
    /// change, so it's safe to find them by reflection ("CompanyRnD.Api").</summary>
    public static class Api
    {
        /// <summary>The item names of gear you carry and use, as CRD STORE sells it: turned on, and unlocked (or not yet
        /// unlocked too, if includeLocked is true). Some, such as the shotgun, are the game's own items. Not robots, passive
        /// gear (or its kits), upgrades for vanilla items or (stock) copies.</summary>
        public static string[] GetCarriedGear(bool includeLocked) =>
            Carried().Where(g => includeLocked || Progress(g).Unlocked).Select(ItemName).Distinct().ToArray();

        /// <summary>The normal price of one of this gear (or what it would be, if it isn't unlocked yet), by item name: before
        /// the crew's price research makes it cheaper, like a store item's price before a sale (Crew Expendable's draw
        /// uses it). 0 if it isn't carried gear. What CRD STORE charges now is <see cref="GetStorePrice"/>.</summary>
        public static int GetPrice(string itemName)
        {
            var g = Carried().FirstOrDefault(x => ItemName(x) == itemName);
            return g == null ? 0 : UnityEngine.Mathf.RoundToInt(Research.ListPrice(g, Progress(g)));
        }

        /// <summary>What CRD STORE charges now for one of this gear, after the price research, by item name. 0 if it
        /// isn't carried gear. One purchase is always one item.</summary>
        public static int GetStorePrice(string itemName)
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
        /// (her ask: "a control in our mod of whether you want to be able to buy it through the terminal or if it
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
        /// player then buys their own (the armor mod: her pick). "spawnItem" is the item's name as the
        /// game knows it (register it before the save loads). "requires" is another project's id that must be researched
        /// first, or null. "basePrice" is what CRD STORE charges before any discount. Call it from your plugin's Awake, with
        /// Company R&amp;D as a dependency. False if the id is taken or something needed is missing.</summary>
        public static bool AddItemGear(string id, string name, string effect, string[] tags, string[] items, string spawnItem, int basePrice, string requires)
        {
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(spawnItem) || basePrice < 0 || Catalog.Get(id) != null) return false;
            if (requires != null && Catalog.Get(requires) == null) return false;
            OtherMods.Foreign.Add(id);
            Catalog.Gear.Add(new GearDef
            {
                Id = id,
                Name = name,
                Effect = effect ?? "",
                Tags = tags ?? new string[0],
                Items = items ?? new string[0],
                MaxEffect = 1,
                SpawnItem = spawnItem,
                BasePrice = basePrice,
                Requires = requires
            });
            ScrapMatch.Reset();
            Plugin.Log.LogInfo($"Another mod added an item project: {name} ({id}), sold as {spawnItem}");
            return true;
        }

        /// <summary>The same as the other AddItemGear, but the project keeps being researched after the unlock, up to
        /// maxLevel (Company Armor's Weighted boots get stronger). Read the level with <see cref="GetLevel"/>.</summary>
        public static bool AddItemGear(string id, string name, string effect, string[] tags, string[] items, string spawnItem, int basePrice, string requires, int maxLevel)
        {
            if (!AddItemGear(id, name, effect, tags, items, spawnItem, basePrice, requires)) return false;
            Catalog.Get(id).MaxEffect = UnityEngine.Mathf.Max(1, maxLevel);
            return true;
        }

        /// <summary>For another mod: adds a research project for the whole crew that, once unlocked, can be researched
        /// further up to maxLevel (Company Armor's wards against one-shot kills, her answer). "requires" is
        /// another project's id that must be researched first, or null. Read the level with <see cref="GetLevel"/>.
        /// maxLevel 0 (or less) means no cap: it can be researched forever, like Company R&amp;D's own passive gear.
        /// Call it from your plugin's Awake. False if the id is taken or something needed is missing.</summary>
        public static bool AddLevels(string id, string name, string effect, string[] tags, string[] items, int maxLevel, string requires)
        {
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(name) || Catalog.Get(id) != null) return false;
            if (requires != null && Catalog.Get(requires) == null) return false;
            OtherMods.Foreign.Add(id);
            Catalog.Gear.Add(new GearDef
            {
                Id = id,
                Name = name,
                Effect = effect ?? "",
                Tags = tags ?? new string[0],
                Items = items ?? new string[0],
                MaxEffect = UnityEngine.Mathf.Max(0, maxLevel),
                Requires = requires
            });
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
        /// own project does the same thing better. A project that's off can't be found, researched, bought or used, and
        /// its progress comes back when it's on again. The host's call counts; it's sent to the clients. False if there's no
        /// such project.</summary>
        public static bool TurnOff(string id, bool off)
        {
            if (id == null || Catalog.Get(id) == null) return false;
            Rules.SetOffByMod(id, off);
            return true;
        }

        /// <summary>For another mod: hides a project, giving the reason (your mod's name and why, e.g. "No Locked Doors:
        /// no locked doors to pick"). Hidden works like <see cref="TurnOff"/>: the project isn't in CRD PROJECTS and can't be
        /// researched, bought or used, and its progress comes back when it's shown again. The difference: each mod's reason is
        /// kept on its own, and the project stays hidden while any mod still has one, so a mod that turns the same project
        /// back on (TurnOff with false, or <see cref="ShowProject"/> with its own reason) doesn't undo another mod's hiding.
        /// The id may be a project another mod adds later; it's hidden from the moment it's added. The host's call counts,
        /// and it's sent to the clients. True if the project exists now.</summary>
        public static bool HideProject(string id, string reason)
        {
            if (string.IsNullOrEmpty(id)) return false;
            reason = string.IsNullOrEmpty(reason) ? "another mod" : reason;
            Rules.SetHiddenByMod(id, reason, true);
            Plugin.Log.LogInfo($"Project {id} hidden: {reason}");
            return Catalog.Get(id) != null;
        }

        /// <summary>Takes back one reason given to <see cref="HideProject"/> (the same text). The project shows again once no
        /// mod has a reason left (and its setting and <see cref="TurnOff"/> allow it). True if the project exists now.</summary>
        public static bool ShowProject(string id, string reason)
        {
            if (string.IsNullOrEmpty(id)) return false;
            Rules.SetHiddenByMod(id, string.IsNullOrEmpty(reason) ? "another mod" : reason, false);
            return Catalog.Get(id) != null;
        }

        /// <summary>The reasons other mods gave for hiding this project (<see cref="HideProject"/>); empty if none.</summary>
        public static string[] HiddenBecause(string id) => Rules.HiddenReasons(id);

        /// <summary>For another mod: changes how far a project added with <see cref="AddLevels"/> can be researched, once that
        /// mod knows (Lategame Upgrades builds its upgrade list after the plugins load). 0 = no cap. Levels already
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

        // ---------------- bought items and money scrap (money buys gear, scrap buys progression) ----------------

        /// <summary>Is this item marked as bought from a store (so a research bench refuses it)? Every game: on a client this
        /// is the host's list, as last sent.</summary>
        public static bool IsBought(UnityEngine.Object item) => Bought.Is(AsItem(item));

        /// <summary>Host only: marks an item your mod sold for credits and spawned itself (not through the dropship, which is
        /// marked already), so it can't be researched. The mark is saved with the ship and sent to everyone. False on a client
        /// or for something that isn't a spawned item.</summary>
        public static bool MarkBought(UnityEngine.Object item)
        {
            var g = AsItem(item);
            if (!Net.IsHost || g == null || g.NetworkObject == null || !g.NetworkObject.IsSpawned) return false;
            Bought.Mark(g, "another mod"); Bought.HostTick();
            return true;
        }

        /// <summary>Every game, from your plugin's Awake: an item name that is money, not scrap (Silver Bars' bars, a currency
        /// item), so it can never be researched, found or bought. Adds to the MoneyScrap setting; case doesn't matter.</summary>
        public static void AddMoneyScrap(string itemName) { if (!string.IsNullOrEmpty(itemName)) Bought.FromMods.Add(itemName.Trim()); }

        /// <summary>Is this item name money scrap (the MoneyScrap setting, or <see cref="AddMoneyScrap"/>)?</summary>
        public static bool IsMoneyScrap(string itemName) => Bought.IsMoneyName(itemName);

        static GrabbableObject AsItem(UnityEngine.Object o) =>
            o is GrabbableObject g ? g : o is UnityEngine.GameObject go ? go.GetComponent<GrabbableObject>() : o is UnityEngine.Component c ? c.GetComponent<GrabbableObject>() : null;

        // ---------------- the Company storage ----------------

        /// <summary>Is the ship at the Company now (the Company moon is loaded)? Items left outside the ship here are kept
        /// while <see cref="KeepsItemsAtCompany"/> is true. The same answer on every player's game.</summary>
        public static bool AtCompany => Research.AtCompany;

        /// <summary>Does Company R&amp;D keep what's left outside the ship at the Company, and put it back on the next visit?
        /// Always true in this version; read it rather than assume it, in case a later version adds a switch.</summary>
        public static bool KeepsItemsAtCompany => true;

        /// <summary>Is what's stored at the Company kept when the crew is fired? Company R&amp;D's "Getting fired" / KeepScrap
        /// setting; the host's is the one that counts.</summary>
        public static bool KeepsStorageWhenFired => Plugin.Config2 == null || Plugin.Config2.KeepScrap.Value;

        /// <summary>Host only: raised once a visit, when Company R&amp;D has put back the items left at the Company (about 1.5 s
        /// after the Company has loaded, before the ship lands), also when there was nothing to put back. Put back your own
        /// things here instead of waiting a guessed time. Never raised on clients.</summary>
        public static event System.Action StorageRestored;

        /// <summary>Host only: raised when the crew is fired, after Company R&amp;D has dealt with its storage. The argument says
        /// whether what's stored at the Company is kept (<see cref="KeepsStorageWhenFired"/>). Never raised on clients.</summary>
        public static event System.Action<bool> StorageFired;

        internal static void RaiseStorageRestored() => Raise(StorageRestored, "StorageRestored", h => h());
        internal static void RaiseStorageFired(bool kept) => Raise(StorageFired, "StorageFired", h => h(kept));

        /// <summary>Calls each handler on its own, so one mod's error doesn't stop the others.</summary>
        static void Raise<T>(T handlers, string name, System.Action<T> call) where T : System.Delegate
        {
            if (handlers == null) return;
            foreach (var d in handlers.GetInvocationList())
            {
                try { call((T)d); }
                catch (System.Exception e) { Plugin.Log.LogWarning($"Another mod's {name} handler failed: {e.GetBaseException().Message}"); }
            }
        }

        // ---------------- things moved with B at the Company ----------------

        /// <summary>Every game (not only the host), each time your object is made at the Company: players can move it with B
        /// like Company R&amp;D's benches (look at it empty-handed, B; then it follows where you look, R rotates, B or a click
        /// places, Tab cancels; the same "AnyoneCanUse" rule). Where it was moved to is kept in the R&amp;D save by the host and
        /// sent to everyone, and Company R&amp;D puts every game's copy there, now and on later visits, for that save. Until
        /// it's moved, it stays where your mod put it. "id" is yours to choose and must stay the same between visits and
        /// versions; "name" is shown in the control tips. The object needs a collider to be looked at. Registering the same id
        /// again replaces the old object. False for an empty id or no object.</summary>
        public static bool AddMovable(string id, UnityEngine.GameObject obj, string name) => Movables.Add(id, obj, name);

        /// <summary>Every game: adds a line to the effects list on the left of the screen, for the local player. "line" is asked
        /// for each time the list is drawn (a few times a second) and returns what to show, such as "Leather armor: 80/100",
        /// or null or "" to show nothing now; "detail" (optional) is the smaller line under it. Registering the same id again
        /// replaces it. A line that throws is taken off the list with a warning. False for an empty id or no line.</summary>
        public static bool AddEffectLine(string id, System.Func<string> line, System.Func<string> detail = null)
        {
            if (string.IsNullOrEmpty(id) || line == null) return false;
            EffectsHud.Extra[id] = (line, detail); EffectsHud.Refresh(); return true;
        }

        /// <summary>Takes a line added with AddEffectLine off the effects list.</summary>
        public static void RemoveEffectLine(string id) { if (id != null && EffectsHud.Extra.Remove(id)) EffectsHud.Refresh(); }

        /// <summary>Stops Company R&amp;D moving this object (it forgets it by itself once the object is destroyed). The saved
        /// spot stays.</summary>
        public static void RemoveMovable(string id) => Movables.Remove(id);

        /// <summary>Where players moved this object to, if they have (in this save; on a client, as last sent by the host).</summary>
        public static bool GetMovedSpot(string id, out UnityEngine.Vector3 position, out float yaw) => Movables.Saved(id, out position, out yaw);

        // ---------------- projects ----------------

        /// <summary>Is there a research project with this id, or with this name (letters and digits only, case ignored, so
        /// "Swimming Lessons" and "swimming-lessons" are the same)? Unlike <see cref="IsOn"/> it doesn't care whether the
        /// project is turned off: "missing" and "off" are different answers here.</summary>
        public static bool HasProject(string idOrName)
        {
            if (string.IsNullOrEmpty(idOrName)) return false;
            if (Catalog.Get(idOrName) != null) return true;
            var n = Catalog.Norm(idOrName);
            return n.Length > 0 && Catalog.Gear.Any(g => Catalog.Norm(g.Name) == n || (g.Vanilla != null && Catalog.Norm(g.Vanilla) == n));
        }

        /// <summary>The ids of the projects (turned on) that this item can research at a bench: by name, by tag, by its closest
        /// vanilla scrap, after the even spread. The same list the bench offers. Empty if none.</summary>
        public static string[] ProjectsFedBy(string itemName) =>
            string.IsNullOrEmpty(itemName) ? new string[0] : Catalog.GearFedBy(itemName).Select(g => g.Id).ToArray();

        /// <summary>Host only: sets how far a project is researched, for admin or debug commands and tests. 0 = not
        /// researched (locked again); 1 = unlocked; higher numbers are effect levels (the same numbers <see cref="GetLevel"/>
        /// gives with the default settings), never past the project's cap. Saved and sent to every player. False on a
        /// client, for an unknown id, for robot repair, and for upgrades of the game's own items (they have no unlock).</summary>
        public static bool SetLevel(string id, int level)
        {
            var g = id != null ? Catalog.Get(id) : null;
            if (!Net.IsHost || g == null || g.Id == "robot" || g.Vanilla != null) return false;
            var p = Store.S.Progress(id);
            level = UnityEngine.Mathf.Max(0, level);
            if (g.MaxEffect > 0) level = UnityEngine.Mathf.Min(level, g.MaxEffect);
            p.Unlocked = level > 0;
            p.EffectLevel = UnityEngine.Mathf.Max(1, level);
            p.EffectCopies = 0;
            Store.Save(); Net.BroadcastState();
            return true;
        }

        /// <summary>Which section CRD PROJECTS lists another mod's project in: "offense" (hurts or kills monsters), "defense"
        /// (keeps the crew alive, or holds monsters off without hurting them) or "gear" (neither). Without it, the section is
        /// guessed from the project's name and effect. False for an unknown id or section.</summary>
        public static bool SetSection(string id, string section)
        {
            section = (section ?? "").Trim().ToLowerInvariant();
            if (section == "offence") section = ProjectsPage.Offense;
            if (id == null || Catalog.Get(id) == null || (section != ProjectsPage.Offense && section != ProjectsPage.Defense && section != ProjectsPage.Gear)) return false;
            ProjectsPage.Chosen[id] = section;
            return true;
        }

        /// <summary>Every game, optional: the Store Sections section for the STORE page line of a project added with
        /// <see cref="AddItemGear(string, string, string, string[], string[], string, int, string)"/>, such as "TOOLS", "ARMOR" or
        /// "WEAPONS" (Store Sections sorts WEAPONS into MELEE, GUNS or EXPLOSIVES by the name), or one your mod added with
        /// Store Sections' own AddSection. Without it, the line goes where Store Sections sorts its item. Researched item gear
        /// is listed on the game's STORE page either way, and BUY works on it. Does nothing without Store Sections. Call it
        /// any time; null or "" takes the choice back. False for an unknown id.</summary>
        public static bool SetStoreSection(string id, string section)
        {
            if (id == null || Catalog.Get(id) == null) return false;
            var s = (section ?? "").Trim().ToUpperInvariant();
            if (s.Length == 0) StoreSectionsLink.Asked.Remove(id); else StoreSectionsLink.Asked[id] = s;
            return true;
        }

        static readonly HashSet<string> levelsByMods = new HashSet<string>();

        static IEnumerable<GearDef> Carried() =>
            Catalog.Active.Where(g => g.Id != "robot" && g.Vanilla == null && ItemName(g) != null);

        // not Store.S.Progress: that adds an entry to the save if there isn't one
        static GearProgress Progress(GearDef g) => Store.S.Gear.TryGetValue(g.Id, out var p) && p != null ? p : new GearProgress();

        static string ItemName(GearDef g) => g.SpawnItem ?? (UsableItems.IsItemGear(g.Id) ? g.Name : null);
    }
}
