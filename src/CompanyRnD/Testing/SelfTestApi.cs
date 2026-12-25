using System.Collections;
using System.Linq;
using UnityEngine;

namespace CompanyRnD
{
    // Self-test: another mod's research project through Api.AddUnlock. See SelfTest.cs.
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
            Check("API: the scrap it names can research it", () => Runner.Options(scrap).Any(o => o.g.Id == id && o.track == TrackId.Unlock) ? null : $"{scrap} can't");
            // an item project that needs the one above first (the armor mod)
            const string itemId = "selftest_item";
            var sold = StartOfRound.Instance.allItemsList.itemsList.FirstOrDefault(i => i != null && !i.isScrap && i.spawnPrefab != null)?.itemName;
            Check("API: an item project with a missing requirement or no item is refused", () =>
                Api.AddItemGear(itemId, "x", "", null, null, sold, 10, "no_such_project") ? "missing requirement accepted"
                : Api.AddItemGear(itemId, "x", "", null, null, null, 10, id) ? "no item accepted" : null);
            bool itemAdded = Api.AddItemGear(itemId, "Self-test item", "Sells an item.", new[] { "selftesttag" }, new[] { scrap }, sold, 77, id);
            Check("API: another mod can add an item project, once", () => !itemAdded ? "not added" : Api.AddItemGear(itemId, "again", "", null, null, sold, 1, null) ? "added twice" : null);
            Check("API: it can't be researched before the project it needs", () => Research.CanResearch(Catalog.Get(itemId), TrackId.Unlock) ? "it can" : null);
            if (added && Store.S.Robots.Count > 0 && Store.S.Robots[0].Current == null)
            {
                Research.Handle(new Request { Type = "start", Robot = 0, GearId = id, Track = TrackId.Unlock, Item = scrap, Value = 10 }, Me);
                yield return new WaitForSecondsRealtime(0.5f);
                Finish(0);
                Check("API: once researched, IsResearched says so", () => Api.IsResearched(id) ? null : "it doesn't");
                if (itemAdded)
                {
                    Check("API: then the item project can be researched", () => Research.CanResearch(Catalog.Get(itemId), TrackId.Unlock) ? null : "it can't");
                    Research.Handle(new Request { Type = "start", Robot = 0, GearId = itemId, Track = TrackId.Unlock, Item = scrap, Value = 10 }, Me);
                    yield return new WaitForSecondsRealtime(0.5f);
                    Finish(0);
                    var entry = Shop.Entries().FirstOrDefault(e => e.Id == itemId);
                    Check("API: once researched, CRD STORE sells its item at its price", () => entry == null ? "not listed" : !entry.Items.Contains(sold) ? $"sells {string.Join(",", entry.Items)}" : entry.Price <= 0 ? $"price {entry.Price}" : null);
                    Note($"API: the item project sells {sold} for {entry?.Price}");
                }
            }
            else Note("API: robot 0 was busy, so the project wasn't researched");
            // projects by id or name, what an item feeds, setting a level, a section
            Check("API: HasProject by id and by name, not a missing one", () => !Api.HasProject(id) ? "id not found"
                : !Api.HasProject("self-test UNLOCK") ? "name not found" : Api.HasProject("no_such_project") ? "a missing one was found" : null);
            Check("API: ProjectsFedBy lists the project for the scrap it names", () => Api.ProjectsFedBy(scrap).Contains(id) ? null : "got " + string.Join(",", Api.ProjectsFedBy(scrap)));
            Check("API: SetLevel locks and unlocks; refuses vanilla upgrades", () =>
                !Api.SetLevel(id, 0) || Api.IsResearched(id) ? "0 didn't lock it"
                : !Api.SetLevel(id, 1) || !Api.IsResearched(id) ? "1 didn't unlock it"
                : Api.SetLevel("v_shovel", 2) ? "a vanilla upgrade was accepted" : null);
            Check("API: SetSection moves a project between CRD PROJECTS sections", () =>
                !Api.SetSection(id, "defense") ? "refused" : ProjectsPage.SectionOf(Catalog.Get(id)) != ProjectsPage.Defense ? "not moved"
                : Api.SetSection(id, "nowhere") ? "a made-up section was accepted" : null);
            ProjectsPage.Chosen.Remove(id);
            ProjectsPageChecks();
            Catalog.Gear.RemoveAll(g => g.Id == id || g.Id == itemId);
            Store.S.Gear.Remove(id); Store.S.Gear.Remove(itemId);
            ScrapMatch.Reset();
        }

        /// <summary>CRD PROJECTS: three sections, the shovel under offense with a DAMAGE column whose rows
        /// are real scrap, one item on its own, lines that fit the terminal. The whole page goes to a file for a look.</summary>
        static void ProjectsPageChecks()
        {
            // the page follows the player's Spoilers setting; both settings are checked, then it's put back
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

        /// <summary>Spoilers on: every project. The first screen is only the sections with counts; a section is a paged
        /// list of names; the scrap x stat table is at CRD PROJECTS NAME; NOW lists only what the crew's scrap can research.</summary>
        static void ProjectsPageSpoilersOn()
        {
            string Page(string q) => ProjectsPage.Text(q).Replace("\r\n", "\n");   // AppendLine gives \r\n in the game; the terminal shows both alike
            string TooWide(string text) => text.Split('\n').Where(l => l.TrimEnd().Length > 51).Select(l => l.TrimEnd()).FirstOrDefault();
            var page = Page("");
            var lines = page.Split('\n');
            int off = page.IndexOf("\nOFFENSE "), def = page.IndexOf("\nDEFENSE "), gear = page.IndexOf("\nGEAR ");
            Check("CRD PROJECTS: offense, defense and gear sections, in that order", () => off < 0 || def < off || gear < def ? $"at {off}, {def}, {gear}" : null);
            Check("CRD PROJECTS: one short screen (no more than 20 lines, no tables)", () => lines.Length > 20 ? $"{lines.Length} lines" : page.Contains("SCRAP ") ? "has a table" : null);
            Check("CRD PROJECTS: every line fits the terminal (51 characters)", () => TooWide(page));
            var offense = Page("offense");
            var offLines = offense.Split('\n');
            int total = ProjectsPage.Look().Visible.Count(g => ProjectsPage.SectionOf(g) == ProjectsPage.Offense);
            int pages = (total + ProjectsPage.PageSize - 1) / ProjectsPage.PageSize;
            Check("CRD PROJECTS OFFENSE: one line per project, the shovel among them", () =>
                !offLines.Any(l => l.StartsWith("SHOVEL ")) && pages <= 1 ? "no SHOVEL line" : offense.Contains("== DEFENSE ==") ? "other sections" : null);
            Check($"CRD PROJECTS OFFENSE: a page holds {ProjectsPage.PageSize} projects at most, and says how to see the next", () =>
            {
                int rows = offLines.SkipWhile(l => !l.StartsWith("NAME TO TYPE")).Skip(1).TakeWhile(l => l.Trim() != "").Count(l => !l.StartsWith(" "));
                if (rows > ProjectsPage.PageSize) return $"{rows} rows";
                if (pages > 1 && !offense.Contains(">CRD PROJECTS OFFENSE 2")) return "no page 2 footer";
                if (pages > 1 && !Page($"offense {pages}").Contains($"(PAGE {pages}/{pages})")) return "no last page";
                return null;
            });
            Check("CRD PROJECTS OFFENSE: every line fits the terminal", () => TooWide(offense));
            var one = Page("shovel");
            var oneLines = one.Split('\n');
            int sh = System.Array.IndexOf(oneLines, "SHOVEL");
            Check("CRD PROJECTS SHOVEL: only the shovel, with a DAMAGE column and scrap rows", () =>
                sh < 0 ? "no SHOVEL heading" : one.Contains("== DEFENSE ==") ? "other sections"
                : !oneLines.Skip(sh).Take(4).Any(l => l.StartsWith("SCRAP") && l.Contains("DAMAGE")) ? "no DAMAGE column"
                : !oneLines.Skip(sh + 2).TakeWhile(l => l.Trim() != "").Any(l => l.Contains(" X")) ? "no scrap rows" : null);
            Check("CRD PROJECTS DEFENSE: no offense projects", () => Page("defense") is var d && d.Split('\n').Any(l => l.StartsWith("SHOVEL ")) ? "lists the shovel" : null);
            var now = Page("now");
            var nowIds = new System.Collections.Generic.HashSet<string>(ProjectsPage.AvailableScrap().SelectMany(n => Runner.Options(n)).Select(o => o.g.Id));
            var nowHeads = new System.Collections.Generic.HashSet<string>(ProjectsPage.Look().Visible.Where(g => nowIds.Contains(g.Id)).Select(ProjectsPage.Heading));
            var listed = now.Split('\n').SkipWhile(l => !l.StartsWith("NAME TO TYPE")).Skip(1).TakeWhile(l => l.Trim() != "")
                .Where(l => !l.StartsWith(" ")).Select(l => nowHeads.Contains(l.Trim()) ? l.Trim() : (l.Length > 27 ? l.Substring(0, 27) : l).Trim()).ToList();
            Check("CRD PROJECTS NOW: only projects the crew's scrap can research now", () =>
                listed.FirstOrDefault(h => !nowHeads.Contains(h)) is string bad ? "lists " + bad
                : nowHeads.Count > 0 && listed.Count == 0 ? "lists none" : TooWide(now));
            // CRD is the word the pages show; RND still works when typed, but no page names it
            // every read-only page and the PICK refusal too (the main page still said "RND PICK")
            Check("CRD: the terminal pages say CRD, never RND", () => new[] { page, offense, now, one, ProjectPick.Text(""), ProjectPick.Text("zzqqx") }
                .Concat(new[] { "", "store", "status", "unlocked", "items", "moons", "collection", "codex" }.Select(TerminalCommands.Page))
                .FirstOrDefault(t => System.Text.RegularExpressions.Regex.IsMatch(t ?? "", @"\bRND\b")) is string bad ? bad.Split('\n').First(l => l.Contains("RND")) : null);
            try { System.IO.File.WriteAllText(System.IO.Path.Combine(BepInEx.Paths.BepInExRootPath, "CompanyRnD-projects-page.txt"), page + "\n\n" + offense + "\n\n" + now + "\n\n" + one); } catch { /* the page copy is for reading after the run: the checks don't need it */ }
            Note($"CRD PROJECTS: first screen {lines.Length} lines, offense {total} projects on {pages} page(s), now {nowIds.Count}; the pages are in BepInEx/CompanyRnD-projects-page.txt");
        }

        /// <summary>Spoilers off: scrap nobody has held at a bench isn't named (??? and a count, like CRD ITEMS); once a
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
                Check("CRD PROJECTS, spoilers off, nothing held yet: no scrap named, ??? counted", () =>
                    lines.FirstOrDefault(l => scrapNames.Any(n => IsRow(l, n))) is string row ? "named: " + row.TrimEnd()
                    : !page.Contains("???") ? "no ???" : null);
                Check("CRD PROJECTS, spoilers off: every line fits the terminal (51 characters)", () =>
                    lines.Where(l => l.TrimEnd().Length > 51).Select(l => l.TrimEnd()).FirstOrDefault());
                var shovelScrap = scrapNames.FirstOrDefault(n => Catalog.GearFedBy(n).Any(g => g.Id == "v_shovel"));
                if (shovelScrap == null) { Note("CRD PROJECTS, spoilers off: no scrap feeds the shovel; the held-scrap check is skipped"); return; }
                seen.Add(shovelScrap);
                var one = ProjectsPage.Text("shovel").Replace("\r\n", "\n");
                var oneLines = one.Split('\n');
                Check($"CRD PROJECTS SHOVEL, spoilers off, {shovelScrap} held: the shovel with that scrap only", () =>
                    !one.Contains("\nSHOVEL\n") ? one.Substring(0, System.Math.Min(200, one.Length))
                    : !oneLines.Any(l => IsRow(l, shovelScrap)) ? $"no {shovelScrap} row"
                    : oneLines.FirstOrDefault(l => scrapNames.Any(n => n != shovelScrap && IsRow(l, n))) is string other ? "also named: " + other.TrimEnd() : null);
                try { System.IO.File.WriteAllText(System.IO.Path.Combine(BepInEx.Paths.BepInExRootPath, "CompanyRnD-projects-page-nospoilers.txt"), page); } catch { /* the page copy is for reading after the run: the checks don't need it */ }
            }
            finally { seen.Clear(); seen.AddRange(keep); }
        }
    }
}
