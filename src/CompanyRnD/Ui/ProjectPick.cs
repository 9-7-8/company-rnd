using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CompanyRnD
{
    /// <summary>CRD PICK NAME [STAT] [BENCH]: changes a bench's research project from the terminal, the same as R at
    /// the bench. The owner (play night): "We DEFINITELY need a better way of viewing / controlling all the research
    /// project options". Same rules as R: only the scrap on a bench whose project can still change (the day it went down,
    /// until you leave the Company), only projects that scrap can research now, only if this player may manage research
    /// (AnyoneCanUse, else the host). It sends the bench's own "retarget" request, so the host checks it again and everyone
    /// sees the same notice. NAME is the name CRD PROJECTS shows; STAT is a column of its table (DAMAGE, SPEED...); BENCH is
    /// a robot's name, needed only when two benches could both take it.</summary>
    internal static class ProjectPick
    {
        static bool CanManage => Plugin.Config2.AnyoneCanUse.Value || Net.IsHost;

        /// <summary>Benches whose project can still change (the bench's own rule: Project.CancelAllowed).</summary>
        static List<int> Changeable()
        {
            var robots = Store.S.Robots;
            return Enumerable.Range(0, robots.Count).Where(i => robots[i].Current != null && !robots[i].Current.Done && robots[i].Current.CancelAllowed).ToList();
        }

        /// <summary>The word for a stat, as in CRD PROJECTS NAME's table (lower case).</summary>
        static string StatWord(GearDef g, string track) => ProjectsPage.Label(g, track).ToLowerInvariant();

        static bool StatMatches(GearDef g, string track, string word)
        {
            if (word == StatWord(g, track) || word == track) return true;
            switch (track)
            {
                case TrackId.Effect: return word == "stronger" || word == "damage" || word == "power" || word == "level";
                case TrackId.Duration: return word == "longer" || word == "lasts" || word == "uses" || word == "duration";
                case TrackId.Cooldown: return word == "faster" || word == "speed" || word == "shots" || word == "cooldown";
                case TrackId.Yield: return word == "price" || word == "cheaper" || word == "more" || word == "amount" || word == "yield";
            }
            return false;
        }

        static List<GearDef> Match(List<GearDef> pool, string q)
        {
            if (q == "") return new List<GearDef>();
            var exact = pool.Where(g => ProjectsPage.Heading(g).ToLowerInvariant() == q || g.Name.ToLowerInvariant() == q || g.Id == q).ToList();
            if (exact.Count > 0) return exact;
            var starts = pool.Where(g => ProjectsPage.Heading(g).ToLowerInvariant().StartsWith(q) || g.Name.ToLowerInvariant().StartsWith(q)).ToList();
            if (starts.Count > 0) return starts;
            return pool.Where(g => ProjectsPage.Heading(g).ToLowerInvariant().Contains(q) || g.Name.ToLowerInvariant().Contains(q)).ToList();
        }

        /// <summary>The page for "crd pick [name]".</summary>
        internal static string Text(string query)
        {
            query = (query ?? "").Trim();
            var q = query.ToLowerInvariant();
            var robots = Store.S.Robots;
            var benches = Changeable();
            if (q == "") return Overview(benches);
            TestLog.Log("TERMINAL", $"pick=\"{q}\" benches={benches.Count}");
            if (!CanManage) return "Only the host can change research projects.\n(The host's AnyoneCanUse setting is off.)";
            if (benches.Count == 0) return NoBench();

            // a bench's name at the end ("crd pick shovel ems-806")
            var onlyBench = benches;
            foreach (var i in benches.OrderByDescending(i => robots[i].Name?.Length ?? 0))
            {
                var rn = (robots[i].Name ?? "").ToLowerInvariant();
                if (rn != "" && q.EndsWith(" " + rn)) { onlyBench = new List<int> { i }; q = q.Substring(0, q.Length - rn.Length).Trim(); break; }
            }

            // the projects that may be named: those CRD PROJECTS shows, and whatever the scrap on a bench feeds
            var v = ProjectsPage.Look();
            var pool = v.Visible.Concat(benches.SelectMany(i => KeyResearch.FedBy(robots[i].Current.InputItem)))
                .Where(g => g.Id != "robot").Distinct().ToList();
            string stat = null;
            var found = Match(pool, q);
            int sp = q.LastIndexOf(' ');
            if (sp > 0 && found.All(g => ProjectsPage.Heading(g).ToLowerInvariant() != q && g.Name.ToLowerInvariant() != q))
            {
                // a stat at the end ("crd pick shovel speed")
                var named = Match(pool, q.Substring(0, sp).Trim());
                var word = q.Substring(sp + 1);
                if (named.Count > 0 && named.Any(g => ProjectsPage.Tracks(g).Concat(new[] { TrackId.Unlock }).Any(t => StatMatches(g, t, word))))
                { found = named; stat = word; q = q.Substring(0, sp).Trim(); }
            }
            if (found.Count == 0) return $"No research project matches \"{query}\".\n\nCRD PROJECTS NOW lists what your scrap can\nresearch now.";

            var opts = onlyBench.SelectMany(i => Runner.Options(robots[i].Current.InputItem).Select(o => (bench: i, o))).Where(x => found.Contains(x.o.g)).ToList();
            if (opts.Count == 0) return WhyNot(found, onlyBench);
            if (stat != null)
            {
                var withStat = opts.Where(x => StatMatches(x.o.g, x.o.track, stat)).ToList();
                if (withStat.Count == 0)
                {
                    var g0 = opts[0].o.g;
                    return $"{ProjectsPage.Heading(g0)} can't research {stat.ToUpperInvariant()} now.\nIt can: "
                        + string.Join(", ", opts.Where(x => x.o.g == g0).Select(x => StatWord(g0, x.o.track).ToUpperInvariant()).Distinct()) + ".";
                }
                opts = withStat;
            }

            var gears = opts.Select(x => x.o.g).Distinct().ToList();
            if (gears.Count > 1)
            {
                var exact = gears.Where(g => ProjectsPage.Heading(g).ToLowerInvariant() == q || g.Name.ToLowerInvariant() == q).ToList();
                if (exact.Count != 1)
                    return "Which one?\n\n" + string.Join("\n", gears.Select(g => "* " + g.Name.ToUpperInvariant())) + "\n\nType CRD PICK and more of its name.";
                opts = opts.Where(x => x.o.g == exact[0]).ToList();
            }
            var g1 = opts[0].o.g;

            var onIt = opts.Select(x => x.bench).Distinct().ToList();
            if (onIt.Count > 1)
            {
                var notYet = onIt.Where(i => robots[i].Current.GearId != g1.Id).ToList();
                if (notYet.Count != 1)
                    return "Which bench?\n\n" + string.Join("\n", onIt.Select(i => $"* {robots[i].Name} ({robots[i].Current.InputItem})"))
                        + $"\n\nType CRD PICK {ProjectsPage.Heading(g1)} <bench name>.";
                onIt = notYet;
            }
            int r = onIt[0];
            var robot = robots[r];
            var cur = robot.Current;
            var mine = opts.Where(x => x.bench == r).Select(x => x.o).ToList();
            var pick = mine[0];
            if (stat == null && cur.GearId == g1.Id || pick.g.Id == cur.GearId && pick.track == cur.Track)
            {
                var others = Runner.Options(cur.InputItem).Where(o => o.g.Id == g1.Id && o.track != cur.Track).ToList();
                return $"{robot.Name} already researches {g1.Name} ({Research.TrackName(cur.Track)})."
                    + (others.Count > 0 ? "\n\nFor another stat:\n" + string.Join("\n", others.Select(o => $">CRD PICK {ProjectsPage.Heading(g1)} {StatWord(g1, o.track).ToUpperInvariant()}")) : "");
            }
            Net.Send(new Request { Type = "retarget", Robot = r, GearId = pick.g.Id, Track = pick.track });
            TestLog.Log("RESEARCH", $"pick robot={r} item=\"{cur.InputItem}\" to={pick.g.Id}/{pick.track}");
            var explain = Research.Explain(pick.g, pick.track);
            return $"{robot.Name} will research {pick.g.Name} ({Research.TrackName(pick.track)})."
                + (explain != "" ? "\n" + explain : "")
                + $"\n\nThe {cur.InputItem} on its bench goes to this\nproject. It can change until you leave the Company.";
        }

        /// <summary>CRD PICK alone: each bench whose project can change, and what it could change to.</summary>
        static string Overview(List<int> benches)
        {
            var robots = Store.S.Robots;
            var sb = new StringBuilder("COMPANY R&D: PICK A PROJECT\n\n");
            if (benches.Count == 0) return sb + NoBench();
            foreach (var i in benches)
            {
                var cur = robots[i].Current;
                var g = Catalog.Get(cur.GearId);
                sb.AppendLine($"{robots[i].Name}: {cur.InputItem}");
                sb.AppendLine($"  now: {(g != null ? ProjectsPage.Heading(g) + " " + StatWord(g, cur.Track).ToUpperInvariant() : cur.GearId)}");
                var can = Runner.Options(cur.InputItem).Select(o => o.g).Where(x => x.Id != "robot").Distinct().Select(ProjectsPage.Heading).Distinct().ToList();
                if (can.Count > 0) sb.AppendLine(ProjectsPage.Wrap("  can be: " + string.Join(", ", can)));
                sb.AppendLine();
            }
            if (!CanManage) sb.AppendLine("Only the host can change them (AnyoneCanUse is off).\n");
            sb.AppendLine(">CRD PICK <name>        e.g. CRD PICK SHOVEL");
            sb.AppendLine(">CRD PICK <name> <stat> e.g. CRD PICK SHOVEL SPEED");
            sb.AppendLine("Changes until you leave the Company today.");
            return sb.ToString().TrimEnd();
        }

        static string NoBench()
        {
            var robots = Store.S.Robots;
            var sb = new StringBuilder("No bench has a project that can change now.\n\n");
            sb.AppendLine("A project can change only on the day its scrap");
            sb.AppendLine("goes on a bench, until you leave the Company");
            sb.AppendLine("(the same as [R] at the bench). Put scrap on a");
            sb.AppendLine("bench with [E], then CRD PICK <name>.");
            var locked = robots.Where(rb => rb.Current != null && !rb.Current.Done && !rb.Current.CancelAllowed).ToList();
            if (locked.Count > 0) sb.AppendLine();
            foreach (var rb in locked) sb.AppendLine($"{rb.Name}: {Catalog.Get(rb.Current.GearId)?.Name ?? rb.Current.GearId} is locked in.");
            return sb.ToString().TrimEnd();
        }

        /// <summary>Why none of these projects can be picked for the scrap on these benches.</summary>
        static string WhyNot(List<GearDef> found, List<int> benches)
        {
            var robots = Store.S.Robots;
            var g = found[0];
            var name = ProjectsPage.Heading(g);
            if (benches.Any(i => KeyResearch.Feeds(g, robots[i].Current.InputItem)))
            {
                if (!ProjectsPage.RequirementOk(g)) return $"{name} needs {Catalog.Get(g.Requires)?.Name ?? g.Requires} first.";
                return $"{name} can't be researched any further now\n(at its limit, or turned off).";
            }
            var sb = new StringBuilder();
            sb.AppendLine($"The scrap on the bench{(benches.Count == 1 ? "" : "es")} can't research {name}:\n");
            foreach (var i in benches) sb.AppendLine($"* {robots[i].Name}: {robots[i].Current.InputItem}");
            var can = benches.SelectMany(i => Runner.Options(robots[i].Current.InputItem)).Select(o => o.g).Where(x => x.Id != "robot")
                .Select(ProjectsPage.Heading).Distinct().ToList();
            if (can.Count > 0) sb.AppendLine("\n" + ProjectsPage.Wrap("It can research: " + string.Join(", ", can) + "."));
            sb.AppendLine("\nCRD PROJECTS " + name + " shows the scrap it needs.");
            return sb.ToString().TrimEnd();
        }
    }
}
