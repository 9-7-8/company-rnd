using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CompanyRnD
{
    /// <summary>RND PROJECTS (queue item 20): every research project, in three sections by what it improves (offense,
    /// defense, gear), a heading per item, and under it a table of which scrap improves which of its stats. Her words
    /// (2026-12-12): "you could go offense > shovel > damage column, and in the damage column it'll show you what you need
    /// to find to improve the damage of the shovel. And this table needs to be built dynamically off of actual scrap
    /// (including modded)". The rows come from the game's item list as loaded (modded scrap included) and the same matching
    /// the bench uses (Catalog.GearFedBy: names, tags, closest match, the even spread), so the page and the bench agree.
    /// Any scrap that feeds a project can research any of its stats, so a row's marks differ only where a stat is capped,
    /// turned off, or (for gear not unlocked yet) waits for the unlock.
    /// Spoilers (0.18.1, her words: "Rnd projects should follow spoilers"): the same rule as RND ITEMS, the bench and the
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
        static string Heading(GearDef g) => (g.Vanilla ?? g.Name).ToUpperInvariant();

        /// <summary>The column title for a stat (six letters at most, so five columns fit the terminal).</summary>
        static string Label(GearDef g, string track)
        {
            switch (track)
            {
                case "unlock": return "UNLOCK";
                case "yield": return "AMOUNT";
                case "duration":
                    if (g.Id == "v_shotgun") return "SHELLS";
                    return g.Vanilla == null && g.Look != null && g.Battery <= 0 ? "USES" : "LASTS";
                case "cooldown":
                    return g.Battery > 0 ? "SHOTS" : "SPEED";
                case "effect":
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
        static List<string> Tracks(GearDef g)
        {
            var list = new List<string>();
            var p = Store.S.Gear.TryGetValue(g.Id, out var have) && have != null ? have : new GearProgress();
            if (g.Vanilla == null && !p.Unlocked) list.Add("unlock");
            foreach (var t in Catalog.AllTracks(g))
                if (t != "repair" && Catalog.Has(g, t) && !(t == "effect" && g.MaxEffect == 1)) list.Add(t);
            return list;
        }

        /// <summary>Capped now: no more research on it (unlocked gear only; locked gear can't be capped yet).</summary>
        static bool Capped(GearDef g, string track, bool unlocked) =>
            track != "unlock" && (unlocked || g.Vanilla != null) && !Research.CanResearch(g, track) && RequirementOk(g);

        static bool RequirementOk(GearDef g)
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

        /// <summary>A scrap the crew has held at a bench (RND ITEMS' rule).</summary>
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

        /// <summary>The page for "rnd projects [offense|defense|gear|name]".</summary>
        internal static string Text(string query)
        {
            query = (query ?? "").Trim();
            var everything = Catalog.Active.Where(g => g.Id != "robot").ToList();
            var known = KnownIds();
            // with Spoilers off, projects not found yet are only counted (and can't be looked up by name)
            var all = known == null ? everything : everything.Where(g => known.Contains(g.Id)).ToList();
            var hiddenIn = everything.Except(all).GroupBy(SectionOf).ToDictionary(x => x.Key, x => x.Count());
            var sb = new StringBuilder();
            List<string> sections = Order.ToList();
            List<GearDef> only = null;
            string q = query.ToLowerInvariant();
            if (q == "") { }
            else if (q == "offence") sections = new List<string> { Offense };
            else if (Order.Contains(q)) sections = new List<string> { q };
            else
            {
                only = all.Where(g => Heading(g).ToLowerInvariant().StartsWith(q) || g.Name.ToLowerInvariant().StartsWith(q) || g.Id == q).ToList();
                if (only.Count == 0) only = all.Where(g => Heading(g).ToLowerInvariant().Contains(q) || g.Name.ToLowerInvariant().Contains(q)).ToList();
                if (only.Count == 0) return $"No research project matches \"{query}\".\n\nType RND PROJECTS for the list.";
            }

            int Hidden(string section) => only == null && hiddenIn.TryGetValue(section, out var n) ? n : 0;
            sb.AppendLine("COMPANY R&D: PROJECTS\n");
            if (only == null && q == "")
            {
                sb.AppendLine("What each project improves, and the scrap that");
                sb.AppendLine("researches it. X = that scrap improves that stat.");
                sb.AppendLine("Type RND PROJECTS OFFENSE, DEFENSE or GEAR for one");
                sb.AppendLine("section, or RND PROJECTS <name> for one item.\n");
                if (known != null)
                {
                    sb.AppendLine("Spoilers are off: only scrap your crew has held");
                    sb.AppendLine("at a bench is named. The rest shows as ???.\n");
                }
            }
            var fed = FedBy();
            var body = new StringBuilder();
            foreach (var section in sections)
            {
                var list = (only ?? all).Where(g => SectionOf(g) == section).OrderBy(Heading, StringComparer.Ordinal).ToList();
                int hidden = Hidden(section);
                if (list.Count == 0 && hidden == 0) continue;
                body.AppendLine($"== {section.ToUpperInvariant()} ==\n");
                foreach (var g in list) Item(body, g, fed.TryGetValue(g.Id, out var l) ? l : new List<string>(), known);
                if (hidden > 0) body.AppendLine(MoreProjects(hidden) + "\n");
            }
            // The terminal's text can only draw so many letters (Unity's 65,000-vertex limit, about 16,000 letters; spaces
            // don't count). A big modpack's whole list can pass that: then the page lists the headings instead.
            if (Letters(body) > MaxLetters && only?.Count != 1)
            {
                sb.AppendLine("Too much to show at once here. One section or one");
                sb.AppendLine("item at a time:\n");
                foreach (var section in sections)
                {
                    var names = (only ?? all).Where(g => SectionOf(g) == section).Select(Heading).OrderBy(x => x, StringComparer.Ordinal).ToList();
                    int hidden = Hidden(section);
                    if (names.Count == 0 && hidden == 0) continue;
                    sb.AppendLine($">RND PROJECTS {section.ToUpperInvariant()}");
                    if (names.Count > 0) sb.AppendLine(Wrap(string.Join(", ", names)));
                    if (hidden > 0) sb.AppendLine(MoreProjects(hidden));
                    sb.AppendLine();
                }
                sb.AppendLine("Or RND PROJECTS <name>, e.g. RND PROJECTS SHOVEL.");
                return sb.ToString().TrimEnd();
            }
            sb.Append(body);
            return sb.ToString().TrimEnd();
        }

        const int MaxLetters = 12000;
        static int Letters(StringBuilder sb) { int n = 0; for (int i = 0; i < sb.Length; i++) if (!char.IsWhiteSpace(sb[i])) n++; return n; }

        static string Wrap(string text)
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
                    sb.Append(new string(' ', at) + (t == "unlock" || unlocked ? "X" : ".") + new string(' ', col - at - 1));
                }
                sb.AppendLine();
            }
            if (unseen > 0) sb.AppendLine(more);
            if (!unlocked && open.Count > 1) sb.AppendLine(". = after the unlock.");
            sb.AppendLine();
        }
    }
}
