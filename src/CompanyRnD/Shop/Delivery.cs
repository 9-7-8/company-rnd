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
}
