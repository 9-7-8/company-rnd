using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx.Bootstrap;
using HarmonyLib;

namespace CompanyRnD
{
    /// <summary>Store Sections (soft dependency, 0.2.0 or later; the owner, 2026-12-13): the gear we list on the game's STORE page
    /// goes in the store's usual sections (an unlocked weapon under WEAPONS, a light under LIGHTS ...), not a section of ours.
    /// Only what fits none of them goes in COMPANY R&amp;D, and another mod's armor (Company Armor's, through our Api) in ARMOR.
    /// Our own gear is sorted by the map below; other mods' gear by Store Sections' own sorting of its item (which also
    /// follows that mod's own choice, such as Pegasus's PEGASUS), then armor words, then COMPANY R&amp;D.
    /// Without Store Sections, or with one older than 0.2.0, nothing changes.</summary>
    [HarmonyPatch]
    internal static class StoreSectionsLink
    {
        internal const string Guid = "nine78.storesections", Ours = "COMPANY R&D", Armor = "ARMOR";

        /// <summary>Our gear by id. Anything not here goes by Store Sections' sorting, then COMPANY R&amp;D.</summary>
        static readonly Dictionary<string, string> Map = new Dictionary<string, string>
        {
            // weapons (0.19.9: in Store Sections 0.3.0's three; with an older one, all WEAPONS), and what stuns or stops an enemy
            ["hammer"] = "MELEE",
            ["shotgun"] = "GUNS", ["smg"] = "GUNS", ["arc"] = "GUNS", ["shrink"] = "GUNS", ["freeze"] = "GUNS",
            ["mine"] = "EXPLOSIVES", ["frag"] = "EXPLOSIVES", ["stasis"] = "EXPLOSIVES", ["scare"] = "EXPLOSIVES",
            // lights
            ["flare"] = "LIGHTS", [OtherMods.EliteId] = "LIGHTS",
            // tools (the grapple next to the ladder and jetpack; the stim next to the TZP)
            ["hook"] = "TOOLS", ["jar"] = "TOOLS", ["jammer"] = "TOOLS", ["stim"] = "TOOLS",
            // utility (teleports and scans, next to the radar booster)
            ["recall"] = "UTILITY", ["relay"] = "UTILITY", ["lidar"] = "UTILITY",
            // sporebomb, slimetrap, cloak, decoy: fit none of the usual sections, so COMPANY R&D
            ["sporebomb"] = Ours, ["slimetrap"] = Ours, ["cloak"] = Ours, ["decoy"] = Ours,
        };

        static readonly HashSet<string> ArmorWords = new HashSet<string>(
            "armor armour armored armoured vest helmet helm plate plating shield boots boot greaves gauntlets kevlar carrier ward suit harness gorget bracer bracers pauldron cuirass".Split(' '));
        static readonly HashSet<string> ToolWords = new HashSet<string>("cutter cutters tool tools wrench pliers kit repair".Split(' '));

        /// <summary>0.19.8: gear from Company Armor: its item's parts come from an assembly named like "armor", or its id
        /// says armor.</summary>
        static bool FromArmorMod(GearDef g, string itemName)
        {
            if (g == null || !OtherMods.Foreign.Contains(g.Id)) return false;
            if ((g.Id ?? "").ToLowerInvariant().Contains("armor") || (g.Id ?? "").ToLowerInvariant().Contains("armour")) return true;
            try
            {
                var it = StartOfRound.Instance?.allItemsList?.itemsList?.FirstOrDefault(x => x != null && x.itemName == itemName);
                var parts = it?.spawnPrefab != null ? it.spawnPrefab.GetComponentsInChildren<UnityEngine.MonoBehaviour>(true) : new UnityEngine.MonoBehaviour[0];
                return parts.Any(c => c != null && c.GetType().Assembly.GetName().Name.ToLowerInvariant().Contains("armor"));
            }
            catch { return false; }
        }

        static readonly HashSet<string> WeaponKinds = new HashSet<string> { "MELEE", "GUNS", "EXPLOSIVES" };
        static bool split;   // Store Sections 0.3.0 or later: WEAPONS shown as MELEE, GUNS and EXPLOSIVES

        /// <summary>One of the three weapon sections, or WEAPONS with a Store Sections older than 0.3.0.</summary>
        static string Kind(string s) => !split && WeaponKinds.Contains(s) ? "WEAPONS" : s;

        static bool tried;
        static MethodInfo add, set, sectionOf;
        static readonly Dictionary<string, string> done = new Dictionary<string, string>();   // line name -> section given

        static bool Ready()
        {
            if (tried) return set != null;
            tried = true;
            if (!Chainloader.PluginInfos.ContainsKey(Guid)) return false;
            try
            {
                var api = AccessTools.TypeByName("StoreSectionsMod.Api");
                add = AccessTools.Method(api, "AddSection", new[] { typeof(string), typeof(string), typeof(int) });
                set = AccessTools.Method(api, "SetSection", new[] { typeof(string), typeof(string) });
                sectionOf = AccessTools.Method(api, "SectionOf", new[] { typeof(string) });
                split = AccessTools.Field(api, "Melee") != null;
                if (add == null || sectionOf == null) { set = null; Plugin.Log.LogInfo("Store Sections is older than 0.2.0: our gear stays in its OTHER section"); return false; }
                add.Invoke(null, new object[] { Armor, Armor, 150 });   // just after WEAPONS; hidden while empty
                add.Invoke(null, new object[] { Ours, Ours, 650 });     // after FUN, above OTHER; hidden while empty
                return true;
            }
            catch (Exception e) { set = null; Plugin.Log.LogWarning("Couldn't use Store Sections: " + e.Message); return false; }
        }

        /// <summary>The section for one of our STORE page lines.</summary>
        internal static string SectionFor(GearDef g, string lineName, string itemName)
        {
            if (g != null && Map.TryGetValue(g.Id, out var s)) return Kind(s);
            if (g != null && WeaponResearch.All.Any(w => w.Id == g.Id)) return "WEAPONS";   // Store Sections 0.3.0 sorts it into its three by name
            var words = (lineName + " " + itemName).ToLowerInvariant().Split(new[] { ' ', '-', '_', '\'', '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
            if (FromArmorMod(g, itemName ?? lineName)) return words.Any(ToolWords.Contains) ? "TOOLS" : Armor;   // Company Armor (0.19.8)
            string natural = "OTHER";
            try { natural = sectionOf.Invoke(null, new object[] { itemName ?? lineName }) as string ?? "OTHER"; } catch { }
            if (natural == "OTHER" && itemName != null && itemName != lineName)
                try { natural = sectionOf.Invoke(null, new object[] { lineName }) as string ?? "OTHER"; } catch { }
            if (natural != "OTHER") return natural;
            if (g != null && OtherMods.Foreign.Contains(g.Id) && words.Any(ArmorWords.Contains)) return Armor;
            return Ours;
        }

        /// <summary>0.19.7: as each terminal starts, every piece of gear we could sell gets its section now, unlocked or not, under its
        /// STORE line name and its item's name, and each is logged once ("Store Sections plan: NAME (id) in SECTION"). So the plan can
        /// be read on a fresh save, and Store Sections' Api.SectionOf (its --ss-test) reports our choice for locked gear too.</summary>
        internal static void Plan()
        {
            if (!Ready()) return;
            foreach (var g in Catalog.Gear.ToList())
            {
                try
                {
                    if (g == null || g.Id == "robot" || g.Vanilla != null || Catalog.IsPassive(g)) continue;
                    string item = g.SpawnItem ?? g.Name;
                    var section = SectionFor(g, g.Name, item);
                    bool changed = !(done.TryGetValue(g.Name, out var was) && was == section);
                    Give(g.Name, section);
                    if (item != g.Name) Give(item, section);
                    if (changed) Plugin.Log.LogInfo($"Store Sections plan: {g.Name} ({g.Id}{(item != g.Name ? ", item " + item : "")}) in {section}");
                }
                catch (Exception x) { Plugin.Log.LogWarning($"Couldn't plan a store section for {g?.Name}: {x.Message}"); }
            }
        }

        static void Give(string name, string section)
        {
            if (done.TryGetValue(name, out var was) && was == section) return;
            done[name] = section;
            set.Invoke(null, new object[] { name, section });
        }

        [HarmonyPatch(typeof(Terminal), "Start"), HarmonyPostfix]
        static void OnTerminalStart()
        {
            try { Plan(); } catch (Exception e) { Plugin.Log.LogWarning("Couldn't plan Store Sections' sections: " + e.Message); }
        }

        /// <summary>Called as our lines are written onto the STORE page: each gets its section (logged once each).</summary>
        internal static void Sort(IEnumerable<Shop.Entry> entries)
        {
            if (!Ready()) return;
            foreach (var e in entries)
            {
                try
                {
                    var g = Catalog.Get(e.Id);
                    var section = SectionFor(g, e.Name, e.Items != null && e.Items.Count > 0 ? e.Items[0] : null);
                    if (done.TryGetValue(e.Name, out var was) && was == section) continue;
                    done[e.Name] = section;
                    set.Invoke(null, new object[] { e.Name, section });
                    Plugin.Log.LogInfo($"Store Sections: {e.Name} ({e.Id}) in {section}");
                }
                catch (Exception x) { Plugin.Log.LogWarning($"Couldn't give {e.Name} a store section: {x.Message}"); }
            }
        }
    }
}
