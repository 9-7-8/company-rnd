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
            // 0.18.0 (api review A3, A5): projects by id or name, what an item feeds, setting a level, a section
            Check("API: HasProject by id and by name, not a missing one", () => !Api.HasProject(id) ? "id not found"
                : !Api.HasProject("self-test UNLOCK") ? "name not found" : Api.HasProject("no_such_project") ? "a missing one was found" : null);
            Check("API: ProjectsFedBy lists the project for the scrap it names", () => Api.ProjectsFedBy(scrap).Contains(id) ? null : "got " + string.Join(",", Api.ProjectsFedBy(scrap)));
            Check("API: SetLevel locks and unlocks; refuses vanilla upgrades", () =>
                !Api.SetLevel(id, 0) || Api.IsResearched(id) ? "0 didn't lock it"
                : !Api.SetLevel(id, 1) || !Api.IsResearched(id) ? "1 didn't unlock it"
                : Api.SetLevel("v_shovel", 2) ? "a vanilla upgrade was accepted" : null);
            Check("API: SetSection moves a project between RND PROJECTS sections", () =>
                !Api.SetSection(id, "defense") ? "refused" : ProjectsPage.SectionOf(Catalog.Get(id)) != ProjectsPage.Defense ? "not moved"
                : Api.SetSection(id, "nowhere") ? "a made-up section was accepted" : null);
            ProjectsPage.Chosen.Remove(id);
            ProjectsPageChecks();
            Catalog.Gear.RemoveAll(g => g.Id == id || g.Id == itemId);
            Store.S.Gear.Remove(id); Store.S.Gear.Remove(itemId);
            ScrapMatch.Reset();
        }

        /// <summary>RND PROJECTS (queue item 20): three sections, the shovel under offense with a DAMAGE column whose rows
        /// are real scrap, one item on its own, lines that fit the terminal. The whole page goes to a file for a look.</summary>
        static void ProjectsPageChecks()
        {
            // 0.18.1: the page follows the player's Spoilers setting; both settings are checked, then it's put back
            var spoilers = Plugin.Config2.Spoilers;
            bool wasOn = spoilers.Value;
            try
            {
                spoilers.Value = true;
                ProjectsPageSpoilersOn();
                spoilers.Value = false;
                ProjectsPageSpoilersOff();
            }
            finally { spoilers.Value = wasOn; }
        }

        /// <summary>Spoilers on: every scrap and every project, as in 0.18.0.</summary>
        static void ProjectsPageSpoilersOn()
        {
            var page = ProjectsPage.Text("").Replace("\r\n", "\n");   // AppendLine gives \r\n in the game; the terminal shows both alike
            int off = page.IndexOf("== OFFENSE =="), def = page.IndexOf("== DEFENSE =="), gear = page.IndexOf("== GEAR ==");
            Check("RND PROJECTS: offense, defense and gear sections, in that order", () => off < 0 || def < off || gear < def ? $"at {off}, {def}, {gear}" : null);
            var lines = page.Split('\n');
            int sh = System.Array.IndexOf(lines, "SHOVEL");
            Check("RND PROJECTS: the shovel is under offense, with a DAMAGE column and scrap rows", () =>
                sh < 0 ? "no SHOVEL heading" : page.IndexOf("\nSHOVEL\n") > def ? "not under offense"
                : !lines.Skip(sh).Take(4).Any(l => l.StartsWith("SCRAP") && l.Contains("DAMAGE")) ? "no DAMAGE column"
                : !lines.Skip(sh + 2).TakeWhile(l => l.Trim() != "").Any(l => l.Contains(" X")) ? "no scrap rows" : null);
            Check("RND PROJECTS: every line fits the terminal (51 characters)", () =>
                lines.Where(l => l.TrimEnd().Length > 51).Select(l => l.TrimEnd()).FirstOrDefault());
            var one = ProjectsPage.Text("shovel").Replace("\r\n", "\n");
            Check("RND PROJECTS SHOVEL: only the shovel", () => !one.Contains("\nSHOVEL\n") || one.Contains("== DEFENSE ==") ? one.Substring(0, System.Math.Min(200, one.Length)) : null);
            Check("RND PROJECTS DEFENSE: only defense", () => ProjectsPage.Text("defense") is var d && d.Contains("== DEFENSE ==") && !d.Contains("== OFFENSE ==") ? null : "wrong sections");
            try { System.IO.File.WriteAllText(System.IO.Path.Combine(BepInEx.Paths.BepInExRootPath, "CompanyRnD-projects-page.txt"), page); } catch { }
            Note($"RND PROJECTS: {lines.Length} lines; the page is in BepInEx/CompanyRnD-projects-page.txt");
        }

        /// <summary>Spoilers off: scrap nobody has held at a bench isn't named (??? and a count, like RND ITEMS); once a
        /// scrap that feeds the shovel has been held, the shovel shows with that scrap only. The crew's list is put back.</summary>
        static void ProjectsPageSpoilersOff()
        {
            var seen = Store.S.SeenItems;
            var keep = new System.Collections.Generic.List<string>(seen);
            try
            {
                var scrapNames = ScrapMatch.All().Where(n => !string.IsNullOrEmpty(n) && n.Length <= 13).ToList();
                bool IsRow(string line, string name) => line.StartsWith(name + " ", System.StringComparison.Ordinal) && line.Contains(" X");
                seen.Clear();
                var page = ProjectsPage.Text("").Replace("\r\n", "\n");
                var lines = page.Split('\n');
                Check("RND PROJECTS, spoilers off, nothing held yet: no scrap named, ??? instead", () =>
                    lines.FirstOrDefault(l => scrapNames.Any(n => IsRow(l, n))) is string row ? "named: " + row.TrimEnd()
                    : !page.Contains("???") ? "no ???" : null);
                Check("RND PROJECTS, spoilers off: every line fits the terminal (51 characters)", () =>
                    lines.Where(l => l.TrimEnd().Length > 51).Select(l => l.TrimEnd()).FirstOrDefault());
                var shovelScrap = scrapNames.FirstOrDefault(n => Catalog.GearFedBy(n).Any(g => g.Id == "v_shovel"));
                if (shovelScrap == null) { Note("RND PROJECTS, spoilers off: no scrap feeds the shovel; the held-scrap check is skipped"); return; }
                seen.Add(shovelScrap);
                var one = ProjectsPage.Text("shovel").Replace("\r\n", "\n");
                var oneLines = one.Split('\n');
                Check($"RND PROJECTS SHOVEL, spoilers off, {shovelScrap} held: the shovel with that scrap only", () =>
                    !one.Contains("\nSHOVEL\n") ? one.Substring(0, System.Math.Min(200, one.Length))
                    : !oneLines.Any(l => IsRow(l, shovelScrap)) ? $"no {shovelScrap} row"
                    : oneLines.FirstOrDefault(l => scrapNames.Any(n => n != shovelScrap && IsRow(l, n))) is string other ? "also named: " + other.TrimEnd() : null);
                try { System.IO.File.WriteAllText(System.IO.Path.Combine(BepInEx.Paths.BepInExRootPath, "CompanyRnD-projects-page-nospoilers.txt"), page); } catch { }
            }
            finally { seen.Clear(); seen.AddRange(keep); }
        }
    }
}
