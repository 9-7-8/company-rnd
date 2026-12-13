using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>0.19.9 (the owner, 2026-12-13: "Keep Company R&amp;D's"): when another mod sells, on the game's store, an item that
    /// our gear also delivers (Buyable Shotgun Plus's shotgun and shells, a mod's Jailbird, Hand grenade or Kitchen knife),
    /// only our research-gated listing is kept. The other listing is taken off the STORE page and can't be bought: BUY with its
    /// name orders ours if it's researched, else says to research it. The game's own store items are never touched, and the
    /// other mod's item stays in the game's list (taking it out would shift every later item's buy number).
    /// Matched by the item, not the text: the same Item or prefab, the same item name (or our gear's name), or for the
    /// game's shotgun and shells, any store item built on the same part (ShotgunItem, GunAmmo). Each one is logged once.</summary>
    [HarmonyPatch(typeof(Terminal))]
    internal static class StoreDoubles
    {
        static readonly HashSet<string> GameStore = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Walkie-talkie", "Flashlight", "Shovel", "Lockpicker", "Pro-flashlight", "Stun grenade", "Boombox", "TZP-Inhalant",
            "Zap gun", "Jetpack", "Extension ladder", "Radar-booster", "Spray paint", "Weed killer", "Belt bag",
        };
        static readonly Type[] SameKind = { typeof(ShotgunItem), typeof(GunAmmo) };
        static readonly HashSet<string> logged = new HashSet<string>();

        static Item ItemNamed(string name) => name == null ? null :
            StartOfRound.Instance?.allItemsList?.itemsList?.FirstOrDefault(i => i != null && string.Equals((i.itemName ?? "").Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase));

        static Type Kind(Item i)
        {
            var go = i?.spawnPrefab != null ? i.spawnPrefab.GetComponent<GrabbableObject>() : null;
            var t = go != null ? go.GetType() : null;
            return t != null && SameKind.Contains(t) ? t : null;
        }

        /// <summary>The other mods' store items (by buy index) that our gear replaces, with the gear.</summary>
        internal static Dictionary<int, GearDef> Hidden(Terminal t)
        {
            var map = new Dictionary<int, GearDef>();
            var list = t?.buyableItemsList;
            if (list == null || list.Length == 0) return map;
            List<(GearDef g, string name, Item item, Type kind)> ours;
            try
            {
                ours = Catalog.Active.Where(g => g != null && g.Id != "robot" && g.Vanilla == null && !Catalog.IsPassive(g))
                    .Select(g => (g, name: g.SpawnItem ?? (UsableItems.IsItemGear(g.Id) ? g.Name : null)))
                    .Where(x => x.name != null)
                    .Select(x => { var it = ItemNamed(x.name); return (x.g, x.name, it, Kind(it)); }).ToList();
            }
            catch (Exception e) { Plugin.Log.LogWarning("Couldn't check the store for items we also sell: " + e.Message); return map; }
            for (int i = 0; i < list.Length; i++)
            {
                var b = list[i];
                if (b == null || GameStore.Contains((b.itemName ?? "").Trim())) continue;
                var bKind = Kind(b);
                foreach (var (g, name, item, kind) in ours)
                {
                    bool same = (item != null && (b == item || (b.spawnPrefab != null && b.spawnPrefab == item.spawnPrefab)))
                        || string.Equals((b.itemName ?? "").Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase)
                        || string.Equals((b.itemName ?? "").Trim(), g.Name.Trim(), StringComparison.OrdinalIgnoreCase)
                        || (kind != null && bKind == kind);
                    if (!same) continue;
                    map[i] = g;
                    if (logged.Add(b.itemName + "|" + g.Id))
                        Plugin.Log.LogInfo($"Store: \"{b.itemName}\" (another mod's, ${b.creditsWorth}) is taken off the game's store: Company R&D sells it as {g.Name} once researched");
                    break;
                }
            }
            return map;
        }

        /// <summary>Takes the replaced items' lines off the STORE page, before Store Sections sorts it. Our own lines (ending
        /// "(Company R&amp;D)") stay, even with the same name.</summary>
        [HarmonyPostfix, HarmonyPatch("TextPostProcess"), HarmonyPriority(Priority.First), HarmonyBefore(StoreSectionsLink.Guid)]
        static void OffThePage(Terminal __instance, ref string __result)
        {
            if (__result == null || !__result.Contains("  //  Price: $")) return;
            try
            {
                var hidden = Hidden(__instance);
                if (hidden.Count == 0) return;
                var names = hidden.Keys.Select(i => __instance.buyableItemsList[i].itemName).Where(n => n != null).Distinct().ToList();
                var kept = __instance.buyableItemsList.Where((x, i) => x != null && !hidden.ContainsKey(i)).Select(x => x.itemName).ToList();
                var lines = __result.Split('\n').ToList();
                int before = lines.Count;
                lines.RemoveAll(l => !l.Contains("(Company R&D)") && names.Any(n => !kept.Contains(n) && l.StartsWith("* " + n + "  //  Price: $")));
                if (lines.Count != before) __result = string.Join("\n", lines);
            }
            catch (Exception e) { Plugin.Log.LogWarning("Couldn't take doubled items off the store page: " + e.Message); }
        }

        /// <summary>BUY (or the name alone) of a replaced item: our order page if the gear is researched, else what to research.</summary>
        [HarmonyPostfix, HarmonyPatch("ParsePlayerSentence")]
        static void NotTheirs(Terminal __instance, ref TerminalNode __result)
        {
            try
            {
                if (__result == null || __result.buyItemIndex < 0) return;
                var hidden = Hidden(__instance);
                if (!hidden.TryGetValue(__result.buyItemIndex, out var g)) return;
                var entry = Shop.Entries().FirstOrDefault(e => e.Id == g.Id);
                int amount = Mathf.Max(1, __instance.playerDefinedAmount);
                __result = entry != null ? TerminalCommands.OrderFor(__instance, entry.Name + (amount > 1 ? " " + amount : ""))
                    : TerminalCommands.Message($"{g.Name} is sold by Company R&D once it's researched.\n\nType CRD for research.");
            }
            catch (Exception e) { Plugin.Log.LogWarning("Couldn't check a store order against Company R&D's gear: " + e.Message); }
        }
    }
}
