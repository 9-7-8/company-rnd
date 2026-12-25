using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx.Bootstrap;
using HarmonyLib;

namespace CompanyRnD
{
    /// <summary>Store Sections (soft dependency, 0.2.0 or later; the owner): the gear we list on the game's STORE page
    /// goes in the store's usual sections (an unlocked weapon under WEAPONS, a light under LIGHTS ...), not a section of ours.
    /// (the owner: "all CRD gear unlocks should show up in the normal store, in their correct categories by
    /// store categories"): no COMPANY R&amp;D section any more. Our own gear is sorted by the map below; other mods' gear by the
    /// section that mod asked for (<see cref="Api.SetStoreSection"/>), then Company Armor's to ARMOR, then Store Sections' own
    /// sorting of its item (which also follows that mod's own choice, such as Pegasus's PEGASUS), then armor words, then
    /// wherever Store Sections puts it (OTHER if nothing fits). Without Store Sections, or with one older than 0.2.0, the lines
    /// stay in one list under the game's items.</summary>
    [HarmonyPatch]
    internal static class StoreSectionsLink
    {
        internal const string Guid = "nine78.storesections", Armor = "ARMOR";

        /// <summary>The store section another mod asked for, by project id (<see cref="Api.SetStoreSection"/>).</summary>
        internal static readonly Dictionary<string, string> Asked = new Dictionary<string, string>();

        /// <summary>Our gear by id. Anything not here goes by Store Sections' sorting, then COMPANY R&amp;D.</summary>
        static readonly Dictionary<string, string> Map = new Dictionary<string, string>
        {
            // weapons (in Store Sections 0.3.0's three; with an older one, all WEAPONS), and what stuns or stops an enemy
            ["hammer"] = "MELEE",
            ["shotgun"] = "GUNS",
            ["smg"] = "GUNS",
            ["arc"] = "GUNS",
            ["shrink"] = "GUNS",
            ["freeze"] = "GUNS",
            ["mine"] = "EXPLOSIVES",
            ["frag"] = "EXPLOSIVES",
            ["stasis"] = "EXPLOSIVES",
            ["scare"] = "EXPLOSIVES",
            // lights
            ["flare"] = "LIGHTS",
            [OtherMods.EliteId] = "LIGHTS",
            // tools (the grapple next to the ladder and jetpack; the stim next to the TZP)
            ["hook"] = "TOOLS",
            ["jar"] = "TOOLS",
            ["jammer"] = "TOOLS",
            ["stim"] = "TOOLS",
            // utility (teleports and scans, next to the radar booster)
            ["recall"] = "UTILITY",
            ["relay"] = "UTILITY",
            ["lidar"] = "UTILITY",
            // these four had a COMPANY R&D section; now in the store's own: the bomb and the trap with the explosives
            // and traps, the cloak and the decoy (a tune that draws enemies away) with the utility gear
            ["sporebomb"] = "EXPLOSIVES",
            ["slimetrap"] = "EXPLOSIVES",
            ["cloak"] = "UTILITY",
            ["decoy"] = "UTILITY",
        };

        static readonly HashSet<string> ArmorWords = new HashSet<string>(
            "armor armour armored armoured vest helmet helm plate plating shield boots boot greaves gauntlets kevlar carrier ward suit harness gorget bracer bracers pauldron cuirass".Split(' '));
        static readonly HashSet<string> ToolWords = new HashSet<string>("cutter cutters tool tools wrench pliers kit repair".Split(' '));

        /// <summary>Gear from Company Armor: its item's parts come from an assembly named like "armor", or its id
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
                var api = TypeFinder.Find("StoreSectionsMod.Api");
                add = AccessTools.Method(api, "AddSection", new[] { typeof(string), typeof(string), typeof(int) });
                set = AccessTools.Method(api, "SetSection", new[] { typeof(string), typeof(string) });
                sectionOf = AccessTools.Method(api, "SectionOf", new[] { typeof(string) });
                split = AccessTools.Field(api, "Melee") != null;
                if (add == null || sectionOf == null) { set = null; Plugin.Log.LogInfo("Store Sections is older than 0.2.0: our gear stays in its OTHER section"); return false; }
                add.Invoke(null, new object[] { Armor, Armor, 150 });   // just after WEAPONS; hidden while empty
                return true;
            }
            catch (Exception e) { set = null; Plugin.Log.LogWarning("Couldn't use Store Sections: " + e.Message); return false; }
        }

        /// <summary>The section for one of our STORE page lines: always one of Store Sections' (or ARMOR, or one another mod
        /// asked for), never a section of ours.</summary>
        internal static string SectionFor(GearDef g, string lineName, string itemName)
        {
            if (g != null && Asked.TryGetValue(g.Id, out var asked)) return Kind(asked);   // the mod's own choice
            if (g != null && Map.TryGetValue(g.Id, out var s)) return Kind(s);
            if (g != null && WeaponResearch.All.Any(w => w.Id == g.Id)) return "WEAPONS";   // Store Sections 0.3.0 sorts it into its three by name
            var words = (lineName + " " + itemName).ToLowerInvariant().Split(new[] { ' ', '-', '_', '\'', '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
            if (FromArmorMod(g, itemName ?? lineName)) return words.Any(ToolWords.Contains) ? "TOOLS" : Armor;   // Company Armor
            string natural = "OTHER";
            try { natural = sectionOf.Invoke(null, new object[] { itemName ?? lineName }) as string ?? "OTHER"; } catch { /* Store Sections couldn't place it: it stays in OTHER */ }
            if (natural == "OTHER" && itemName != null && itemName != lineName)
                try { natural = sectionOf.Invoke(null, new object[] { lineName }) as string ?? "OTHER"; } catch { /* Store Sections couldn't place it: it stays in OTHER */ }
            if (natural != "OTHER") return natural;
            if (g != null && OtherMods.Foreign.Contains(g.Id) && words.Any(ArmorWords.Contains)) return Armor;
            return "OTHER";   // Store Sections' own last section (was COMPANY R&D)
        }

        /// <summary>As each terminal starts, every piece of gear we could sell gets its section now, unlocked or not, under its
        /// STORE line name and its item's name, and each is logged once ("Store Sections plan: NAME (id) in SECTION"). So the plan can
        /// be read on a fresh save, and Store Sections' Api.SectionOf (its --ss-test) reports our choice for locked gear too.</summary>
        internal static void Plan()
        {
            if (!Ready()) return;
            if (CompanyShelves.Ready) Give(CompanyShelves.Name, "UTILITY");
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
                    var ammo = Ammo.For(g.Id); if (ammo != null) Give(ammo.Name, section); // its ammo beside it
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

        /// <summary>Each terminal reads the store's sections when it starts, so ours are handed over then.</summary>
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
                    // ammo goes in its gear's section; the Storage Shelf with the utility gear (storage, like the belt bag)
                    var g = Catalog.Get(e.Id != null && e.Id.StartsWith("ammo:") ? e.Id.Substring(5) : e.Id);
                    var section = e.Id == CompanyShelves.Id ? "UTILITY" : SectionFor(g, e.Name, e.Items != null && e.Items.Count > 0 ? e.Items[0] : null);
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
