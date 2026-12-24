using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>CRD STORE on the ship's terminal (the user, 2026-11-28): the only place that sells what this mod adds.
    /// Everything bought comes by dropship. Robots only make things, for free.</summary>
    internal static class Shop
    {
        internal class Entry
        {
            public string Id, Name, About;
            public int Price;
            public List<string> Items; // what one purchase delivers, by item name (0.20.3: always one item)
            public int ListPrice;      // the price before the price research (0.20.3); the same as Price if none
            /// <summary>"$45 (research: $60 -> $45)", or "$60".</summary>
            public string PriceText => ListPrice > Price ? $"${Price} (research: ${ListPrice} -> ${Price})" : $"${Price}";
        }

        public const int MaxAmount = 10;

        /// <summary>What's for sale now: unlocked gear that's turned on, and the (stock) copies if the config has them.</summary>
        public static List<Entry> Entries()
        {
            var list = new List<Entry>();
            foreach (var g in Catalog.Active)
            {
                if (g.Id == "robot" || g.Vanilla != null || Catalog.IsPassive(g)) continue; // passives are permanent once researched
                var p = Store.S.Progress(g.Id);
                if (!p.Unlocked) continue;
                int price = Research.Price(g, p);
                list.Add(new Entry { Id = g.Id, Name = g.Name, About = Catalog.Summary(g, p), Price = price, ListPrice = Mathf.Max(price, Mathf.RoundToInt(Research.ListPrice(g, p))), Items = ItemsFor(g) });
            }
            // 0.20.7: ammo for gear that reloads from the store (Ammo.cs), once that gear is researched; a fixed price
            foreach (var d in Ammo.Defs)
            {
                var g = Catalog.Get(d.GearId);
                if (g == null || !Rules.On(g.Id) || !Store.S.Progress(g.Id).Unlocked) continue;
                int uses = GearUse.UsesFor(g.Id, Store.S.Progress(g.Id).DurationLevel);
                string about = UsableItems.IsItemGear(g.Id) ? $"Reloads an empty {g.Name}: {uses} use{(uses == 1 ? "" : "s")} a refill." : $"Reloads an empty {g.Name} casing for one more throw.";
                int price = Ammo.PriceOf(d);
                list.Add(new Entry { Id = "ammo:" + d.GearId, Name = d.Name, About = about, Price = price, ListPrice = price, Items = new List<string> { d.Name } });
            }
            var shelf = CompanyShelves.Entry(); if (shelf != null) list.Add(shelf); // 0.20.8
            foreach (var s in VanillaUpgrades.Stock)
                list.Add(new Entry { Id = "stock:" + s.name, Name = s.name, About = "Without your upgrades.", Price = s.price, ListPrice = s.price, Items = new List<string> { s.name } });
            return list;
        }

        /// <summary>One purchase is one item (0.20.3: the price research makes it cheaper instead of giving more).</summary>
        static List<string> ItemsFor(GearDef g) =>
            new List<string> { g.SpawnItem ?? (UsableItems.IsItemGear(g.Id) ? g.Name : Kits.NameFor(g)) };

        /// <summary>Entries matching what was typed: an exact name, else names starting with it, else names containing it.</summary>
        public static List<Entry> Find(string typed)
        {
            var q = Catalog.Norm(typed);
            var all = Entries();
            if (q == "") return new List<Entry>();
            var exact = all.Where(e => Catalog.Norm(e.Name) == q).ToList();
            if (exact.Count > 0) return exact;
            var starts = all.Where(e => Catalog.Norm(e.Name).StartsWith(q)).ToList();
            return starts.Count > 0 ? starts : all.Where(e => Catalog.Norm(e.Name).Contains(q)).ToList();
        }

        /// <summary>Host: check and charge an order (GearId, Value = how many, Slot = the total the buyer agreed to), then
        /// put it on the next dropship. Returns whether it went through.</summary>
        public static bool Buy(Request r, ulong sender)
        {
            var term = Object.FindObjectOfType<Terminal>();
            var e = Entries().FirstOrDefault(x => x.Id == r.GearId);
            if (term == null || e == null || r.Value < 1 || r.Value > MaxAmount)
            {
                // 0.20.7: say why in the log (pack D35's "can't buy a freeze ray")
                var g = Catalog.Get(r.GearId);
                TerminalCommands.Refused(g?.Name ?? r.GearId, term == null ? "no terminal" : e != null ? $"amount {r.Value} (1 to {MaxAmount})"
                    : g == null ? "no such gear" : !Rules.On(g.Id) ? "turned off by the host" : !Store.S.Progress(g.Id).Unlocked ? "not researched on the host's save" : "not for sale");
                return false;
            }
            int total = e.Price * r.Value;
            string problem = total != r.Slot ? $"{e.Name}: the price has changed to ${e.Price} each. Nothing was bought."
                : term.groupCredits < total ? $"{e.Name}: not enough credits (${term.groupCredits} of ${total}). Nothing was bought." : null;
            if (problem != null) { TerminalCommands.Refused(e.Name, problem); Net.ReplyTo(sender, new Reply { Type = "notice", Text = problem }); return false; }
            if (e.Id == CompanyShelves.Id && Store.S.Shelves + r.Value > CompanyShelves.Max)
            {
                var full = $"{e.Name}: you can have {CompanyShelves.Max} at most ({Store.S.Shelves} now). Nothing was bought.";
                TerminalCommands.Refused(e.Name, full); Net.ReplyTo(sender, new Reply { Type = "notice", Text = full }); return false;
            }
            TestLog.Log("SHOP", $"buy id={e.Id} amount={r.Value} total={total} credits_before={term.groupCredits}");
            term.groupCredits -= total;
            term.SyncGroupCreditsClientRpc(term.groupCredits, term.numberOfItemsInDropship);
            if (e.Id == CompanyShelves.Id)
            {
                // 0.20.8: furniture at the Company, not a delivery
                CompanyShelves.Bought(r.Value);
                Net.ReplyTo(sender, new Reply { Type = "notice", Text = $"Bought {r.Value} x {e.Name} for ${total} (${term.groupCredits} left). " +
                    (Research.AtCompany ? "It's standing in front of the benches: move it with B." : "It'll stand at the Company on your next visit: move it with B.") });
                return true;
            }
            for (int i = 0; i < r.Value; i++) Delivery.Orders.AddRange(e.Items);
            Delivery.Changed();
            Net.ReplyTo(sender, new Reply { Type = "notice", Text = $"Ordered {r.Value} x {e.Name} for ${total} (${term.groupCredits} left). It's coming by dropship." });
            return true;
        }
    }
}
