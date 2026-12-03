using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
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
                if (g.Id == "robot" || g.Vanilla != null) continue;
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

    /// <summary>Our orders travel on the game's dropship, beside its own. They aren't in the game's order list, because that
    /// holds places in the normal store's list, and our gear isn't sold there. Host only.</summary>
    internal static class Delivery
    {
        /// <summary>Waiting for the next dropship, by item name.</summary>
        public static List<string> Orders = new List<string>();
        /// <summary>On the dropship that's landing or landed.</summary>
        public static readonly List<string> Aboard = new List<string>();

        public static void StartSession()
        {
            Orders = Net.IsHost ? new List<string>(Store.S.Orders) : new List<string>();
            Aboard.Clear();
            Changed();
        }

        /// <summary>Everyone's terminal shows how many are on the way.</summary>
        public static void Changed() { if (Net.IsHost) Store.S.OnTheWay = Orders.Count + Aboard.Count; }

        /// <summary>The game saves credits only in orbit. Orders are written down only then too, so quitting on a moon
        /// can't give the credits back and keep the order (or the other way round).</summary>
        public static void OnGameSaved()
        {
            if (StartOfRound.Instance != null && StartOfRound.Instance.inShipPhase) Store.S.Orders = new List<string>(Orders);
        }

        public static void OnFired() { Orders.Clear(); Aboard.Clear(); Store.S.Orders.Clear(); Changed(); } // as the game does with its own

        static void Tell() { Changed(); Net.BroadcastState(); }

        [HarmonyPatch(typeof(ItemDropship), "Update")]
        internal static class UpdatePatch
        {
            /// <summary>The game only sends the dropship for its own orders. With only ours waiting, run the same timer
            /// (20 s for the first order, otherwise 40 s).</summary>
            static void Postfix(ItemDropship __instance)
            {
                if (!Net.IsHost || Orders.Count == 0 || __instance.deliveringOrder) return;
                var term = __instance.terminalScript; var sor = __instance.playersManager;
                if (term == null || sor == null || !sor.shipHasLanded) return;
                if (term.orderedItemsFromTerminal.Count > 0 || term.orderedVehicleFromTerminal != -1) return; // it's already coming
                __instance.shipTimer += Time.deltaTime;
                if (__instance.playersFirstOrder) { __instance.playersFirstOrder = false; __instance.shipTimer = 20f; }
                if (__instance.shipTimer > 40f) __instance.LandShipOnServer();
            }
        }

        [HarmonyPatch(typeof(ItemDropship), "LandShipOnServer")]
        internal static class LandPatch
        {
            static void Postfix()
            {
                if (!Net.IsHost) return;
                Aboard.Clear(); // anything left from before is gone, like the game's own
                Aboard.AddRange(Orders);
                Orders.Clear();
                TestLog.Log("SHOP", $"dropship_landing items={Aboard.Count}");
                Tell();
            }
        }

        [HarmonyPatch(typeof(ItemDropship), "OpenShipDoorsOnServer")]
        internal static class OpenPatch
        {
            static void Prefix(ItemDropship __instance, out bool __state) => __state = __instance.shipLanded && !__instance.shipDoorsOpened;

            static void Postfix(ItemDropship __instance, bool __state)
            {
                if (!__state || !Net.IsHost || Aboard.Count == 0) return;
                var spots = __instance.itemSpawnPositions;
                var parent = __instance.playersManager.propsContainer;
                int put = 0;
                foreach (var name in Aboard)
                {
                    var item = StartOfRound.Instance.allItemsList.itemsList.FirstOrDefault(i => i != null && i.itemName == name);
                    if (item?.spawnPrefab == null) { Plugin.Log.LogWarning($"Dropship: no item called {name}; not delivered"); continue; }
                    // the same steps the game uses for its own
                    var go = Object.Instantiate(item.spawnPrefab, spots[put++ % spots.Length].position, Quaternion.identity, parent);
                    go.GetComponent<GrabbableObject>().fallTime = 0f;
                    var no = go.GetComponent<NetworkObject>();
                    no.Spawn();
                    no.TrySetParent(parent);
                }
                TestLog.Log("SHOP", $"dropship_opened delivered={put}/{Aboard.Count}");
                Aboard.Clear();
                Tell();
            }
        }

        [HarmonyPatch(typeof(ItemDropship), "ShipLeave")]
        internal static class LeavePatch
        {
            static void Postfix()
            {
                if (!Net.IsHost || Aboard.Count == 0) return;
                int lost = Aboard.Count;
                Aboard.Clear();
                Net.NoticeAll($"The dropship left with {lost} Company R&D item{(lost == 1 ? "" : "s")} nobody collected. They can't be refunded.");
                Tell();
            }
        }
    }

    /// <summary>Passive gear isn't something you carry, so a bought one comes as a kit: pick it up and use it (LMB) to turn
    /// the effect on for yourself. It works at the levels researched when it's used, like other gear.</summary>
    internal static class Kits
    {
        public static string NameFor(GearDef g) => g.Name + " kit";
        public static IEnumerable<GearDef> Passive =>
            Catalog.Gear.Where(g => g.Id != "robot" && g.Vanilla == null && g.Look == null && g.SpawnItem == null);

        static bool registered;
        /// <summary>After everything else the mod adds, weapons included: saves store items by their place in the list.</summary>
        public static void Register()
        {
            if (registered) return;
            registered = true;
            foreach (var g in Passive)
                UsableItems.Make(null, NameFor(g), "Gift", "GearKit", Color.white, scrap: false, rarity: 0, min: 0, max: 0, weight: 1.02f, kitFor: g.Id,
                    turn: new Vector3(-87f, 180f, 12f)).Hold = "Jar of pickles"; // a Gift is held in both hands, away from you
        }

        /// <summary>Host: turn the kit's effect on, then have the player's game remove the kit.</summary>
        public static bool OnHost(Request r, ulong sender)
        {
            if (string.IsNullOrEmpty(r.Player) || !ulong.TryParse(r.Name, out var id)
                || !NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(id, out var no)) return false;
            var kit = no.GetComponent<KitItem>();
            var g = kit != null ? Catalog.Get(kit.GearId) : null;
            if (g == null || kit.Used || !Rules.On(g.Id) || !Research.WouldImprove(r.Player, g)) return false;
            kit.Used = true; // the kit takes a moment to disappear: it can't be used twice
            Research.GiveEffect(r.Player, g, Store.S.Progress(g.Id));
            Net.ReplyTo(sender, new Reply { Type = "consume", Slot = r.Slot, Item = kit.itemProperties.itemName });
            TestLog.Log("KIT", $"used gear={g.Id}");
            return true;
        }
    }

    internal class KitItem : PhysicsProp
    {
        public string GearId;
        public bool Used; // host only

        public override void ItemActivate(bool used, bool buttonDown = true)
        {
            base.ItemActivate(used, buttonDown);
            if (!buttonDown || playerHeldBy == null || !IsOwner) return;
            var g = Catalog.Get(GearId);
            if (g == null) return;
            var key = Effects.PlayerKey(playerHeldBy);
            string no = !Rules.On(GearId) ? "The host has turned this item off."
                : !Research.WouldImprove(key, g) ? $"{(Rules.IsGlobal(GearId) ? "The crew already has" : "You already have")} this, and it's at least as good. Keep the kit for later." : null;
            if (no != null) { HUDManager.Instance?.DisplayTip(g.Name, no, false, false, ""); return; }
            Net.Send(new Request { Type = "usekit", Name = NetworkObjectId.ToString(), Player = key, Slot = playerHeldBy.currentItemSlot });
        }
    }
}
