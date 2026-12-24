using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;

namespace CompanyRnD
{
    /// <summary>Picking up scrap shows a tip saying what it can research (the user, 2026-12-08, Q36: title "Research this!",
    /// text "This can be used for (project name), (second project if applicable)"), so you know at once whether to take it
    /// to a robot or sell it. Every pick-up, not on switching slots. PickupTip turns it off; PickupTipProjects off says only
    /// that it can be researched. With PickupTipOnlyAtCompany (the default, the owner 2026-12-23) it shows only at the Company
    /// (Gordion): anywhere else a pick-up does no research lookup at all. 0.20.2: it lists only what is left to research.</summary>
    internal static class ResearchHints
    {
        internal const string Title = "Research this!";
        static readonly HashSet<GrabbableObject> had = new HashSet<GrabbableObject>();

        public static void Tick(PlayerControllerB p)
        {
            if (p?.ItemSlots == null) return;
            GrabbableObject picked = null;
            foreach (var it in p.ItemSlots) if (it != null && !had.Contains(it)) picked = it;
            had.Clear();
            foreach (var it in p.ItemSlots) if (it != null) had.Add(it);
            if (picked == null || !Plugin.Config2.PickupTip.Value) return;
            if (Plugin.Config2.PickupTipOnlyAtCompany.Value && !Research.AtCompany) return; // on a moon: no lookups, no list, no tip
            var text = TipFor(picked);
            if (text == null) return;
            TestLog.Log("HINT", $"item=\"{picked.itemProperties.itemName}\"");
            Tips.Show(Title, text);
        }

        /// <summary>The tip's text for this item, or null if it researches nothing (gear, kits, bodies, nothing left to research).</summary>
        internal static string TipFor(GrabbableObject item)
        {
            if (!Runner.Researchable(item) || (!item.itemProperties.isScrap && !KeyResearch.IsKey(item))) return null; // scrap only (the owner's words: "pick up a piece of scrap"), and keys (0.20.6)
            var names = LeftToResearch(item.itemProperties.itemName);
            if (names.Count == 0) return null; // 0.20.2: nothing left for it: no tip at all
            return Plugin.Config2.PickupTipProjects.Value ? $"This can be used for {List(names)}." : "This can be researched.";
        }

        /// <summary>The projects this item can still start, by name, each once.</summary>
        internal static List<string> Projects(string itemName) => Runner.Options(itemName).Select(o => o.g.Name).Distinct().ToList();

        /// <summary>0.20.2 (the owner, 2026-12-23: "should only show research projects you still have left available to
        /// research"): the projects this item can still start that no bench is researching right now. Finished unlocks and
        /// tracks at their cap are already out (Research.CanResearch); repeatable ones (robot repairs) stay; 0.20.3: the price track stops at its floor like a cap.</summary>
        internal static List<string> LeftToResearch(string itemName)
        {
            var busy = new HashSet<(string, string)>();
            var robots = Store.S?.Robots;
            if (robots != null) foreach (var r in robots) if (r?.Current != null) busy.Add((r.Current.GearId, r.Current.Track));
            return Runner.Options(itemName).Where(o => !busy.Contains((o.g.Id, o.track))).Select(o => o.g.Name).Distinct().ToList();
        }

        /// <summary>"A", "A, B", or "A, B and 3 more".</summary>
        internal static string List(List<string> names) =>
            names.Count <= 2 ? string.Join(", ", names) : $"{names[0]}, {names[1]} and {names.Count - 2} more";
    }
}
