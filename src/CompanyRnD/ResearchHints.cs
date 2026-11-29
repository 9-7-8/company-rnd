using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;

namespace CompanyRnD
{
    /// <summary>The user, 2026-11-27: picking up scrap that could be researched but never has been shows a tip on the
    /// right of the screen saying so. Once per kind of item per session, so it doesn't nag.</summary>
    internal static class ResearchHints
    {
        static GrabbableObject last;
        static readonly HashSet<string> shown = new HashSet<string>();

        public static void Tick(PlayerControllerB p)
        {
            var held = p?.currentlyHeldObjectServer;
            if (held == last) return;
            last = held;
            var name = held?.itemProperties?.itemName;
            if (string.IsNullOrEmpty(name) || held is GearItem || held is KitItem || Weapons.IsCopy(name)) return;
            var key = Catalog.Norm(name);
            if (shown.Contains(key)) return;
            var feeds = Catalog.GearFedBy(name).ToList();
            // every scrap has a use, so only point out what makes new gear, or vanilla gear that can be upgraded
            if (!Catalog.DirectlyFedBy(name).Any(g => g.Vanilla == null || Catalog.Norm(g.Vanilla) == key)) return;
            if (Store.S.SeenItems.Any(x => Catalog.Norm(x) == key)) return; // already researched once
            shown.Add(key);
            string what = Plugin.Config2.Spoilers.Value || feeds.Count == 1 && feeds[0].Id == "robot"
                ? "researches into " + string.Join(", ", feeds.Select(g => g.Name)) + "."
                : "bring it to a research bench at the Company.";
            TestLog.Log("HINT", $"item=\"{name}\"");
            HUDManager.Instance?.DisplayTip("Research this!", $"{name}: {what}", false, false, "");
        }
    }
}
