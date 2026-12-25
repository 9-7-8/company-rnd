using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx.Bootstrap;
using BepInEx.Configuration;

namespace CompanyRnD
{
    /// <summary>Reserved Item Slots (FlipMods' Core and its slot mods; setting [Other mods] ReservedItemSlots): each
    /// reserved slot (flashlight, walkie, weapon...) is a "Utility belt" research project for the whole crew. While it's on:
    /// - Reserved Item Slot Core runs in its "slots must be bought" mode (set in memory only; its own file isn't changed).
    /// - Its terminal page lists the slots as Company R&amp;D research, and RESERVED [slot] doesn't sell them.
    /// - Once a slot's project is researched, the host unlocks it through the mod's own unlock message (so every player
    ///   gets it, and the mod saves it); checked every 2 s, so it comes back after a firing that the mod reset.
    /// If off, Reserved Item Slot Core's own setting decides (free, or bought in the terminal). Everything is by reflection:
    /// nothing here runs without the mod.</summary>
    internal static class ReservedSlots
    {
        internal const string Guid = "FlipMods.ReservedItemSlotCore", Prefix = "ris_", Token = "[[[reservedItemSlotsSelectionList]]]";

        static Type slotType, syncType, sessionType;
        static bool looked;

        internal static bool Installed => Chainloader.PluginInfos.ContainsKey(Guid);

        /// <summary>Installed and found: the projects exist (turned off through the rule set when the setting is off).</summary>
        internal static bool Usable => Installed && Find();

        /// <summary>In force in this game: the host's setting (it rides in the rule set as turned-off gear).</summary>
        internal static bool Active => Usable && Catalog.Gear.Any(g => g.Id.StartsWith(Prefix) && Rules.On(g.Id));

        /// <summary>The project ids, for the rule set when the setting is off.</summary>
        internal static IEnumerable<string> Ids => Catalog.Gear.Where(g => g.Id.StartsWith(Prefix)).Select(g => g.Id);

        internal static OtherMods.Link Link => OtherMods.Links.FirstOrDefault(l => l.Key == "ReservedItemSlots");

        static bool Find()
        {
            if (looked) return slotType != null && syncType != null && sessionType != null;
            looked = true;
            try
            {
                var asm = Chainloader.PluginInfos[Guid].Instance.GetType().Assembly;
                slotType = asm.GetType("ReservedItemSlotCore.Data.ReservedItemSlotData");
                syncType = asm.GetType("ReservedItemSlotCore.Networking.SyncManager");
                sessionType = asm.GetType("ReservedItemSlotCore.SessionManager");
                if (slotType == null || syncType == null || sessionType == null) Plugin.Log.LogWarning("Reserved Item Slots support is off: its classes weren't found (a newer version?)");
            }
            catch (Exception e) { Plugin.Log.LogWarning($"Reserved Item Slots support is off: {e.GetBaseException().Message}"); }
            return slotType != null && syncType != null && sessionType != null;
        }

        const BindingFlags Any = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;

        static object Get(Type t, object on, string name)
        {
            var f = t.GetField(name, Any);
            if (f != null) return f.GetValue(on);
            return t.GetProperty(name, Any)?.GetValue(on);
        }

        /// <summary>The slots the installed slot mods made, by name (registered in their Awake).</summary>
        static IEnumerable<object> AllSlots() => ((IDictionary)Get(slotType, null, "allReservedItemSlotData"))?.Values.Cast<object>() ?? Enumerable.Empty<object>();

        /// <summary>The host's synced copies (the ones the unlock message counts by index).</summary>
        static IList Unlockable() => Get(syncType, null, "unlockableReservedItemSlots") as IList;

        static string Name(object slot) => Get(slotType, slot, "slotName") as string;
        static string Display(object slot) { var d = Get(slotType, slot, "slotDisplayName") as string; return string.IsNullOrEmpty(d) ? Name(slot) : d; }
        internal static string IdFor(string slotName) => Prefix + slotName.ToLowerInvariant();

        /// <summary>Once the game's items exist: a project per slot, and the mod switched to its "must be bought" mode.</summary>
        internal static void AddModded()
        {
            if (!Usable) return;
            foreach (var s in AllSlots())
            {
                var id = IdFor(Name(s));
                if (Catalog.Get(id) != null) continue;
                OtherMods.Foreign.Add(id);
                Catalog.Gear.Add(new GearDef
                {
                    Id = id,
                    Name = "Utility belt: " + Display(s),
                    MaxEffect = 1,
                    Tags = new[] { "soft", "metal" },
                    Effect = $"A reserved {Display(s).ToLowerInvariant()} slot on everyone's belt (Reserved Item Slots).",
                });
                Plugin.Log.LogInfo($"Reserved Item Slots is installed: added Utility belt: {Display(s)} to the research");
            }
            if (Net.IsHost && Link.On.Value) MustBeBought();
        }

        /// <summary>Reserved Item Slot Core reads EnablePurchasingItemSlots when a lobby starts (host only): true here, in
        /// memory, so its slots start locked. Its config file isn't written.</summary>
        static void MustBeBought()
        {
            try
            {
                var cfg = Chainloader.PluginInfos[Guid].Instance.Config;
                if (!cfg.TryGetEntry<bool>(new ConfigDefinition("Server", "EnablePurchasingItemSlots"), out var entry) || entry.Value) return;
                bool save = cfg.SaveOnConfigSet;
                cfg.SaveOnConfigSet = false;
                entry.Value = true;
                cfg.SaveOnConfigSet = save;
                Plugin.Log.LogInfo("Reserved Item Slots: slots are researched with Company R&D now (its EnablePurchasingItemSlots is on for this game; its file is unchanged)");
            }
            catch (Exception e) { Plugin.Log.LogWarning($"Couldn't switch Reserved Item Slots to research: {e.GetBaseException().Message}"); }
        }

        /// <summary>Host, every 2 s: each researched slot that isn't unlocked yet is unlocked through the mod's own message.</summary>
        internal static void Tick()
        {
            if (!Net.IsHost || !Active || !(bool)(Get(syncType, null, "isSynced") ?? false)) return;
            var list = Unlockable();
            if (list == null) return;
            for (int i = 0; i < list.Count; i++)
            {
                var s = list[i];
                var id = IdFor(Name(s));
                if (!Rules.On(id) || !Store.S.Progress(id).Unlocked || (bool)(Get(slotType, s, "isUnlocked") ?? true)) continue;
                try
                {
                    syncType.GetMethod("SendUnlockItemSlotUpdateToServer", Any).Invoke(null, new object[] { i });
                    Plugin.Log.LogInfo($"Utility belt: {Display(s)} is researched: slot unlocked for everyone");
                }
                catch (Exception e) { Plugin.Log.LogWarning($"Couldn't unlock the {Display(s)} slot: {e.GetBaseException().Message}"); }
            }
        }

        /// <summary>The slots unlocked in this game, by name (for the self-test).</summary>
        internal static List<string> UnlockedNames()
        {
            var list = Unlockable();
            if (!Usable || list == null) return new List<string>();
            return list.Cast<object>().Where(x => (bool)(Get(slotType, x, "isUnlocked") ?? false)).Select(Name).ToList();
        }

        /// <summary>The terminal's RESERVED page: the slots as research instead of a price.</summary>
        internal static string Page(string text)
        {
            if (text == null || !text.Contains(Token) || !Active) return text;
            var list = Unlockable();
            if (list == null) return text;
            var sb = new System.Text.StringBuilder("Reserved Item Slots\n------------------------------\n\nResearch them with Company R&D: put scrap on a bench at the Company (CRD on the terminal shows the projects).\n\n");
            foreach (var s in list.Cast<object>())
                sb.Append($"* {Display(s)}   //   {((bool)(Get(slotType, s, "isUnlocked") ?? false) ? "[Researched]" : "Utility belt research")}\n");
            return text.Replace(Token, sb.ToString());
        }

        /// <summary>RESERVED [slot] would sell it: say where it comes from instead. Null for anything else.</summary>
        internal static string Refuse(string typed)
        {
            if (!Active || !typed.StartsWith("reserved ")) return null;
            return "Reserved item slots are researched with Company R&D here, not bought. Type RESERVED to see them.";
        }
    }
}
