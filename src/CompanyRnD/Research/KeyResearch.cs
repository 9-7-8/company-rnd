using System.Collections.Generic;
using System.Linq;

namespace CompanyRnD
{
    /// <summary>0.20.6 (the owner, 2026-12-23: "to make keys more useful: in CRD, they should be able to be researched into any
    /// research project you have at least one level in"): a key (the game's Key, and other mods' keys that are KeyItems) is a
    /// sample for every project already started: gear that's unlocked, or a vanilla item with an upgrade researched. It counts
    /// as one sample, like any other scrap (research counts samples, not credits). Projects at level 0 still need their own
    /// scrap (a key keeps whatever it fed before), tracks at their cap are left out (Research.CanResearch), and a bought key
    /// can't be researched (Bought.Refusal), the same as any bought item. Opening doors is the game's and isn't touched.
    /// Name-based, like the rest of the bench: the host only sees the item's name on a placed sample.</summary>
    internal static class KeyResearch
    {
        static readonly HashSet<string> names = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase) { "Key" };
        static int seenCount = -1;

        /// <summary>Is an item with this name a key (its prefab is a KeyItem, or a subclass)?</summary>
        public static bool IsKeyName(string itemName)
        {
            if (string.IsNullOrEmpty(itemName)) return false;
            var items = StartOfRound.Instance?.allItemsList?.itemsList;
            if (items != null && items.Count != seenCount)
            {
                seenCount = items.Count;
                foreach (var it in items)
                    if (it?.spawnPrefab != null && !string.IsNullOrEmpty(it.itemName) && it.spawnPrefab.GetComponent<KeyItem>() != null) names.Add(it.itemName);
            }
            return names.Contains(itemName.Trim());
        }

        public static bool IsKey(GrabbableObject g) => g is KeyItem || (g?.itemProperties != null && IsKeyName(g.itemProperties.itemName));

        /// <summary>A project with at least one level: unlocked gear, or a vanilla item with any upgrade researched. Never the
        /// robot repair.</summary>
        public static bool Started(GearDef g)
        {
            if (g == null || g.Id == "robot" || !Rules.On(g.Id)) return false;
            var p = Store.S.Progress(g.Id);
            if (g.Vanilla == null) return p.Unlocked;
            return p.EffectLevel > 1 || p.DurationLevel > 0 || p.CooldownLevel > 0 || p.YieldLevel > 0;
        }

        /// <summary>The started projects a key can go to (on top of what it feeds by name or tag).</summary>
        public static IEnumerable<GearDef> StartedProjects(string itemName) =>
            IsKeyName(itemName) ? Catalog.Active.Where(Started) : Enumerable.Empty<GearDef>();

        /// <summary>The bench and the host's check: the normal feeds, and for a key every started project.</summary>
        public static bool Feeds(GearDef g, string itemName) => Catalog.Feeds(g, itemName) || (IsKeyName(itemName) && Started(g));

        /// <summary>Everything this item can go to on a bench.</summary>
        public static IEnumerable<GearDef> FedBy(string itemName) => Catalog.GearFedBy(itemName).Concat(StartedProjects(itemName)).Distinct();
    }
}
