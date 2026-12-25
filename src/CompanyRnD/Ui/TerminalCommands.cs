using System.Linq;
using System.Text;
using HarmonyLib;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Company R&amp;D on the ship terminal, listed under HELP: CRD STORE, which sells gear (delivered by dropship),
    /// and the pages CRD (the list), CRD PROJECTS, CRD PICK (changes a bench's project), CRD STATUS, CRD UNLOCKED, CRD ITEMS... RND still works as another name for all of
    /// them. Starting research still happens at the bench.</summary>
    [HarmonyPatch(typeof(Terminal))]
    internal static class TerminalCommands
    {
        /// <summary>When the terminal starts: our one line goes on its HELP page and start screens.</summary>
        [HarmonyPostfix, HarmonyPatch("Start")]
        static void AddToHelp(Terminal __instance)
        {
            // the owner's words: "CRD should have just one entry on the main menu (the one you see as soon as you sit
            // down at the terminal) and the other entries should be under it": one line on HELP, and on the start screens when
            // they list the commands too; the CRD page lists the rest (STORE, SCRAP, PROJECTS...)
            var help = __instance.terminalNodes?.allKeywords?.FirstOrDefault(k => k != null && k.word == "help")?.specialKeywordResult;
            var special = __instance.terminalNodes?.specialNodes;
            var menus = new[] { help, special != null && special.Count > 1 ? special[1] : null, special != null && special.Count > 13 ? special[13] : null };
            foreach (var node in menus.Where(n => n != null).Distinct())
            {
                if (node.displayText == null || node.displayText.Contains(">CRD\n")) continue;
                if (node != help && !node.displayText.Contains(">MOONS") && !node.displayText.Contains(">STORE")) continue; // a start screen without the list
                const string line = ">CRD\nCompany R&D: research, its store, scrap and more.\n\n";
                int at = node.displayText.IndexOf("[numberOfItemsOnRoute]");
                node.displayText = at >= 0 ? node.displayText.Insert(at, line) : node.displayText.TrimEnd('\n') + "\n\n" + line;
            }
        }

        /// <summary>What the player typed, before the game (and other mods) read it: our commands are answered here.</summary>
        [HarmonyPrefix, HarmonyPatch("ParsePlayerSentence"), HarmonyBefore(ReservedSlots.Guid)]
        static bool Parse(Terminal __instance, ref TerminalNode __result)
        {
            var all = __instance.screenText?.text;
            if (all == null || __instance.textAdded <= 0 || all.Length < __instance.textAdded) return true;
            var typed = all.Substring(all.Length - __instance.textAdded).Trim().ToLowerInvariant();
            // answering our own "confirm or deny?" page (never the game's)
            if (confirmNode != null && __instance.currentNode == confirmNode && typed != "")
            {
                if ("confirm".StartsWith(typed)) { __result = Node(Confirm()); confirmNode = null; return false; }
                if ("deny".StartsWith(typed)) { __result = Node("Order cancelled."); confirmNode = null; return false; }
            }
            confirmNode = null;
            var refuse = ReservedSlots.Refuse(typed); // slots are researched, not sold
            if (refuse != null) { __result = Node(refuse); return false; }
            var word = typed.Split(' ')[0];
            if (word != "crd" && word != "rnd") // CRD is the word shown everywhere; RND (the old one) still works
            {
                // the game's own store: "buy flare pack 2" or "flare pack" orders our gear, when nothing of the game's matches
                var mine = VanillaStoreOrder(__instance, typed);
                if (mine == null) return true;
                __result = mine;
                return false;
            }
            var sub = typed.Substring(3).Trim();
            if (sub.StartsWith("store ")) __result = Order(__instance, sub.Substring(6).Trim());
            else if (sub == "scrap") __result = Node(ScrapShop.ListText());
            else if (sub.StartsWith("scrap ")) __result = OrderScrap(__instance, sub.Substring(6).Trim());
            else __result = Node(Page(sub));
            return false;
        }

        // ---------------- buying ----------------
        /// <summary>Every refused store order of our gear is logged, with why.</summary>
        internal static void Refused(string what, string why) => Plugin.Log.LogInfo($"Store: order for \"{what}\" refused: {why}");

        static TerminalNode confirmNode;       // the page that's waiting for an answer
        static Request order;                  // and what it's about

        /// <summary>"crd store NAME [amount]": the confirm page, or what's wrong.</summary>
        static TerminalNode Order(Terminal term, string what)
        {
            int amount = 1;
            int gap = what.LastIndexOf(' ');
            if (gap > 0 && int.TryParse(what.Substring(gap + 1), out var n)) { amount = n; what = what.Substring(0, gap); }
            TestLog.Log("TERMINAL", $"order=\"{what}\" amount={amount}");
            if (amount < 1 || amount > Shop.MaxAmount) return Node($"You can order 1 to {Shop.MaxAmount} at a time.");
            var found = Shop.Find(what);
            if (found.Count == 0) { Refused(what, "nothing for sale matches (not researched, turned off, or another name)"); return Node($"Nothing for sale matches \"{what}\".\n\nType CRD STORE for the list."); }
            if (found.Count > 1) return Node("Which one?\n\n" + string.Join("\n", found.Select(e => "* " + e.Name)) + "\n\nType CRD STORE and more of its name.");
            var entry = found[0];
            int total = entry.Price * amount;
            if (term.groupCredits < total) { Refused(entry.Name, $"not enough credits (${term.groupCredits} of ${total})"); return Node($"You can't afford that.\n{amount} x {entry.Name} costs ${total}. You have ${term.groupCredits}."); }
            order = new Request { Type = "buy", GearId = entry.Id, Value = amount, Slot = total };
            int pieces = entry.Items.Count * amount;
            confirmNode = Node($"Order {amount} x {entry.Name}?\nTotal: ${total} of your ${term.groupCredits} ({entry.PriceText} each).\n{entry.About}\n"
                + (entry.Id == CompanyShelves.Id ? "Put up at the Company (now if you're there, else on your next visit).\n\nPlease CONFIRM or DENY."
                   : $"{pieces} item{(pieces == 1 ? "" : "s")}, delivered by dropship.\n\nPlease CONFIRM or DENY."));
            return confirmNode;
        }

        // ---------------- in the game's own store page ----------------
        // Her words: "for crd, all the stuff we unlock should (if it doesn't already) appear in the normal store to
        // buy (anything buyable)". Our unlocked gear is listed under the game's items on STORE, and typing its name (with or
        // without "buy") orders it through CRD STORE's own order path, never the game's item indexes (other mods add to those).
        // Again: "all CRD gear unlocks should show up in the normal store, in their correct categories by store
        // categories". Every line CRD STORE has is here, each in one of Store Sections' categories (StoreSectionsLink).

        /// <summary>Our lines for the game's STORE page: everything CRD STORE sells (the (stock) copies too, so the
        /// game's STORE is complete and CRD STORE is only a shortcut to the same things).</summary>
        internal static string VanillaStoreLines()
        {
            var all = Shop.Entries();
            if (all.Count == 0) return "";
            StoreSectionsLink.Sort(all); // with Store Sections: each line in its section
            var sb = new StringBuilder("\n");
            foreach (var e in all) sb.Append($"\n* {e.Name}  //  Price: {e.PriceText}" + "  (Company R&D)");
            return sb.ToString();
        }

        /// <summary>Where the game fills in a page's lists: our gear is added to the game's STORE page.</summary>
        [HarmonyPrefix, HarmonyPatch("TextPostProcess"), HarmonyBefore(ReservedSlots.Guid)]
        static void StorePage(ref string modifiedDisplayText)
        {
            try { modifiedDisplayText = ReservedSlots.Page(modifiedDisplayText); } // the RESERVED page, before that mod fills it
            catch (System.Exception e) { Plugin.Log.LogWarning("Couldn't show the reserved slots as research: " + e.Message); }
            if (modifiedDisplayText == null || !modifiedDisplayText.Contains("[buyableItemsList]")) return;
            try { modifiedDisplayText = modifiedDisplayText.Replace("[buyableItemsList]", "[buyableItemsList]" + VanillaStoreLines()); }
            catch (System.Exception e) { Plugin.Log.LogWarning("Couldn't add Company R&D gear to the store page: " + e.Message); }
        }

        /// <summary>The order page if what was typed names our gear and nothing of the game's (its items, its other words).</summary>
        internal static TerminalNode VanillaStoreOrder(Terminal term, string typed)
        {
            var what = typed.StartsWith("buy ") ? typed.Substring(4).Trim() : typed;
            if (what.Length < 3) return null;
            var name = what; int gap = what.LastIndexOf(' ');
            if (gap > 0 && int.TryParse(what.Substring(gap + 1), out _)) name = what.Substring(0, gap);
            var found = Shop.Find(name);
            if (found.Count != 1) return null;
            bool afterBuy = typed.StartsWith("buy ");
            // "buy" and the whole name of one of our lines orders ours, unless something of the game's has that very
            // name (a game word that only starts the same, such as SHOVEL for "Shovel (stock)", no longer wins).
            // (pack D35: "I can't seem to buy a freeze ray?"): the whole name without "buy" too. "freeze ray" went to a
            // route filter's word FREE (a game word that "freeze" starts with), so typing the name never reached our order.
            // Now a game word only wins over the whole name if it is that name's first word exactly ("company knife" alone is
            // still the Company moon's).
            bool whole = Catalog.Norm(found[0].Name) == Catalog.Norm(name);
            string clash = whole ? (GameHasExactly(term, name) ? name : !afterBuy ? GameWordIs(term, name.Split(' ')[0]) : null) : GameMatches(term, name, afterBuy);
            if (clash != null)
            {
                if (loggedClash.Add(name)) Plugin.Log.LogInfo($"Store: \"{typed}\" names Company R&D's {found[0].Name}, but the game's word \"{clash}\" takes it; BUY {found[0].Name.ToUpperInvariant()} or CRD STORE {found[0].Name.ToUpperInvariant()} orders ours");
                return null;
            }
            return Order(term, what);
        }

        static readonly System.Collections.Generic.HashSet<string> loggedClash = new System.Collections.Generic.HashSet<string>();

        /// <summary>A game word that is exactly this word (null if none).</summary>
        static string GameWordIs(Terminal term, string word)
        {
            var words = term.terminalNodes?.allKeywords;
            return words?.FirstOrDefault(k => k != null && k.word != null && k.word != "buy" && k.word.ToLowerInvariant() == word)?.word;
        }

        /// <summary>Does the game sell something with exactly this name (an item on the store, not one we replaced, or
        /// a word "buy" goes with)?</summary>
        static bool GameHasExactly(Terminal term, string name)
        {
            var n = Catalog.Norm(name);
            var hidden = StoreDoubles.Hidden(term);
            if ((term.buyableItemsList ?? new Item[0]).Where((i, k) => !hidden.ContainsKey(k)).Any(i => i != null && Catalog.Norm(i.itemName) == n)) return true;
            var buy = term.terminalNodes?.allKeywords?.FirstOrDefault(k => k != null && k.word == "buy");
            return buy?.compatibleNouns != null && buy.compatibleNouns.Any(c => c?.noun != null && Catalog.Norm(c.noun.word) == n);
        }

        /// <summary>Would the game (or a mod adding to its words) take this? After "buy": anything the game sells (its items and
        /// the words "buy" goes with). Without "buy": also any of its other words ("company" is a moon, so "company knife" alone
        /// stays the game's; "buy company knife" is ours). What clashes (an item name or word), or null.</summary>
        static string GameMatches(Terminal term, string name, bool afterBuy)
        {
            var first = name.Split(' ')[0];
            bool Clash(string w) => w != null && w != "buy" && (w.StartsWith(first) || first.StartsWith(w) && w.Length >= 3);
            var hidden = StoreDoubles.Hidden(term);   // another mod's copy of our gear isn't the game's to sell
            var item = (term.buyableItemsList ?? new Item[0]).Where((i, k) => !hidden.ContainsKey(k)).FirstOrDefault(i => i != null && i.itemName != null && Clash(i.itemName.ToLowerInvariant().Split(' ')[0]));
            if (item != null) return item.itemName;
            var words = term.terminalNodes?.allKeywords;
            if (words == null) return null;
            if (afterBuy)
            {
                var buy = words.FirstOrDefault(k => k != null && k.word == "buy");
                return buy?.compatibleNouns?.FirstOrDefault(c => c?.noun != null && Clash(c.noun.word))?.noun.word;
            }
            return words.FirstOrDefault(k => k != null && Clash(k.word) && !MoonFilterCut(k, first))?.word;
        }

        /// <summary>(Pack D35: "freeze" and "freeze 1" still went to the moons page): LethalLevelLoader makes a FILTER word
        /// for every moon tag (FREE, PAID, VALLEY, CANYON, ...), and the game takes such a word for any longer word it starts
        /// ("freeze" -> FREE, so FILTER FREE). That cut-down match doesn't beat one of our names; typing the filter word itself
        /// (or less of it, "fre") still does.</summary>
        static bool MoonFilterCut(TerminalKeyword k, string first) =>
            !k.isVerb && k.word != null && k.defaultVerb != null && k.defaultVerb.word == "filter" && first.Length > k.word.Length;

        /// <summary>"crd scrap NAME [amount]": the confirm page, or what's wrong.</summary>
        static TerminalNode OrderScrap(Terminal term, string what)
        {
            int amount = 1;
            int gap = what.LastIndexOf(' ');
            if (gap > 0 && int.TryParse(what.Substring(gap + 1), out var n)) { amount = n; what = what.Substring(0, gap); }
            TestLog.Log("TERMINAL", $"order_scrap=\"{what}\" amount={amount}");
            if (amount < 1 || amount > Shop.MaxAmount) return Node($"You can order 1 to {Shop.MaxAmount} at a time.");
            var found = ScrapShop.Find(what);
            if (found.Count == 0) return Node($"No scrap for sale matches \"{what}\".\n\nType CRD SCRAP for the list.");
            if (found.Count > 1) return Node("Which one?\n\n" + string.Join("\n", found.Select(e => "* " + e.Name)) + "\n\nType CRD SCRAP and more of its name.");
            var entry = found[0];
            int total = entry.Price * amount;
            if (term.groupCredits < total) return Node($"You can't afford that.\n{amount} x {entry.Name} costs ${total}. You have ${term.groupCredits}.");
            order = new Request { Type = "buyscrap", Item = entry.Name, Value = amount, Slot = total };
            confirmNode = Node($"Order {amount} x {entry.Name}?\nTotal: ${total} of your ${term.groupCredits}.\n"
                + "It comes by dropship the next time you land at the Company.\n\nPlease CONFIRM or DENY.");
            return confirmNode;
        }

        static string Confirm()
        {
            Net.Send(order); // the host checks it again and answers with a tip
            return "Order sent. You'll see a message when it goes through.\n\nIt comes by dropship once you're landed on a moon.";
        }

        static string StorePage()
        {
            var sb = new StringBuilder();
            var term = Object.FindObjectOfType<Terminal>();
            sb.AppendLine("COMPANY R&D STORE\n");
            sb.AppendLine($"Credits: ${(term != null ? term.groupCredits : 0)}" + (Store.S.OnTheWay > 0 ? $"   On the way: {Store.S.OnTheWay}" : "") + "\n");
            var all = Shop.Entries();
            foreach (var e in all)
            {
                sb.AppendLine($"* {e.Name}  {e.PriceText}");
                sb.AppendLine($"  {e.About}");
            }
            if (all.Count == 0) sb.AppendLine("Nothing for sale yet. Unlock gear by researching scrap at a bench.");
            else
            {
                sb.AppendLine("\nTo order: CRD STORE <name> <amount>, or BUY <name> <amount>.");
                sb.AppendLine("All of it is on the STORE page too, in its sections.");
                sb.AppendLine("Robots can make any gear you've unlocked for free.");
            }
            // passive upgrades aren't sold; researching one at a robot is enough, for good
            var perm = Kits.Passive.Where(g => Effects.ResearchedLevel(g.Id) > 0 && Rules.On(g.Id)).Select(g => g.Name).ToList();
            sb.AppendLine("\nPassive upgrades (Plating, Featherfall and the rest) aren't sold: once researched at a robot they're permanent for the whole crew.");
            if (perm.Count > 0) sb.AppendLine("Researched: " + string.Join(", ", perm) + ".");
            return sb.ToString().TrimEnd();
        }

        internal static TerminalNode OrderFor(Terminal term, string what) => Order(term, what);   // StoreDoubles
        internal static TerminalNode Message(string text) => Node(text);

        static TerminalNode Node(string text)
        {
            var n = ScriptableObject.CreateInstance<TerminalNode>();
            n.displayText = text + "\n\n";
            n.clearPreviousText = true;
            n.maxCharactersToType = 35;
            return n;
        }

        internal static string Page(string sub)
        {
            TestLog.Log("TERMINAL", $"page=\"crd {sub}\"");
            if (sub == "store") return StorePage();
            if (sub == "projects" || sub.StartsWith("projects ")) return ProjectsPage.Text(sub.Substring(8));
            if (sub == "project" || sub.StartsWith("project ")) return ProjectsPage.Text(sub.Substring(7));
            if (sub == "pick" || sub.StartsWith("pick ")) return ProjectPick.Text(sub.Substring(4));
            var S = Store.S;
            var sb = new StringBuilder();
            switch (sub)
            {
                case "status":
                    sb.AppendLine("COMPANY R&D: ROBOTS\n");
                    foreach (var r in S.Robots)
                    {
                        if (r.Making != null) { sb.AppendLine($"* {r.Name}: making {Catalog.Get(r.Making.GearId)?.Name} ({Research.Yield(r.Making.GearId)} per run)"); continue; }
                        if (r.Current == null) { sb.AppendLine($"* {r.Name}: idle"); continue; }
                        var g = Catalog.Get(r.Current.GearId);
                        int left = Mathf.Max(0, r.Current.FinishQuota - Research.QuotaIndex);
                        sb.AppendLine($"* {r.Name}: {g?.Name} ({Research.TrackName(r.Current.Track)})");
                        sb.AppendLine(r.Current.Done ? $"  using {r.Current.InputItem}: finished, waiting for you at the Company to confirm it"
                            : $"  using {r.Current.InputItem}, done " + (left == 0 ? "this quota's deadline day" : $"in {left + 1} deadline days"));
                        if (!r.Current.Done && r.Current.CancelAllowed) sb.AppendLine("  project can still change today: [R] at its bench, or CRD PICK");
                    }
                    var ready = S.Robots.SelectMany(rb => rb.Ready.Where(kv => kv.Value > 0 && Rules.On(kv.Key)).Select(kv => $"{Catalog.Get(kv.Key)?.Name} x{kv.Value} ({rb.Name})")).ToList();
                    sb.AppendLine(ready.Count > 0 ? "\nReady to take: " + string.Join(", ", ready) : "\nNothing made and waiting yet.");
                    sb.AppendLine("Research and making are started at a bench on the Company moon.");
                    sb.AppendLine("To change a project: [R] at its bench or CRD PICK, the day you put the scrap down.");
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
                        if (Catalog.IsPassive(g)) sb.AppendLine($"* {g.Name}  (permanent, whole crew)");
                        else sb.AppendLine($"* {g.Name}  ${Research.Price(g, p)}" + (inStock > 0 ? $"  ({inStock} ready, free)" : ""));
                        sb.AppendLine($"  {Catalog.Summary(g, p)}");
                        sb.AppendLine($"  effect level {p.EffectLevel} ({p.EffectCopies}/{Research.CopiesNeeded(g.Id, TrackId.Effect, p.EffectLevel)} to next)");
                    }
                    if (!any) sb.AppendLine("Nothing yet. Bring scrap to a research bench.");
                    else sb.AppendLine("\nPassive upgrades work for the whole crew for good once researched. Buy other gear with CRD STORE, or have a robot make it for free at its bench on the Company moon.");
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
                            sb.AppendLine("\nType CRD CODEX <name> to read an entry. Entries appear as gear is unlocked.");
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
                    sb.AppendLine("Type one of these (CRD and a word):\n");
                    sb.AppendLine(">CRD STORE\nThe gear you've researched (it's on STORE too).\n");
                    sb.AppendLine(">CRD SCRAP\nBuy scrap for research, delivered at the Company.\n");
                    sb.AppendLine(">CRD STATUS\nYour research robots and what they're working on.\n");
                    sb.AppendLine(">CRD PROJECTS\nProjects by what they improve: offense, defense,\ngear. CRD PROJECTS NOW: what your scrap can do.\n");
                    sb.AppendLine(">CRD PICK <name>\nChange the project on a bench (the day its scrap\ngoes down).\n");
                    sb.AppendLine(">CRD UNLOCKED\nGear you've researched, with level and duration.\n");
                    sb.AppendLine(">CRD ITEMS\nWhich scrap researches into what, and where it's found.\n");
                    sb.AppendLine(">CRD MOONS\nWhich moons hold research scrap.\n");
                    sb.AppendLine(">CRD CODEX\nNotes on each piece of gear.\n");
                    sb.AppendLine(">CRD COLLECTION\nThe creatures you've researched.\n");
                    sb.AppendLine("At a bench: hold scrap, [E] puts it down. [R] (or\nCRD PICK) then changes the project, until you\nleave the Company.");
                    break;
            }
            return sb.ToString().TrimEnd();
        }
    }
}
