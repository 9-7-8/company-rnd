using System;
using System.Collections.Generic;
using System.Linq;

namespace CompanyRnD
{
    /// <summary>The even scrap spread (queue 5hh). Her words: "evenly distribute different scrap to different research projects",
    /// "needs to be done dynamically at launch", "it also needs to be deterministic", "keep most of the stuff in its existing
    /// category, but if you see one category ends up way over [...] you'll rebalance from there"; her answer Q43: "Lock each
    /// item on the first time it's researched. No project with more than twice the average."
    ///
    /// How (Claude's reading): a project's load is how many kinds of scrap in this game feed it. While a project has more than
    /// twice the average, it lets go of scrap that feeds it only by a tag or a closest match (never scrap its recipe names, never
    /// locked scrap), the scrap with the most other projects first. Scrap left with no project that never runs out gets the
    /// least-fed one of those. Ties are settled by a fixed hash of the names, so every PC with the same mods gets the same spread.
    /// Scrap researched once keeps the projects it had then, in the save, whatever mods change later.</summary>
    internal static class Spread
    {
        static Dictionary<string, HashSet<string>> removed, added; // by Catalog.Norm(item): gear ids
        static string builtKey;

        public static void Reset() { removed = null; added = null; builtKey = null; }

        public static bool Removed(string itemName, GearDef g) { Build(); return removed.TryGetValue(Catalog.Norm(itemName), out var s) && s.Contains(g.Id); }

        public static IEnumerable<GearDef> Added(string itemName)
        {
            Build();
            return added.TryGetValue(Catalog.Norm(itemName), out var s) ? Catalog.Active.Where(g => s.Contains(g.Id)) : Enumerable.Empty<GearDef>();
        }

        /// <summary>Scrap researched for the first time keeps today's projects for good (host, saved).</summary>
        public static void Lock(string itemName)
        {
            var key = Catalog.Norm(itemName);
            if (string.IsNullOrEmpty(key) || Store.S == null || Store.S.LockedFeeds.ContainsKey(key) || !ScrapMatch.IsScrap(itemName)) return;
            Store.S.LockedFeeds[key] = Catalog.GearFedBy(itemName).Select(g => g.Id).Distinct().ToList();
            TestLog.Log("SPREAD", $"lock item=\"{itemName}\" gear={string.Join(",", Store.S.LockedFeeds[key])}");
        }

        static HashSet<string> Raw(string itemName) =>
            new HashSet<string>(Catalog.DirectlyFedBy(itemName).Concat(ScrapMatch.Extra(itemName)).Where(g => g.Id != "robot").Select(g => g.Id));

        /// <summary>Who feeds what, before and after the spread (for the self-test and the log).</summary>
        internal static Dictionary<string, int> Loads(bool after)
        {
            Build();
            var loads = Projects().ToDictionary(g => g.Id, g => 0);
            foreach (var name in ScrapMatch.All())
                foreach (var id in after ? Catalog.GearFedBy(name).Select(g => g.Id).Distinct() : Raw(name))
                    if (loads.ContainsKey(id)) loads[id]++;
            return loads;
        }

        static IEnumerable<GearDef> Projects() => Catalog.Active.Where(g => g.Id != "robot");

        static uint Mix(string a, string b)
        {
            uint h = 2166136261;
            foreach (char c in Catalog.Norm(a) + "|" + b) h = unchecked((h ^ c) * 16777619);
            return h;
        }

        static void Build()
        {
            var items = ScrapMatch.All();
            var locks = Store.S?.LockedFeeds ?? new Dictionary<string, List<string>>();
            var key = items.Count + "|" + Catalog.Active.Count() + "|" + locks.Count;
            if (removed != null && key == builtKey) return;
            builtKey = key;
            removed = new Dictionary<string, HashSet<string>>(); added = new Dictionary<string, HashSet<string>>();
            var projects = Projects().ToList();
            var ids = new HashSet<string>(projects.Select(g => g.Id));
            var openEnded = new HashSet<string>(projects.Where(ScrapMatch.OpenEnded).Select(g => g.Id));
            // each item's projects now: locked ones as saved, the rest as the recipes, tags and closest matches give
            var feeds = new Dictionary<string, HashSet<string>>();
            foreach (var name in items)
            {
                var n = Catalog.Norm(name);
                feeds[name] = locks.TryGetValue(n, out var l) ? new HashSet<string>(l.Where(ids.Contains)) : Raw(name);
            }
            var load = projects.ToDictionary(g => g.Id, g => feeds.Values.Count(f => f.Contains(g.Id)));
            if (projects.Count == 0) return;
            double cap = 2.0 * load.Values.Sum() / projects.Count;
            foreach (var g in projects.OrderByDescending(p => load[p.Id]).ThenBy(p => p.Id, StringComparer.Ordinal).ToList())
            {
                while (load[g.Id] > cap)
                {
                    var pick = items.Where(name => feeds[name].Contains(g.Id) && !locks.ContainsKey(Catalog.Norm(name)) && !Catalog.Lists(g, name))
                        .OrderByDescending(name => feeds[name].Count).ThenBy(name => Mix(name, g.Id)).ThenBy(name => name, StringComparer.Ordinal).FirstOrDefault();
                    if (pick == null) break; // only named or locked scrap left: it stays over
                    feeds[pick].Remove(g.Id); load[g.Id]--;
                    Mark(removed, pick, g.Id);
                    if (feeds[pick].Any(id => openEnded.Contains(id))) continue; // it can still always go somewhere
                    var to = projects.Where(p => p.Id != g.Id && openEnded.Contains(p.Id) && !feeds[pick].Contains(p.Id) && load[p.Id] + 1 <= cap)
                        .OrderBy(p => load[p.Id]).ThenBy(p => Mix(pick, p.Id)).ThenBy(p => p.Id, StringComparer.Ordinal).FirstOrDefault();
                    if (to == null) { feeds[pick].Add(g.Id); load[g.Id]++; removed[Catalog.Norm(pick)].Remove(g.Id); break; }
                    feeds[pick].Add(to.Id); load[to.Id]++;
                    Mark(added, pick, to.Id);
                }
            }
            // 5hj: a project another mod added with no recipe at all (no tags, no named scrap) gets its own share too: the
            // average load of the projects that have a recipe, from the scrap that feeds the fewest projects (it still feeds those)
            var bare = projects.Where(p => p.Tags.Length == 0 && p.Items.Length == 0).OrderBy(p => p.Id, StringComparer.Ordinal).ToList();
            var withRecipe = projects.Where(p => !bare.Contains(p)).ToList();
            int share = Math.Max(1, withRecipe.Count == 0 ? 1 : (int)Math.Floor((double)withRecipe.Sum(p => load[p.Id]) / withRecipe.Count));
            int given = 0;
            foreach (var p in bare)
                while (load[p.Id] < share)
                {
                    var pick = items.Where(name => !feeds[name].Contains(p.Id) && !locks.ContainsKey(Catalog.Norm(name)))
                        .OrderBy(name => feeds[name].Count).ThenBy(name => Mix(name, p.Id)).ThenBy(name => name, StringComparer.Ordinal).FirstOrDefault();
                    if (pick == null) break;
                    feeds[pick].Add(p.Id); load[p.Id]++; given++;
                    Mark(added, pick, p.Id);
                }
            if (given > 0) Plugin.Log.LogInfo($"Scrap spread: {bare.Count} project(s) with no recipe got {share} kind(s) of scrap each ({given} links).");
            int moved = removed.Values.Sum(s => s.Count);
            if (moved > 0) Plugin.Log.LogInfo($"Scrap spread: {moved} scrap-to-project link(s) moved so no project has more than twice the average ({cap / 2:0.#} kinds of scrap each): "
                + string.Join("; ", removed.Select(kv => $"{kv.Key} off {string.Join(",", kv.Value)}" + (added.TryGetValue(kv.Key, out var a) ? $" onto {string.Join(",", a)}" : ""))));
        }

        static void Mark(Dictionary<string, HashSet<string>> d, string name, string id)
        {
            var n = Catalog.Norm(name);
            if (!d.TryGetValue(n, out var s)) d[n] = s = new HashSet<string>();
            s.Add(id);
        }
    }
}
