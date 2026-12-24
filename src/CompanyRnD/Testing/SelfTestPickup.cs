using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CompanyRnD
{
    // Self-test: the pick-up tip (5hi, the user 2026-12-08, Q36). See SelfTest.cs.
    internal static partial class SelfTest
    {
        /// <summary>Picks up real scrap with the game's own grab: the tip is titled "Research this!" and names its projects;
        /// with PickupTipProjects off it only says it can be researched; with PickupTip off nothing shows; switching slots
        /// doesn't show it again.</summary>
        static IEnumerator PickupFlow()
        {
            Check("pick-up tip: lists two projects, then how many more", () =>
                ResearchHints.List(new List<string> { "A" }) == "A" && ResearchHints.List(new List<string> { "A", "B" }) == "A, B"
                && ResearchHints.List(new List<string> { "A", "B", "C", "D" }) == "A, B and 2 more" ? null : "wrong wording");
            var p = P;
            var scrap = StartOfRound.Instance.allItemsList.itemsList.FirstOrDefault(i => i != null && i.isScrap && i.spawnPrefab != null && !i.twoHanded
                && ResearchHints.LeftToResearch(i.itemName).Count > 0);
            if (scrap == null) { Fail("pick-up tip", "no one-handed scrap that researches anything"); yield break; }
            var cfg = Plugin.Config2;
            cfg.PickupTip.ConfigFile.SaveOnConfigSet = false; // only for this run, not in the profile's settings file
            var want = ResearchHints.List(ResearchHints.LeftToResearch(scrap.itemName));
            foreach (var (on, names) in new[] { (true, true), (true, false), (false, true) })
            {
                cfg.PickupTip.Value = on; cfg.PickupTipProjects.Value = names;
                while (p.currentlyHeldObjectServer != null) { p.DiscardHeldObject(); yield return new WaitForSecondsRealtime(1f); }
                Tips.LastHeader = Tips.LastBody = null;
                var it = UsableItems.SpawnByName(scrap.itemName, p.transform.position + p.transform.forward * 1.2f);
                yield return new WaitForSecondsRealtime(1.5f);
                yield return Runner.GrabReturned(p, it.NetworkObjectId);
                for (float t = 0; t < 5 && p.currentlyHeldObjectServer != it; t += 0.25f) yield return new WaitForSecondsRealtime(0.25f);
                yield return new WaitForSecondsRealtime(0.5f);
                string label = !on ? "off" : names ? "with projects" : "without projects";
                Check($"pick-up tip {label}: {scrap.itemName}", () =>
                    p.currentlyHeldObjectServer != it ? "couldn't pick it up"
                    : !on ? (Tips.LastBody == null ? null : $"showed \"{Tips.LastBody}\"")
                    : Tips.LastHeader != ResearchHints.Title ? $"title \"{Tips.LastHeader}\""
                    : Tips.LastBody != (names ? $"This can be used for {want}." : "This can be researched.") ? $"text \"{Tips.LastBody}\"" : null);
                if (on && names)
                {
                    // switching to another slot and back isn't a pick-up
                    Tips.LastBody = null;
                    p.SwitchToItemSlot((p.currentItemSlot + 1) % p.ItemSlots.Length);
                    yield return new WaitForSecondsRealtime(0.5f);
                    p.SwitchToItemSlot(System.Array.IndexOf(p.ItemSlots, it));
                    yield return new WaitForSecondsRealtime(0.5f);
                    Check("pick-up tip: not again when switching slots", () => Tips.LastBody == null ? null : $"showed \"{Tips.LastBody}\"");
                }
                p.DiscardHeldObject(); yield return new WaitForSecondsRealtime(0.5f);
                if (it != null && it.NetworkObject.IsSpawned) it.NetworkObject.Despawn(true);
            }
            cfg.PickupTip.Value = cfg.PickupTipProjects.Value = true;
        }
    }
}
