using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CompanyRnD
{
    /// <summary>CRD PROJECTS: every research project, in three sections by what it improves (offense,
    /// defense, gear), a heading per item, and under it a table of which scrap improves which of its stats. Her words:
    /// "you could go offense > shovel > damage column, and in the damage column it'll show you what you need
    /// to find to improve the damage of the shovel. And this table needs to be built dynamically off of actual scrap
    /// (including modded)". The rows come from the game's item list as loaded (modded scrap included) and the same matching
    /// the bench uses (Catalog.GearFedBy: names, tags, closest match, the even spread), so the page and the bench agree.
    /// Any scrap that feeds a project can research any of its stats, so a row's marks differ only where a stat is capped,
    /// turned off, or (for gear not unlocked yet) waits for the unlock.
    /// Spoilers (her words: "Rnd projects should follow spoilers"): the same rule as CRD ITEMS, the bench and the
    /// codex. With the player's own [Interface] Spoilers on, it lists every scrap and every project. Off (the default), a
    /// scrap is named only once the crew has held it at a bench (the save's SeenItems: the host's, sent to every player),
    /// and a project only once such scrap feeds it or it has been researched; the rest show as ??? with how many more there
    /// are to discover. Spoilers is each player's own setting (it isn't one of the host's rules), as on the other pages.</summary>
    internal static class ProjectsPage
    {
        internal const string Offense = "offense", Defense = "defense", Gear = "gear";
        static readonly string[] Order = { Offense, Defense, Gear };

        /// <summary>Sections other mods chose for their projects (Api.SetSection).</summary>
        internal static readonly Dictionary<string, string> Chosen = new Dictionary<string, string>();

        // Company R&D's own projects. Defense = keeps you alive or holds monsters off without hurting them; offense = hurts
        // or kills; gear = neither (her examples: TZP-Inhalant, walkie-talkie, flashlight).
        static readonly HashSet<string> offense = new HashSet<string>
            { "v_shovel", "v_knife", "v_shotgun", "hammer", "mine", "frag", "shotgun", "smg", "arc", "shrink", "freeze" };
        static readonly HashSet<string> defense = new HashSet<string>
            { "plating", "featherfall", "hushed", "lowprofile", "floatvest", "jammer", "scare", "cloak", "sporebomb", "slimetrap",
              "stasis", "decoy", "v_stun", "v_zap", SafeTraps.MineId, SafeTraps.TurretId, SafeTraps.SpikeId };

        /// <summary>Which section a project goes in.</summary>
        internal static string SectionOf(GearDef g)
        {
            if (Chosen.TryGetValue(g.Id, out var s)) return s;
            if (offense.Contains(g.Id) || WeaponResearch.All.Any(w => w.Id == g.Id)) return Offense;
            if (defense.Contains(g.Id) || SafeTraps.ModdedIds.Contains(g.Id)) return Defense;
            if (!OtherMods.Foreign.Contains(g.Id)) return Gear;
            // another mod's project that didn't say: a guess from its words (defense first: "less damage taken" is defense)
            var text = " " + (g.Name + " " + g.Effect).ToLowerInvariant() + " ";
            string[] def = { "armor", "armour", "protect", "health", "damage taken", "less damage", "ward", "shield", "resist", "survive", "stun", "safe", "heal" };
            string[] off = { "damage", "weapon", "attack", "kill", "gun", "shoot", "sword", "knife", "punch", "strike", " hit" };
            if (def.Any(text.Contains)) return Defense;
            if (off.Any(text.Contains)) return Offense;
            return Gear;
        }

        /// <summary>The heading: the vanilla item's own name for its upgrades, else the project's name.</summary>
        internal static string Heading(GearDef g) => (g.Vanilla ?? g.Name).ToUpperInvariant();

        /// <summary>The column title for a stat (six letters at most, so five columns fit the terminal).</summary>
        internal static string Label(GearDef g, string track)
        {
            switch (track)
            {
                case TrackId.Unlock: return "UNLOCK";
                case TrackId.Yield: return "PRICE";
                case TrackId.Duration:
                    if (g.Id == "v_shotgun") return "SHELLS";
                    return g.Vanilla == null && g.Look != null && g.Battery <= 0 ? "USES" : "LASTS";
                case TrackId.Cooldown:
                    return g.Battery > 0 ? "SHOTS" : "SPEED";
                case TrackId.Effect:
                    switch (g.Id)
                    {
                        case "v_flashlight": case "v_proflashlight": case "headlamp": return "LIGHT";
                        case "v_walkie": case "lidar": case "jar": case "hook": return "RANGE";
                        case "v_jetpack": return "THRUST";
                        case "v_stun": case "scare": return "STUN";
                        case "v_zap": return "LOCKON";
                        case "plating": return "ARMOR";
                    }
                    return SectionOf(g) == Offense ? "DAMAGE" : "POWER";
            }
            return track.ToUpperInvariant();
        }

        /// <summary>The stats a project has at all (its own tracks that are on, and can ever go up).</summary>
        internal static List<string> Tracks(GearDef g)
        {
            var list = new List<string>();
            var p = Store.S.Gear.TryGetValue(g.Id, out var have) && have != null ? have : new GearProgress();
            if (g.Vanilla == null && !p.Unlocked) list.Add(TrackId.Unlock);
            foreach (var t in Catalog.AllTracks(g))
                if (t != TrackId.Repair && Catalog.Has(g, t) && !(t == TrackId.Effect && g.MaxEffect == 1)) list.Add(t);
            return list;
        }

        /// <summary>Capped now: no more research on it (unlocked gear only; locked gear can't be capped yet).</summary>
        static bool Capped(GearDef g, string track, bool unlocked) =>
            track != TrackId.Unlock && (unlocked || g.Vanilla != null) && !Research.CanResearch(g, track) && RequirementOk(g);

        internal static bool RequirementOk(GearDef g)
        {
            var need = g.Requires;
            while (need != null && !Rules.On(need)) need = Catalog.Get(need)?.Requires;
            if (need == null) return true;
            var p = Store.S.Gear.TryGetValue(need, out var have) && have != null ? have : new GearProgress();
            if (Catalog.Get(need)?.Vanilla == null) return p.Unlocked;
            return p.EffectLevel > 1 || p.DurationLevel > 0 || p.CooldownLevel > 0 || p.YieldLevel > 0;
        }

        /// <summary>Every item that can be researched, as loaded: all scrap (modded too), and other items a project names
        /// (the vanilla gear itself, the shotgun...). Not players' bodies, not our own gear.</summary>
        static Dictionary<string, List<string>> FedBy()
        {
            var names = new List<string>(ScrapMatch.All());
            var listed = new HashSet<string>(Catalog.Active.SelectMany(g => g.Items).Select(Catalog.Norm));
            foreach (var i in StartOfRound.Instance?.allItemsList?.itemsList ?? new List<Item>())
                if (i != null && !i.isScrap && !string.IsNullOrEmpty(i.itemName) && listed.Contains(Catalog.Norm(i.itemName))) names.Add(i.itemName);
            var byGear = new Dictionary<string, List<string>>();
            foreach (var name in names.GroupBy(Catalog.Norm).Select(x => x.First()))
                foreach (var g in Catalog.GearFedBy(name))
                {
                    if (!byGear.TryGetValue(g.Id, out var l)) byGear[g.Id] = l = new List<string>();
                    l.Add(name);
                }
            foreach (var l in byGear.Values) l.Sort(StringComparer.OrdinalIgnoreCase);
            return byGear;
        }

        static bool Spoil => Plugin.Config2?.Spoilers?.Value ?? false;

        /// <summary>A scrap the crew has held at a bench (CRD ITEMS' rule).</summary>
        static bool Seen(string item) => Store.S.SeenItems.Any(x => Catalog.Norm(x) == Catalog.Norm(item));

        /// <summary>Projects the player may see with Spoilers off: fed by scrap the crew has held at a bench, or researched
        /// at all (unlocked, or any level of a vanilla item's upgrade). Null = every project (Spoilers on).</summary>
        static HashSet<string> KnownIds()
        {
            if (Spoil) return null;
            var ids = new HashSet<string>(Store.S.SeenItems.SelectMany(Catalog.GearFedBy).Select(g => g.Id));
            foreach (var kv in Store.S.Gear)
            {
                var p = kv.Value;
                if (p != null && (p.Unlocked || p.EffectLevel > 1 || p.DurationLevel > 0 || p.CooldownLevel > 0 || p.YieldLevel > 0)) ids.Add(kv.Key);
            }
            return ids;
        }

        static string MoreProjects(int n) => $"??? {n} more project{(n == 1 ? "" : "s")} to discover.";

        const int Width = 48; // characters a terminal line holds, with a little to spare

        // ---------------- a short first screen, paged lists, NOW, and CRD PICK ----------------
        // The owner (play night): "We DEFINITELY need a better way of viewing / controlling all the research
        // project options, cause I think in this modpack we now have like 100 and it's very overwhelming." So: the first
        // screen is only the three sections with counts; a section is a paged list, one line per project; NOW lists only what
        // the crew's scrap can research now; and CRD PICK (ProjectPick.cs) changes a bench's project from the terminal. The
        // per-item scrap tables stay at CRD PROJECTS <name>.

        internal const int PageSize = 12; // project lines per page

        /// <summary>What every page of this call needs, worked out once.</summary>
        internal class View
        {
            public List<GearDef> Everything, Visible;
            public HashSet<string> Known;                 // null = Spoilers on
            public Dictionary<string, int> HiddenIn;      // section -> projects not discovered yet
            public HashSet<string> NowIds, ActiveIds;
        }

        internal static View Look()
        {
            var v = new View { Everything = Catalog.Active.Where(g => g.Id != "robot").ToList(), Known = KnownIds() };
            v.Visible = v.Known == null ? v.Everything : v.Everything.Where(g => v.Known.Contains(g.Id)).ToList();
            v.HiddenIn = v.Everything.Except(v.Visible).GroupBy(SectionOf).ToDictionary(x => x.Key, x => x.Count());
            v.NowIds = new HashSet<string>(AvailableScrap().SelectMany(n => Runner.Options(n)).Select(o => o.g.Id));
            v.ActiveIds = new HashSet<string>(Store.S.Robots.Where(r => r.Current != null && !r.Current.Done).Select(r => r.Current.GearId));
            return v;
        }

        /// <summary>The scrap the crew can put on a bench now, the way the bench counts it (Runner.Researchable): everything in
        /// the ship, in someone's hands or pockets, and the scrap on a bench whose project can still change today.</summary>
        internal static List<string> AvailableScrap()
        {
            var names = new List<string>();
            foreach (var o in UnityEngine.Object.FindObjectsOfType<GrabbableObject>())
                if (o != null && o.itemProperties != null && !o.deactivated && (o.isInShipRoom || o.isInElevator || o.isHeld || o.isPocketed) && Runner.Researchable(o))
                    names.Add(o.itemProperties.itemName);
            foreach (var r in Store.S.Robots)
                if (r.Current != null && !r.Current.Done && r.Current.CancelAllowed) names.Add(r.Current.InputItem);
            return names.Where(n => !string.IsNullOrEmpty(n)).GroupBy(Catalog.Norm).Select(x => x.First()).ToList();
        }

        /// <summary>The name to type for a project (CRD PROJECTS NAME, CRD PICK NAME).</summary>
        internal static string NameOf(GearDef g) => Heading(g);

        /// <summary>A project's level and its most: the effect level (vanilla items: upgrades above the base), "-" if it has
        /// no top.</summary>
        internal static string Level(GearDef g)
        {
            var p = Store.S.Gear.TryGetValue(g.Id, out var have) && have != null ? have : new GearProgress();
            int level = g.Vanilla != null ? p.EffectLevel - 1 : p.Unlocked ? p.EffectLevel : 0;
            int top = -1;
            if (g.MaxEffect > 0)
                for (int l = 1; l <= 100; l++) if (Rules.Effect(g.Id, l) >= g.MaxEffect) { top = g.Vanilla != null ? l - 1 : l; break; }
            return $"{level}/{(top >= 0 ? top.ToString() : "-")}";
        }

        static string Abbrev(string section) => section == Offense ? "OFF" : section == Defense ? "DEF" : "GEAR";

        /// <summary>The page for "crd projects [offense|defense|gear|now [page]|name]".</summary>
        internal static string Text(string query)
        {
            query = (query ?? "").Trim();
            string q = query.ToLowerInvariant();
            // "offense 2", "now 3": a page number after a section or NOW
            int page = 1;
            var words = q.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 2 && int.TryParse(words[1], out var n) && (Order.Contains(words[0]) || words[0] == "offence" || words[0] == "now"))
            { page = n; q = words[0]; }
            if (q == "offence") q = Offense;
            var v = Look();
            if (q == "") return Overview(v);
            if (Order.Contains(q)) return ListPage(v, q, page);
            if (q == "now") return ListPage(v, null, page);
            return ItemPages(v, query, q);
        }

        /// <summary>CRD PROJECTS: the three sections, each with how many projects and how many can be researched now.</summary>
        static string Overview(View v)
        {
            var sb = new StringBuilder();
            bool hide = v.Known != null;
            sb.AppendLine("COMPANY R&D: PROJECTS\n");
            sb.AppendLine("SECTION   PROJECTS  RESEARCH NOW" + (hide ? "   ???" : ""));
            foreach (var s in Order)
            {
                var list = v.Visible.Where(g => SectionOf(g) == s).ToList();
                int now = list.Count(g => v.NowIds.Contains(g.Id));
                int hidden = v.HiddenIn.TryGetValue(s, out var h) ? h : 0;
                sb.AppendLine(s.ToUpperInvariant().PadRight(10) + list.Count.ToString().PadLeft(8) + now.ToString().PadLeft(14) + (hide ? hidden.ToString().PadLeft(6) : ""));
            }
            sb.AppendLine("\nRESEARCH NOW = scrap in the ship, in hand, or on");
            sb.AppendLine("a bench today can research it.");
            if (hide) sb.AppendLine("??? = not discovered yet (Spoilers are off).");
            sb.AppendLine("\n>CRD PROJECTS OFFENSE (or DEFENSE, GEAR)");
            sb.AppendLine(">CRD PROJECTS NOW    only what you can research");
            sb.AppendLine(">CRD PROJECTS <name> its scrap and stats");
            sb.AppendLine(">CRD PICK <name>     change a bench's project");
            return sb.ToString().TrimEnd();
        }

        const int NameCol = 27;

        /// <summary>One section, or (section null) every project the crew's scrap can research now, a page at a time.</summary>
        static string ListPage(View v, string section, int page)
        {
            var list = (section == null ? v.Visible.Where(g => v.NowIds.Contains(g.Id)) : v.Visible.Where(g => SectionOf(g) == section))
                .OrderBy(g => section == null ? Array.IndexOf(Order, SectionOf(g)) : 0).ThenBy(Heading, StringComparer.Ordinal).ToList();
            string cmd = section == null ? "NOW" : section.ToUpperInvariant();
            int pages = Math.Max(1, (list.Count + PageSize - 1) / PageSize);
            page = Math.Max(1, Math.Min(page, pages));
            var sb = new StringBuilder();
            sb.AppendLine($"COMPANY R&D: {(section == null ? "RESEARCH NOW" : cmd)}" + (pages > 1 ? $" (PAGE {page}/{pages})" : "") + "\n");
            int hidden = section == null ? 0 : v.HiddenIn.TryGetValue(section, out var h) ? h : 0;
            if (list.Count == 0)
            {
                sb.AppendLine(section == null ? "Nothing your scrap can research right now.\nBring scrap into the ship, or hold it."
                    : hidden > 0 ? "Nothing discovered here yet." : "No projects in this section.");
            }
            else
            {
                sb.AppendLine("NAME TO TYPE".PadRight(NameCol) + "LEVEL  " + (section == null ? "PART" : "NOW"));
                foreach (var g in list.Skip((page - 1) * PageSize).Take(PageSize))
                {
                    var name = Heading(g);
                    var rest = Level(g).PadRight(7) + (section == null ? Abbrev(SectionOf(g)) : v.NowIds.Contains(g.Id) ? "NOW" : "-").PadRight(5)
                        + (v.ActiveIds.Contains(g.Id) ? "ACTIVE" : "");
                    if (name.Length < NameCol) sb.AppendLine(name.PadRight(NameCol) + rest.TrimEnd());
                    else { sb.AppendLine(name); sb.AppendLine(new string(' ', NameCol) + rest.TrimEnd()); }
                }
            }
            if (hidden > 0 && page == pages) sb.AppendLine(MoreProjects(hidden));
            sb.AppendLine();
            if (list.Count > 0)
                sb.AppendLine(section == null ? "PART = OFF(ense), DEF(ense) or GEAR. ACTIVE = a"
                    : "NOW = your scrap can research it. ACTIVE = a");
            if (list.Count > 0) sb.AppendLine("robot is researching it.");
            if (pages > 1) sb.AppendLine(page < pages ? $">CRD PROJECTS {cmd} {page + 1}   next page ({page + 1}/{pages})" : $">CRD PROJECTS {cmd} 1   back to the first page");
            sb.AppendLine(">CRD PROJECTS <name>   its scrap and stats");
            sb.AppendLine(">CRD PICK <name>   make it a bench's project");
            return sb.ToString().TrimEnd();
        }

        /// <summary>CRD PROJECTS NAME: the table of scrap x stats for each project that matches (as in 0.18).</summary>
        static string ItemPages(View v, string query, string q)
        {
            var all = v.Visible;
            var only = all.Where(g => Heading(g).ToLowerInvariant().StartsWith(q) || g.Name.ToLowerInvariant().StartsWith(q) || g.Id == q).ToList();
            if (only.Count == 0) only = all.Where(g => Heading(g).ToLowerInvariant().Contains(q) || g.Name.ToLowerInvariant().Contains(q)).ToList();
            if (only.Count == 0) return $"No research project matches \"{query}\".\n\nType CRD PROJECTS for the list.";
            var sb = new StringBuilder();
            sb.AppendLine("COMPANY R&D: PROJECTS\n");
            var fed = FedBy();
            var body = new StringBuilder();
            foreach (var section in Order)
            {
                var list = only.Where(g => SectionOf(g) == section).OrderBy(Heading, StringComparer.Ordinal).ToList();
                if (list.Count == 0) continue;
                body.AppendLine($"== {section.ToUpperInvariant()} ==\n");
                foreach (var g in list) Item(body, g, fed.TryGetValue(g.Id, out var l) ? l : new List<string>(), v.Known);
            }
            // The terminal's text can only draw so many letters (Unity's 65,000-vertex limit, about 16,000 letters; spaces
            // don't count). Many matches can pass that: then the page lists the names instead.
            if (Letters(body) > MaxLetters && only.Count != 1)
            {
                sb.AppendLine($"{only.Count} projects match. Type more of the name:\n");
                sb.AppendLine(Wrap(string.Join(", ", only.Select(Heading).Distinct().OrderBy(x => x, StringComparer.Ordinal))));
                return sb.ToString().TrimEnd();
            }
            sb.Append(body);
            sb.AppendLine("X = that scrap improves that stat.");
            sb.AppendLine(">CRD PICK <name>   make it a bench's project");
            return sb.ToString().TrimEnd();
        }

        const int MaxLetters = 12000;
        static int Letters(StringBuilder sb) { int n = 0; for (int i = 0; i < sb.Length; i++) if (!char.IsWhiteSpace(sb[i])) n++; return n; }

        internal static string Wrap(string text)
        {
            var lines = new List<string>(); var line = "";
            foreach (var w in text.Split(' '))
            {
                if (line.Length > 0 && line.Length + 1 + w.Length > Width) { lines.Add(line); line = w; }
                else line = line.Length == 0 ? w : line + " " + w;
            }
            if (line.Length > 0) lines.Add(line);
            return string.Join("\n", lines);
        }

        static void Item(StringBuilder sb, GearDef g, List<string> scrap, HashSet<string> known)
        {
            sb.AppendLine(Heading(g));
            var p = Store.S.Gear.TryGetValue(g.Id, out var have) && have != null ? have : new GearProgress();
            bool unlocked = g.Vanilla != null || p.Unlocked;
            if (!RequirementOk(g))
                sb.AppendLine($"Needs {(known == null || known.Contains(g.Requires) ? Catalog.Get(g.Requires)?.Name ?? g.Requires : "???")} first.");
            var tracks = Tracks(g);
            var capped = tracks.Where(t => Capped(g, t, unlocked)).ToList();
            var open = tracks.Except(capped).ToList();
            if (capped.Count > 0) sb.AppendLine("At its limit: " + string.Join(", ", capped.Select(t => Label(g, t))) + ".");
            if (open.Count == 0) { sb.AppendLine(tracks.Count == 0 ? "Nothing to research." : "Fully researched."); sb.AppendLine(); return; }
            if (scrap.Count == 0) { sb.AppendLine("No scrap in this game researches it."); sb.AppendLine(); return; }
            // Spoilers off: scrap nobody has held at a bench yet is only counted
            int unseen = 0;
            if (known != null) { int all = scrap.Count; scrap = scrap.Where(Seen).ToList(); unseen = all - scrap.Count; }
            string more = $"??? {unseen} more scrap to discover.";
            if (scrap.Count == 0) { sb.AppendLine(more); sb.AppendLine(); return; }

            const int col = 7;
            int nameWidth = Math.Max(14, Width - col * open.Count);
            sb.Append("SCRAP".PadRight(nameWidth));
            foreach (var t in open) sb.Append(" " + Label(g, t).PadRight(col - 1));
            sb.AppendLine();
            foreach (var s in scrap)
            {
                var name = s.Length > nameWidth - 1 ? s.Substring(0, nameWidth - 2) + "." : s;
                sb.Append(name.PadRight(nameWidth));
                // before the unlock, the other stats need the unlock first: shown, but not marked
                foreach (var t in open)
                {
                    int at = 1 + (Label(g, t).Length - 1) / 2; // under the middle of its title
                    sb.Append(new string(' ', at) + (t == TrackId.Unlock || unlocked ? "X" : ".") + new string(' ', col - at - 1));
                }
                sb.AppendLine();
            }
            if (unseen > 0) sb.AppendLine(more);
            if (!unlocked && open.Count > 1) sb.AppendLine(". = after the unlock.");
            sb.AppendLine();
        }
    }
}
