using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Items left at the Company stay there (Phase 3 storage, 2026-11-27). The game deletes every item outside
    /// the ship when the ship leaves a moon; just before it does that at the Company, the host writes down each item
    /// left outside (what it is, its value, where, its battery), and puts them all back the next time you're there.
    /// Also: at the Company the drop ship opens by itself as soon as it lands, since nothing left there is lost.</summary>
    internal static class CompanyStorage
    {
        static bool restoredThisVisit;
        static float arrivedAt = -1f;
        /// <summary>They've been put back, and not written down since. Until then, the list we have is the right one.</summary>
        static bool outThere;
        /// <summary>The newest list, until the game saves the ship's items too. Store.S.StoredItems always matches the game's
        /// last save, so a crash, or quitting during a visit, goes back to both together: nothing is lost or doubled.</summary>
        static List<StoredItem> unsaved;

        /// <summary>A save has just been loaded.</summary>
        internal static void StartSession() { unsaved = null; outThere = restoredThisVisit = false; arrivedAt = -1f; }

        /// <summary>Everything lying outside the ship at the Company right now.</summary>
        internal static List<StoredItem> Snapshot()
        {
            var list = new List<StoredItem>();
            foreach (var g in Object.FindObjectsOfType<GrabbableObject>())
            {
                if (g == null || g.itemProperties == null || g.isHeld || g.isPocketed || g.isInShipRoom || g.isInElevator || g.deactivated) continue;
                if (g.NetworkObject == null || !g.NetworkObject.IsSpawned) continue;
                var t = g.transform; var e = t.eulerAngles;
                list.Add(new StoredItem
                {
                    Name = g.itemProperties.itemName, Value = g.scrapValue,
                    X = t.position.x, Y = t.position.y, Z = t.position.z, RX = e.x, RY = e.y, RZ = e.z,
                    Charge = g.insertedBattery != null ? g.insertedBattery.charge : -1f,
                    Data = DataOf(g),
                });
            }
            return list;
        }

        static int? DataOf(GrabbableObject g)
        {
            if (!g.itemProperties.saveItemVariable) return null;
            try { return g.GetItemDataToSave(); }
            catch (System.Exception e) { Plugin.Log.LogWarning($"Company storage: {g.itemProperties.itemName} couldn't save its data: {e.Message}"); return null; }
        }

        /// <summary>Host, just before the game deletes items at the end of a visit.</summary>
        public static void BeforeDespawn()
        {
            if (!Net.IsHost || !Research.AtCompany || !outThere) return;
            unsaved = Snapshot();
            outThere = false;
            Plugin.Log.LogInfo($"Company storage: {unsaved.Count} items left at the Company are kept (saved when the game saves in orbit)");
        }

        /// <summary>Host, when the game saves. It only saves the ship's items in orbit, so that's the only time the new list is
        /// saved too. Saving the list during a visit could lose or double items moved between the ship and the Company.</summary>
        public static void OnGameSaved()
        {
            if (!Net.IsHost || unsaved == null || StartOfRound.Instance == null || !StartOfRound.Instance.inShipPhase) return;
            Store.S.StoredItems = unsaved; // SavePatch writes the file, straight after the game's
            unsaved = null;
        }

        /// <summary>Every frame (host): once landed at the Company, put back what was left here; open the drop ship.</summary>
        public static void Tick(bool atBase)
        {
            if (!atBase) { restoredThisVisit = false; arrivedAt = -1f; return; }
            if (!Net.IsHost) return;
            var sor = StartOfRound.Instance;
            if (sor == null) return;
            // as soon as the Company map is loaded (everyone has loaded it before the ship comes down), so it's
            // already there as you land; a short wait lets the map settle first
            if (!restoredThisVisit) { if (arrivedAt < 0f) arrivedAt = Time.time; if (Time.time - arrivedAt > 1.5f) { restoredThisVisit = true; PutBack(); } }
            if (sor.shipHasLanded) OpenDropship();
        }

        /// <summary>Puts the items back, then tells other mods (Api.StorageRestored), even if putting back failed.</summary>
        static void PutBack()
        {
            try { Restore(); }
            catch (System.Exception e) { Plugin.Log.LogWarning("Company storage: couldn't put everything back: " + e.Message); }
            Api.RaiseStorageRestored();
        }

        static void Restore()
        {
            outThere = true;
            var items = unsaved ?? Store.S.StoredItems;
            if (items.Count == 0) return;
            var all = StartOfRound.Instance.allItemsList.itemsList;
            var refs = new List<NetworkObjectReference>(); var vals = new List<int>();
            int put = 0;
            foreach (var s in items)
            {
                var item = all.FirstOrDefault(i => i != null && i.itemName == s.Name);
                if (item?.spawnPrefab == null) { Plugin.Log.LogWarning($"Company storage: no item called {s.Name} any more; skipped"); continue; }
                // a little above where it was, then the game drops it onto the floor or shelf below
                var go = Object.Instantiate(item.spawnPrefab, new Vector3(s.X, s.Y + 0.1f, s.Z), Quaternion.Euler(s.RX, s.RY, s.RZ),
                                            RoundManager.Instance.spawnedScrapContainer);
                var g = go.GetComponent<GrabbableObject>();
                g.fallTime = 0f;
                if (s.Data.HasValue && item.saveItemVariable) g.LoadItemSaveData(s.Data.Value); // before it spawns, as the game does
                var no = go.GetComponent<NetworkObject>();
                no.Spawn();
                if (item.isScrap) { g.SetScrapValue(s.Value); refs.Add(no); vals.Add(s.Value); }
                if (s.Charge >= 0f && g.insertedBattery != null) { g.insertedBattery.charge = s.Charge; g.SyncBatteryServerRpc((int)(s.Charge * 100f)); }
                put++;
            }
            if (refs.Count > 0) RoundManager.Instance.SyncScrapValuesClientRpc(refs.ToArray(), vals.ToArray());
            // The list is kept until a new one is saved. They're real items now, but the game doesn't save items here
            Plugin.Log.LogInfo($"Company storage: put back {put} items");
        }

        /// <summary>At the Company the drop ship opens by itself once it's down, through its own "open" function
        /// (the one its lever uses), so mods that change the drop ship still get their say.</summary>
        static float dropshipCheck;
        static void OpenDropship()
        {
            if (Time.time < dropshipCheck) return;
            dropshipCheck = Time.time + 0.5f;
            var ds = Object.FindObjectOfType<ItemDropship>();
            if (ds == null || !ds.shipLanded || ds.shipDoorsOpened || ds.deliveringVehicle) return;
            Plugin.Log.LogInfo("Company: opening the drop ship");
            ds.TryOpeningShip();
        }

        public static void OnFired()
        {
            bool kept = Plugin.Config2.KeepScrap.Value;
            if (!kept) { Store.S.StoredItems.Clear(); unsaved = null; }
            Api.RaiseStorageFired(kept);
        }
    }

    internal class StoredItem { public int? Data; /* what the item saves about itself (gear: uses left); null in older saves */ public string Name; public int Value; public float X, Y, Z, RX, RY, RZ; public float Charge = -1f; }

    [HarmonyPatch(typeof(RoundManager), nameof(RoundManager.DespawnPropsAtEndOfRound))]
    internal static class StorageDespawnPatch
    {
        static void Prefix() => CompanyStorage.BeforeDespawn();
    }

    [HarmonyPatch(typeof(GameNetworkManager), nameof(GameNetworkManager.SaveGame))]
    internal static class StorageSavePatch
    {
        static void Prefix() => CompanyStorage.OnGameSaved();
    }
}
