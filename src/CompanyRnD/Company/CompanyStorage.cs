using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Items left at the Company stay there (Phase 3 storage). The game deletes every item outside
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
        /// <summary>Items of the list in use that couldn't be put back this visit (their mod missing, say). They stay in the
        /// list written at the end of the visit, so they come back once they can, instead of being lost.</summary>
        static List<StoredItem> notPutBack = new List<StoredItem>();
        static readonly HashSet<string> toldUnkept = new HashSet<string>();

        /// <summary>A save has just been loaded.</summary>
        internal static void StartSession() { unsaved = null; notPutBack = new List<StoredItem>(); outThere = restoredThisVisit = false; arrivedAt = -1f; }

        /// <summary>Everything lying outside the ship at the Company right now.</summary>
        internal static List<StoredItem> Snapshot()
        {
            var list = new List<StoredItem>();
            foreach (var g in Object.FindObjectsOfType<GrabbableObject>())
            {
                if (g == null || g.itemProperties == null || g.isHeld || g.isPocketed || g.isInShipRoom || g.isInElevator || g.deactivated) continue;
                if (g.NetworkObject == null || !g.NetworkObject.IsSpawned) continue;
                // kept by the prefab it was made from (its network hash), which comes back even when the item has a name
                // of its own made at run time (Extermination Crew's "Urchin body"). An item whose prefab isn't any listed item's
                // (Lethal Casino's bar mugs, "Beer": the casino makes four of them at its bar on every visit) can't be made again
                // here, so it isn't kept, and the log says so once.
                uint hash = g.NetworkObject.PrefabIdHash;
                if (Resolve(hash, g.itemProperties.itemName, null) == null)
                {
                    if (toldUnkept.Add(g.itemProperties.itemName))
                        Plugin.Log.LogInfo($"Company storage: {g.itemProperties.itemName} isn't in the game's item list (its mod makes it itself), so it can't be kept here");
                    continue;
                }
                var t = g.transform; var e = t.eulerAngles;
                list.Add(new StoredItem
                {
                    Name = g.itemProperties.itemName,
                    Prefab = hash,
                    Value = g.scrapValue,
                    X = t.position.x,
                    Y = t.position.y,
                    Z = t.position.z,
                    RX = e.x,
                    RY = e.y,
                    RZ = e.z,
                    Charge = g.insertedBattery != null ? g.insertedBattery.charge : -1f,
                    Data = DataOf(g),
                    Bought = Bought.Is(g),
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
            if (notPutBack.Count > 0)
            {
                unsaved.AddRange(notPutBack);
                Plugin.Log.LogInfo($"Company storage: {notPutBack.Count} items that couldn't be put back this visit stay on the list");
                notPutBack = new List<StoredItem>();
            }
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
            notPutBack = new List<StoredItem>();
            var items = unsaved ?? Store.S.StoredItems;
            if (items.Count == 0) return;
            var refs = new List<NetworkObjectReference>(); var vals = new List<int>();
            int put = 0;
            foreach (var s in items)
            {
                var item = Resolve(s.Prefab, s.Name, s.Data);
                if (item?.spawnPrefab == null)
                {
                    // a list saved before 0.19.10 may hold items that can't be kept at all (Lethal Casino's "Beer"): its mod
                    // still makes it, but not from the game's item list, so it never could come back; it leaves the list
                    if (!s.Prefab.HasValue && MadeByItsMod(s.Name)) { Plugin.Log.LogInfo($"Company storage: {s.Name} can't be kept here (its mod makes it itself); taken off the list"); continue; }
                    Plugin.Log.LogWarning($"Company storage: no item called {s.Name} any more; kept on the list for later"); notPutBack.Add(s); continue;
                }
                // a little above where it was, then the game drops it onto the floor or shelf below
                var go = Object.Instantiate(item.spawnPrefab, new Vector3(s.X, s.Y + 0.1f, s.Z), Quaternion.Euler(s.RX, s.RY, s.RZ),
                                            RoundManager.Instance.spawnedScrapContainer);
                var g = go.GetComponent<GrabbableObject>();
                g.fallTime = 0f;
                if (s.Data.HasValue && (item.saveItemVariable || g.itemProperties != null && g.itemProperties.saveItemVariable)) g.LoadItemSaveData(s.Data.Value); // before it spawns, as the game does
                var no = go.GetComponent<NetworkObject>();
                no.Spawn();
                if (item.isScrap || g.itemProperties != null && g.itemProperties.isScrap) { g.SetScrapValue(s.Value); refs.Add(no); vals.Add(s.Value); }
                if (s.Charge >= 0f && g.insertedBattery != null) { g.insertedBattery.charge = s.Charge; g.SyncBatteryServerRpc((int)(s.Charge * 100f)); }
                if (s.Bought) Bought.Mark(g, "Company storage");
                put++;
            }
            if (refs.Count > 0) RoundManager.Instance.SyncScrapValuesClientRpc(refs.ToArray(), vals.ToArray());
            // The list is kept until a new one is saved. They're real items now, but the game doesn't save items here
            Plugin.Log.LogInfo($"Company storage: put back {put} items" + (notPutBack.Count > 0 ? $"; {notPutBack.Count} couldn't be and stay on the list" : ""));
        }

        /// <summary>A network prefab of an item called this exists, but no listed item makes it: its mod spawns it itself.</summary>
        static bool MadeByItsMod(string name)
        {
            var prefabs = NetworkManager.Singleton?.NetworkConfig?.Prefabs?.Prefabs;
            if (prefabs == null || string.IsNullOrEmpty(name)) return false;
            foreach (var np in prefabs)
            {
                var g = np?.Prefab != null ? np.Prefab.GetComponent<GrabbableObject>() : null;
                if (g != null && g.itemProperties != null && g.itemProperties.itemName == name) return true;
            }
            return false;
        }

        /// <summary>Extermination Crew's listed body item: every kind of body is made from its prefab, and the kind is the body's
        /// saved number. Used for lists saved before 0.19.10, which have only the name ("Urchin body").</summary>
        const string BodyItemName = "Monster body", BodySuffix = " body";

        /// <summary>The listed item to make a stored item from: the one made from its prefab (by network hash), the one with its
        /// name among those, or any one made from it; for older lists, by name; and an Extermination Crew body by its listed body
        /// item (its kind comes back from its saved number). Null if none.</summary>
        static Item Resolve(uint? prefab, string name, int? data)
        {
            var all = StartOfRound.Instance?.allItemsList?.itemsList;
            if (all == null) return null;
            if (prefab.HasValue && prefab.Value != 0)
            {
                Item first = null;
                foreach (var i in all)
                {
                    if (i == null || i.spawnPrefab == null) continue;
                    var no = i.spawnPrefab.GetComponent<NetworkObject>();
                    if (no == null || no.PrefabIdHash != prefab.Value) continue;
                    if (i.itemName == name) return i;
                    first ??= i;
                }
                if (first != null) return first;
            }
            var byName = all.FirstOrDefault(i => i != null && i.spawnPrefab != null && i.itemName == name);
            if (byName != null) return byName;
            if (name != null && name.EndsWith(BodySuffix) && data.HasValue)
                return all.FirstOrDefault(i => i != null && i.spawnPrefab != null && i.itemName == BodyItemName);
            return null;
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

    internal class StoredItem
    {
        // The order of these fields is the order they are written to the save: add new ones at the end.
        public int? Data;    // what the item saves about itself (gear: uses left); null in older saves
        public string Name;
        public uint? Prefab; // the network hash of the prefab it was made from; null in older saves
        public int Value;
        public float X, Y, Z, RX, RY, RZ;
        public float Charge = -1f;
        public bool Bought;  // bought in a store (can't be researched)
    }

    /// <summary>Just before the game deletes every item outside the ship: write down what was left at the Company.</summary>
    [HarmonyPatch(typeof(RoundManager), nameof(RoundManager.DespawnPropsAtEndOfRound))]
    internal static class StorageDespawnPatch
    {
        static void Prefix() => CompanyStorage.BeforeDespawn();
    }

    /// <summary>The stored list is saved only when the game saves, so the two can't disagree.</summary>
    [HarmonyPatch(typeof(GameNetworkManager), nameof(GameNetworkManager.SaveGame))]
    internal static class StorageSavePatch
    {
        static void Prefix() => CompanyStorage.OnGameSaved();
    }
}
