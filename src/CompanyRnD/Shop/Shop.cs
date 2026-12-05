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
            public List<string> Items; // what one purchase delivers, by item name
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
                list.Add(new Entry { Id = g.Id, Name = g.Name, About = Catalog.Summary(g, p), Price = Research.Price(g, p), Items = ItemsFor(g, p) });
            }
            foreach (var s in VanillaUpgrades.Stock)
                list.Add(new Entry { Id = "stock:" + s.name, Name = s.name, About = "Without your upgrades.", Price = s.price, Items = new List<string> { s.name } });
            return list;
        }

        static List<string> ItemsFor(GearDef g, GearProgress p)
        {
            var one = new List<string>();
            if (g.SpawnItem != null)
            {
                one.Add(g.SpawnItem);
                for (int i = 0; i < g.SpawnExtraCount; i++) one.Add(g.SpawnExtra);
            }
            else one.Add(UsableItems.IsItemGear(g.Id) ? g.Name : Kits.NameFor(g));
            int n = Catalog.Has(g, "yield") ? Research.AtATime(g, p) : 1;
            return Enumerable.Repeat(one, n).SelectMany(x => x).ToList();
        }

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
            if (term == null || e == null || r.Value < 1 || r.Value > MaxAmount) return false;
            int total = e.Price * r.Value;
            string problem = total != r.Slot ? $"{e.Name}: the price has changed to ${e.Price} each. Nothing was bought."
                : term.groupCredits < total ? $"{e.Name}: not enough credits (${term.groupCredits} of ${total}). Nothing was bought." : null;
            if (problem != null) { Net.ReplyTo(sender, new Reply { Type = "notice", Text = problem }); return false; }
            TestLog.Log("SHOP", $"buy id={e.Id} amount={r.Value} total={total} credits_before={term.groupCredits}");
            term.groupCredits -= total;
            term.SyncGroupCreditsClientRpc(term.groupCredits, term.numberOfItemsInDropship);
            for (int i = 0; i < r.Value; i++) Delivery.Orders.AddRange(e.Items);
            Delivery.Changed();
            Net.ReplyTo(sender, new Reply { Type = "notice", Text = $"Ordered {r.Value} x {e.Name} for ${total} (${term.groupCredits} left). It's coming by dropship." });
            return true;
        }
    }
}
