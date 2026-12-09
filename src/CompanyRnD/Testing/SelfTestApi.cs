using System.Collections;
using System.Linq;
using UnityEngine;

namespace CompanyRnD
{
    // Self-test: another mod's research project through Api.AddUnlock (5gx/5hk/5hb, 2026-12-08). See SelfTest.cs.
    internal static partial class SelfTest
    {
        /// <summary>Adds a project the way another mod would, researches it at robot 0 with scrap that has its tag, checks
        /// IsResearched, then takes it out again so nothing after this sees it.</summary>
        static IEnumerator ApiUnlockFlow()
        {
            const string id = "selftest_unlock";
            var scrap = StartOfRound.Instance.allItemsList.itemsList.FirstOrDefault(i => i != null && i.isScrap)?.itemName;
            bool added = Api.AddUnlock(id, "Self-test unlock", "Unlocks nothing.", new[] { "selftesttag" }, new[] { scrap });
            Check("API: another mod can add a research project, once", () => !added ? "not added" : Api.AddUnlock(id, "again", "", null) ? "added twice" : null);
            Check("API: the project isn't researched at first", () => Api.IsResearched(id) ? "it is" : null);
            Check("API: the scrap it names can research it", () => Runner.Options(scrap).Any(o => o.g.Id == id && o.track == "unlock") ? null : $"{scrap} can't");
            // an item project that needs the one above first (5hd, the armor mod)
            const string itemId = "selftest_item";
            var sold = StartOfRound.Instance.allItemsList.itemsList.FirstOrDefault(i => i != null && !i.isScrap && i.spawnPrefab != null)?.itemName;
            Check("API: an item project with a missing requirement or no item is refused", () =>
                Api.AddItemGear(itemId, "x", "", null, null, sold, 10, "no_such_project") ? "missing requirement accepted"
                : Api.AddItemGear(itemId, "x", "", null, null, null, 10, id) ? "no item accepted" : null);
            bool itemAdded = Api.AddItemGear(itemId, "Self-test item", "Sells an item.", new[] { "selftesttag" }, new[] { scrap }, sold, 77, id);
            Check("API: another mod can add an item project, once", () => !itemAdded ? "not added" : Api.AddItemGear(itemId, "again", "", null, null, sold, 1, null) ? "added twice" : null);
            Check("API: it can't be researched before the project it needs", () => Research.CanResearch(Catalog.Get(itemId), "unlock") ? "it can" : null);
            if (added && Store.S.Robots.Count > 0 && Store.S.Robots[0].Current == null)
            {
                Research.Handle(new Request { Type = "start", Robot = 0, GearId = id, Track = "unlock", Item = scrap, Value = 10 }, Me);
                yield return new WaitForSecondsRealtime(0.5f);
                Finish(0);
                Check("API: once researched, IsResearched says so", () => Api.IsResearched(id) ? null : "it doesn't");
                if (itemAdded)
                {
                    Check("API: then the item project can be researched", () => Research.CanResearch(Catalog.Get(itemId), "unlock") ? null : "it can't");
                    Research.Handle(new Request { Type = "start", Robot = 0, GearId = itemId, Track = "unlock", Item = scrap, Value = 10 }, Me);
                    yield return new WaitForSecondsRealtime(0.5f);
                    Finish(0);
                    var entry = Shop.Entries().FirstOrDefault(e => e.Id == itemId);
                    Check("API: once researched, CRD STORE sells its item at its price", () => entry == null ? "not listed" : !entry.Items.Contains(sold) ? $"sells {string.Join(",", entry.Items)}" : entry.Price <= 0 ? $"price {entry.Price}" : null);
                    Note($"API: the item project sells {sold} for {entry?.Price}");
                }
            }
            else Note("API: robot 0 was busy, so the project wasn't researched");
            Catalog.Gear.RemoveAll(g => g.Id == id || g.Id == itemId);
            Store.S.Gear.Remove(id); Store.S.Gear.Remove(itemId);
            ScrapMatch.Reset();
        }
    }
}
