using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Our orders travel on the game's dropship, beside its own. They aren't in the game's order list, because that
    /// holds places in the normal store's list, and our gear isn't sold there. Host only.</summary>
    internal static class Delivery
    {
        /// <summary>Waiting for the next dropship, by item name.</summary>
        public static List<string> Orders = new List<string>();
        /// <summary>On the dropship that's landing or landed.</summary>
        public static readonly List<string> Aboard = new List<string>();
        /// <summary>CRD SCRAP orders: they wait for a landing at the Company (her words: "arrives the next time the ship lands
        /// at Gordion, on a store dropship").</summary>
        public static List<string> ScrapOrders = new List<string>();
        public static readonly List<string> AboardScrap = new List<string>();
        static int WaitingHere => Orders.Count + (Research.AtCompany ? ScrapOrders.Count : 0);

        public static void StartSession()
        {
            Orders = Net.IsHost ? new List<string>(Store.S.Orders) : new List<string>();
            ScrapOrders = Net.IsHost ? new List<string>(Store.S.ScrapOrders) : new List<string>();
            Aboard.Clear(); AboardScrap.Clear();
            Changed();
        }

        /// <summary>Everyone's terminal shows how many are on the way.</summary>
        public static void Changed() { if (Net.IsHost) Store.S.OnTheWay = Orders.Count + Aboard.Count + ScrapOrders.Count + AboardScrap.Count; }

        /// <summary>The game saves credits only in orbit. Orders are written down only then too, so quitting on a moon
        /// can't give the credits back and keep the order (or the other way round).</summary>
        public static void OnGameSaved()
        {
            if (StartOfRound.Instance != null && StartOfRound.Instance.inShipPhase) { Store.S.Orders = new List<string>(Orders); Store.S.ScrapOrders = new List<string>(ScrapOrders); }
        }

        public static void OnFired() { Orders.Clear(); Aboard.Clear(); Store.S.Orders.Clear(); ScrapOrders.Clear(); AboardScrap.Clear(); Store.S.ScrapOrders.Clear(); Changed(); } // as the game does with its own

        static void Tell() { Changed(); Net.BroadcastState(); }

        // The dropship's own timer lives in its Update, so ours runs beside it.
        [HarmonyPatch(typeof(ItemDropship), "Update")]
        internal static class UpdatePatch
        {
            /// <summary>The game only sends the dropship for its own orders. With only ours waiting, run the same timer
            /// (20 s for the first order, otherwise 40 s).</summary>
            static void Postfix(ItemDropship __instance)
            {
                if (!Net.IsHost || WaitingHere == 0 || __instance.deliveringOrder) return;
                var term = __instance.terminalScript; var sor = __instance.playersManager;
                if (term == null || sor == null || !sor.shipHasLanded) return;
                if (term.orderedItemsFromTerminal.Count > 0 || term.orderedVehicleFromTerminal != -1) return; // it's already coming
                __instance.shipTimer += Time.deltaTime;
                if (__instance.playersFirstOrder) { __instance.playersFirstOrder = false; __instance.shipTimer = 20f; }
                if (__instance.shipTimer > 40f) __instance.LandShipOnServer();
            }
        }

        /// <summary>The dropship sets off: the waiting orders go aboard this delivery.</summary>
        [HarmonyPatch(typeof(ItemDropship), "LandShipOnServer")]
        internal static class LandPatch
        {
            static void Postfix()
            {
                if (!Net.IsHost) return;
                Aboard.Clear(); AboardScrap.Clear(); // anything left from before is gone, like the game's own
                Aboard.AddRange(Orders);
                Orders.Clear();
                if (Research.AtCompany) { AboardScrap.AddRange(ScrapOrders); ScrapOrders.Clear(); }
                TestLog.Log("SHOP", $"dropship_landing items={Aboard.Count}");
                Tell();
            }
        }

        /// <summary>The doors open: our items come out with the game's own, made the same way.</summary>
        [HarmonyPatch(typeof(ItemDropship), "OpenShipDoorsOnServer")]
        internal static class OpenPatch
        {
            static void Prefix(ItemDropship __instance, out bool __state) => __state = __instance.shipLanded && !__instance.shipDoorsOpened;

            static void Postfix(ItemDropship __instance, bool __state)
            {
                if (!__state || !Net.IsHost || Aboard.Count + AboardScrap.Count == 0) return;
                var spots = __instance.itemSpawnPositions;
                var parent = __instance.playersManager.propsContainer;
                int put = 0;
                var scrap = new HashSet<int>(Enumerable.Range(Aboard.Count, AboardScrap.Count));
                var all = Aboard.Concat(AboardScrap).ToList();
                for (int k = 0; k < all.Count; k++)
                {
                    var name = all[k];
                    var item = StartOfRound.Instance.allItemsList.itemsList.FirstOrDefault(i => i != null && i.itemName == name);
                    if (item?.spawnPrefab == null) { Plugin.Log.LogWarning($"Dropship: no item called {name}; not delivered"); continue; }
                    // the same steps the game uses for its own
                    var go = Object.Instantiate(item.spawnPrefab, spots[put++ % spots.Length].position, Quaternion.identity, parent);
                    go.GetComponent<GrabbableObject>().fallTime = 0f;
                    var no = go.GetComponent<NetworkObject>();
                    no.Spawn();
                    no.TrySetParent(parent);
                    if (scrap.Contains(k)) { ScrapShop.GiveValue(go.GetComponent<GrabbableObject>()); Bought.FromScrapStore.Add(no.NetworkObjectId); } // CRD SCRAP stays researchable
                }
                TestLog.Log("SHOP", $"dropship_opened delivered={put}/{all.Count} scrap={AboardScrap.Count}");
                Aboard.Clear(); AboardScrap.Clear();
                Tell();
            }
        }

        /// <summary>The dropship leaves: anything of ours still aboard is lost, and everyone is told.</summary>
        [HarmonyPatch(typeof(ItemDropship), "ShipLeave")]
        internal static class LeavePatch
        {
            static void Postfix()
            {
                if (!Net.IsHost || Aboard.Count + AboardScrap.Count == 0) return;
                int lost = Aboard.Count + AboardScrap.Count;
                Aboard.Clear(); AboardScrap.Clear();
                Net.NoticeAll($"The dropship left with {lost} Company R&D item{(lost == 1 ? "" : "s")} nobody collected. They can't be refunded.");
                Tell();
            }
        }
    }
}
