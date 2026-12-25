using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Which scrap CRD SCRAP lists (her answer).</summary>
    public enum ScrapListed { PickedUp, Sold, Researched, SoldOrResearched, All, Off }

    /// <summary>CRD SCRAP on the ship's terminal: buy any scrap, for research. Her words: price 10x the item's top
    /// value (before boosts), which scrap is listed is a setting (only picked up by default / only sold / only researched / sold
    /// or researched / all), and it "arrives the next time the ship lands at Gordion, on a store dropship".
    /// The top value is the item's highest value with the game's own 0.4 scrap multiplier, so no mod that raises scrap values
    /// up to 10 times can make buying and selling it back a profit. Bought scrap has a normal value roll. Host decides.</summary>
    internal static class ScrapShop
    {
        internal class Entry { public string Name; public int Price; }

        /// <summary>The game's own scrap value multiplier (RoundManager.scrapValueMultiplier's default).</summary>
        public const float GameMultiplier = 0.4f;
        /// <summary>Scrap that isn't sold here: a broken robot repairs into a research robot, and robots are earned.</summary>
        static readonly HashSet<string> NotSold = new HashSet<string> { BrokenRobotItem.ItemName };

        static ScrapListed Mode => Plugin.Config2.ScrapListed.Value;

        public static int PriceOf(Item item) => Mathf.Max(1, Mathf.RoundToInt(item.maxValue * GameMultiplier * Mathf.Max(1f, Plugin.Config2.ScrapPriceTimes.Value)));

        static bool Listed(string name)
        {
            var s = Store.S;
            switch (Mode)
            {
                case ScrapListed.All: return true;
                case ScrapListed.PickedUp: return s.PickedUpScrap.Contains(name);
                case ScrapListed.Sold: return s.SoldScrap.Contains(name);
                case ScrapListed.Researched: return s.ResearchedScrap.Contains(name);
                case ScrapListed.SoldOrResearched: return s.SoldScrap.Contains(name) || s.ResearchedScrap.Contains(name);
                default: return false;
            }
        }

        /// <summary>Every scrap item in the game that could be sold here.</summary>
        static IEnumerable<Item> AllScrap() => (StartOfRound.Instance?.allItemsList?.itemsList ?? new List<Item>())
            .Where(i => i != null && i.isScrap && i.spawnPrefab != null && i.maxValue > 0 && !string.IsNullOrEmpty(i.itemName) && !NotSold.Contains(i.itemName))
            .GroupBy(i => i.itemName).Select(g => g.First());

        public static List<Entry> Entries() => Mode == ScrapListed.Off ? new List<Entry>()
            : AllScrap().Where(i => Listed(i.itemName)).OrderBy(i => i.itemName).Select(i => new Entry { Name = i.itemName, Price = PriceOf(i) }).ToList();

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

        public static string ListText()
        {
            if (Mode == ScrapListed.Off) return "The scrap store is turned off in the settings.";
            var all = Entries();
            var sb = new System.Text.StringBuilder();
            var term = Object.FindObjectOfType<Terminal>();
            sb.AppendLine("COMPANY R&D SCRAP\n");
            sb.AppendLine($"Credits: ${(term != null ? term.groupCredits : 0)}" + (Store.S.ScrapOrders.Count > 0 ? $"   Waiting for the Company: {Store.S.ScrapOrders.Count}" : "") + "\n");
            foreach (var e in all) sb.AppendLine($"* {e.Name}  ${e.Price}");
            if (all.Count == 0) sb.AppendLine(Mode == ScrapListed.PickedUp ? "Nothing yet: scrap shows up here once someone has picked it up."
                : Mode == ScrapListed.Sold ? "Nothing yet: scrap shows up here once it's been sold to the Company."
                : Mode == ScrapListed.Researched ? "Nothing yet: scrap shows up here once a robot has researched it."
                : "Nothing yet: scrap shows up here once it's been sold or researched.");
            else sb.AppendLine("\nTo order: CRD SCRAP <name> <amount>\nScrap comes by dropship the next time you land at the Company.");
            return sb.ToString().TrimEnd();
        }

        /// <summary>Host: check and charge an order (Item, Value = how many, Slot = the total the buyer agreed to).</summary>
        public static bool Buy(Request r, ulong sender)
        {
            var term = Object.FindObjectOfType<Terminal>();
            var e = Entries().FirstOrDefault(x => x.Name == r.Item);
            if (term == null || e == null || r.Value < 1 || r.Value > Shop.MaxAmount) return false;
            int total = e.Price * r.Value;
            string problem = total != r.Slot ? $"{e.Name}: the price has changed to ${e.Price} each. Nothing was bought."
                : term.groupCredits < total ? $"{e.Name}: not enough credits (${term.groupCredits} of ${total}). Nothing was bought." : null;
            if (problem != null) { Net.ReplyTo(sender, new Reply { Type = "notice", Text = problem }); return false; }
            TestLog.Log("SHOP", $"buyscrap item=\"{e.Name}\" amount={r.Value} total={total} credits_before={term.groupCredits}");
            term.groupCredits -= total;
            term.SyncGroupCreditsClientRpc(term.groupCredits, term.numberOfItemsInDropship);
            for (int i = 0; i < r.Value; i++) Delivery.ScrapOrders.Add(e.Name);
            Delivery.Changed();
            Net.ReplyTo(sender, new Reply { Type = "notice", Text = $"Ordered {r.Value} x {e.Name} for ${total} (${term.groupCredits} left). It comes by dropship the next time you land at the Company." });
            return true;
        }

        // ---------------- what the crew has picked up, sold and researched (host, saved) ----------------
        static float nextScan;

        /// <summary>Host, every frame: every 2 s, the scrap in anyone's hands or pockets counts as picked up.</summary>
        public static void HostTick()
        {
            if (!Net.IsHost || Time.time < nextScan || StartOfRound.Instance == null) return;
            nextScan = Time.time + 2f;
            foreach (var p in StartOfRound.Instance.allPlayerScripts)
            {
                if (p == null || !p.isPlayerControlled || p.ItemSlots == null) continue;
                foreach (var g in p.ItemSlots) Note(g, Store.S.PickedUpScrap);
            }
        }

        public static void Researched(string name) { if (!string.IsNullOrEmpty(name) && !Store.S.ResearchedScrap.Contains(name)) Store.S.ResearchedScrap.Add(name); }

        static void Note(GrabbableObject g, List<string> list)
        {
            var n = g != null && g.itemProperties != null && g.itemProperties.isScrap ? g.itemProperties.itemName : null;
            if (n != null && !list.Contains(n)) list.Add(n);
        }

        /// <summary>Before the Company takes what is on the counter: note which kinds of scrap were sold (the scrap store
        /// can list by that).</summary>
        [HarmonyPatch(typeof(DepositItemsDesk), "SellItemsOnServer")]
        internal static class SoldPatch
        {
            static void Prefix(DepositItemsDesk __instance)
            {
                if (!Net.IsHost || __instance.itemsOnCounter == null) return;
                foreach (var g in __instance.itemsOnCounter) Note(g, Store.S.SoldScrap);
            }
        }

        /// <summary>Host: a bought piece of scrap, with a normal value for it (synced like the mod's other spawned scrap).</summary>
        public static void GiveValue(GrabbableObject g)
        {
            var item = g.itemProperties;
            float mult = RoundManager.Instance != null ? RoundManager.Instance.scrapValueMultiplier : GameMultiplier;
            int v = Mathf.Max(1, Mathf.RoundToInt(Random.Range(item.minValue, item.maxValue + 1) * mult));
            g.SetScrapValue(v);
            Net.NoticeAllRaw(new Reply { Type = "value", NetId = g.NetworkObjectId, Slot = v });
        }
    }
}
