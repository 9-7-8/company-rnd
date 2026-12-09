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
            if (added && Store.S.Robots.Count > 0 && Store.S.Robots[0].Current == null)
            {
                Research.Handle(new Request { Type = "start", Robot = 0, GearId = id, Track = "unlock", Item = scrap, Value = 10 }, Me);
                yield return new WaitForSecondsRealtime(0.5f);
                Finish(0);
                Check("API: once researched, IsResearched says so", () => Api.IsResearched(id) ? null : "it doesn't");
            }
            else Note("API: robot 0 was busy, so the project wasn't researched");
            Catalog.Gear.RemoveAll(g => g.Id == id);
            Store.S.Gear.Remove(id);
            ScrapMatch.Reset();
        }
    }
}
