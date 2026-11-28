using System.Linq;
using System.Text;
using HarmonyLib;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Read-only Company R&D pages on the ship terminal, listed under HELP:
    /// RND (the list), RND STATUS, RND UNLOCKED, RND ITEMS. Starting research still happens at the bench.</summary>
    [HarmonyPatch(typeof(Terminal))]
    internal static class TerminalCommands
    {
        [HarmonyPostfix, HarmonyPatch("Start")]
        static void AddToHelp(Terminal __instance)
        {
            var help = __instance.terminalNodes?.allKeywords?.FirstOrDefault(k => k != null && k.word == "help")?.specialKeywordResult;
            if (help == null || help.displayText.Contains(">RND")) return;
            const string line = ">RND\nCompany R&D: robots, research and what scrap is for.\n\n";
            int at = help.displayText.IndexOf("[numberOfItemsOnRoute]");
            help.displayText = at >= 0 ? help.displayText.Insert(at, line) : help.displayText.TrimEnd('\n') + "\n\n" + line;
        }

        [HarmonyPrefix, HarmonyPatch("ParsePlayerSentence")]
        static bool Parse(Terminal __instance, ref TerminalNode __result)
        {
            var all = __instance.screenText?.text;
            if (all == null || __instance.textAdded <= 0 || all.Length < __instance.textAdded) return true;
            var typed = all.Substring(all.Length - __instance.textAdded).Trim().ToLowerInvariant();
            if (typed != "rnd" && !typed.StartsWith("rnd ")) return true;
            __result = Node(Page(typed.Substring(3).Trim()));
            return false;
        }

        static TerminalNode Node(string text)
        {
            var n = ScriptableObject.CreateInstance<TerminalNode>();
            n.displayText = text + "\n\n";
            n.clearPreviousText = true;
            n.maxCharactersToType = 35;
            return n;
        }

        static string Page(string sub)
        {
            TestLog.Log("TERMINAL", $"page=\"rnd {sub}\"");
            var S = Store.S;
            var sb = new StringBuilder();
            switch (sub)
            {
                case "status":
                    sb.AppendLine("COMPANY R&D: ROBOTS\n");
                    foreach (var r in S.Robots)
                    {
                        if (r.Making != null) { sb.AppendLine($"* {r.Name}: making {Catalog.Get(r.Making.GearId)?.Name} ({Research.Yield()} per run)"); continue; }
                        if (r.Current == null) { sb.AppendLine($"* {r.Name}: idle"); continue; }
                        var g = Catalog.Get(r.Current.GearId);
                        int left = Mathf.Max(0, r.Current.FinishQuota - Research.QuotaIndex);
                        sb.AppendLine($"* {r.Name}: {g?.Name} ({Research.TrackName(r.Current.Track)})");
                        sb.AppendLine($"  using {r.Current.InputItem}, done " + (left == 0 ? "this quota's deadline day" : $"in {left + 1} deadline days"));
                    }
                    var ready = S.Robots.SelectMany(rb => rb.Ready.Where(kv => kv.Value > 0 && Rules.On(kv.Key)).Select(kv => $"{Catalog.Get(kv.Key)?.Name} x{kv.Value} ({rb.Name})")).ToList();
                    sb.AppendLine(ready.Count > 0 ? "\nReady to take: " + string.Join(", ", ready) : "\nNothing made and waiting yet.");
                    sb.AppendLine("Research and making are started at a bench on the Company moon.");
                    break;

                case "unlocked":
                    sb.AppendLine("COMPANY R&D: UNLOCKED\n");
                    bool any = false;
                    foreach (var g in Catalog.Active)
                    {
                        var p = S.Progress(g.Id);
                        if (g.Vanilla != null)
                        {
                            if (p.EffectLevel <= 1 && p.DurationLevel == 0 && p.CooldownLevel == 0) continue;
                            any = true;
                            sb.AppendLine($"* {g.Vanilla} (upgraded)");
                            sb.AppendLine($"  {Catalog.Summary(g, p)}");
                            continue;
                        }
                        if (!p.Unlocked) continue;
                        any = true;
                        int inStock = S.Robots.Sum(rb => rb.Ready.TryGetValue(g.Id, out var c) ? c : 0);
                        sb.AppendLine($"* {g.Name}  ${Research.Price(g, p)}" + (inStock > 0 ? $"  ({inStock} ready, free)" : ""));
                        sb.AppendLine($"  {Catalog.Summary(g, p)}");
                        sb.AppendLine($"  effect level {p.EffectLevel} ({p.EffectCopies}/{Research.CopiesNeeded(g.Id, "effect", p.EffectLevel)} to next)");
                    }
                    if (!any) sb.AppendLine("Nothing yet. Bring scrap to a research bench.");
                    else sb.AppendLine("\nBuy gear, or have a robot make it for free, at any bench on the Company moon.");
                    break;

                case "items":
                {
                    // scrap first, then what it researches into and what that does
                    bool spoil = Plugin.Config2.Spoilers.Value;
                    sb.AppendLine("COMPANY R&D: SCRAP -> RESEARCH\n");
                    var allScrap = Catalog.Active.SelectMany(g => g.Items).Concat(S.SeenItems)
                        .GroupBy(Catalog.Norm).Select(grp => grp.First()).OrderBy(x => x).ToList();
                    int hidden = 0, shown = 0;
                    foreach (var item in allScrap)
                    {
                        var feeds = Catalog.GearFedBy(item).ToList();
                        if (feeds.Count == 0) continue;
                        bool known = spoil || S.SeenItems.Any(x => Catalog.Norm(x) == Catalog.Norm(item));
                        if (!known) { hidden++; continue; }
                        shown++;
                        sb.AppendLine($"* {item}");
                        sb.AppendLine($"  found on: {Codex.WhereLine(item)}");
                        foreach (var g in feeds) sb.AppendLine($"  -> {g.Name}: {g.Effect}");
                    }
                    if (spoil)
                        foreach (var g in Catalog.Active.Where(g => g.Tags.Length > 0))
                            sb.AppendLine($"* any [{string.Join(", ", g.Tags)}] scrap\n  -> {g.Name}: {g.Effect}");
                    if (shown == 0 && !spoil) sb.AppendLine("Nothing discovered yet.");
                    if (!spoil) sb.AppendLine(hidden > 0 ? $"\n{hidden} more to discover. Hold scrap at a bench to find out." : "\nYou've found them all.");
                    break;
                }

                case "moons":
                {
                    // which moons hold research scrap (worked out from the game's own spawn lists)
                    bool spoil = Plugin.Config2.Spoilers.Value;
                    sb.AppendLine("COMPANY R&D: RESEARCH SCRAP BY MOON\n");
                    foreach (var lvl in StartOfRound.Instance?.levels ?? new SelectableLevel[0])
                    {
                        if (lvl == null || lvl.sceneName == Research.CompanyScene) continue;
                        var found = Codex.OnMoon(lvl);
                        if (found.Count == 0) continue;
                        var known = found.Where(f => spoil || S.SeenItems.Any(x => Catalog.Norm(x) == Catalog.Norm(f.item))).ToList();
                        int unknown = found.Count - known.Count;
                        sb.AppendLine($"* {Codex.MoonName(lvl)}: " + (known.Count > 0 ? string.Join(", ", known.Take(5).Select(f => $"{f.item} {f.pct:0.#}%")) : "")
                            + (unknown > 0 ? $"{(known.Count > 0 ? ", " : "")}{unknown} undiscovered" : ""));
                    }
                    sb.AppendLine("\nPercent = that item's share of the moon's scrap.");
                    break;
                }

                case "collection":
                    sb.Append(Codex.Collection());
                    break;

                case "codex":
                case var c when c.StartsWith("codex "):
                {
                    var q = sub.Length > 5 ? sub.Substring(6).Trim() : "";
                    var unlocked = Catalog.Active.Where(g => S.Progress(g.Id).Unlocked || g.Id == "robot" || Plugin.Config2.Spoilers.Value).ToList();
                    if (q == "")
                    {
                        sb.AppendLine("COMPANY R&D: CODEX\n");
                        foreach (var g in unlocked) sb.AppendLine($"* {g.Name}");
                        sb.AppendLine("\nType RND CODEX <name> to read an entry. Entries appear as gear is unlocked.");
                        break;
                    }
                    var e = unlocked.FirstOrDefault(g => g.Name.ToLowerInvariant().StartsWith(q) || g.Id == q)
                         ?? unlocked.FirstOrDefault(g => g.Name.ToLowerInvariant().Contains(q));
                    if (e == null) { sb.AppendLine($"No unlocked entry matches \"{q}\"."); break; }
                    sb.AppendLine($"CODEX: {e.Name.ToUpperInvariant()}\n");
                    sb.AppendLine(e.Effect);
                    var lore = Codex.For(e.Id);
                    if (lore != "") sb.AppendLine("\n" + lore);
                    sb.AppendLine("\nResearched from: " + string.Join(", ", e.Items.Concat(e.Tags.Select(t => $"any [{t}] scrap"))));
                    break;
                }

                default:
                    sb.AppendLine("COMPANY R&D\n");
                    sb.AppendLine(">RND STATUS\nYour research robots and what they're working on.\n");
                    sb.AppendLine(">RND UNLOCKED\nGear you've researched, with level and duration.\n");
                    sb.AppendLine(">RND ITEMS\nWhich scrap researches into what, and where it's found.\n");
                    sb.AppendLine(">RND MOONS\nWhich moons hold research scrap.\n");
                    sb.AppendLine(">RND CODEX\nNotes on each piece of gear.\n");
                    sb.AppendLine(">RND COLLECTION\nThe creatures you've researched.");
                    break;
            }
            return sb.ToString().TrimEnd();
        }
    }
}
