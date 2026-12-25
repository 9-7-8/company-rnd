using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>(The owner: "in crd, you should be able to buy more of those shelves you see on the ship and
    /// arrange them around gordion"): Storage Shelves, copies of the ship's cupboard (the game's StorageCloset), bought on the
    /// STORE for credits (money buys gear) and standing at the Company. Each is a network copy of the cupboard with what ties
    /// it to the ship taken out (its build-mode part and the part that keeps it on the ship), so its shelves work as the
    /// cupboard's do: items placed on them are parented to it for everyone.
    /// The host spawns them as the Company's map loads (before Company storage puts items back) and removes them as the ship
    /// leaves (after the game has deleted the items there, which Company storage has written down). How many were bought is in
    /// the R&amp;D save; where each stands is a movable spot (Movables, "crd.shelf.N"), moved with B like the benches.
    /// Items left on a shelf come back with Company storage: it puts them back a little above where they were and they drop
    /// onto the shelf below, so each shelf gets a thin floor on the game's item-landing layer under each of its surfaces.</summary>
    internal static class CompanyShelves
    {
        public const string Name = "Storage Shelf", Id = "shelf";
        public const int BasePrice = 60;
        /// <summary>A cap for the frame rate: each shelf is a networked object with several surfaces and doors.</summary>
        public const int Max = 30;
        static GameObject prefab;
        static readonly List<NetworkObject> spawned = new List<NetworkObject>();
        static bool spawnedThisVisit;

        public static bool Ready => prefab != null;
        public static string MovableId(int k) => "crd.shelf." + k;
        public static int Price => Mathf.Max(1, Mathf.RoundToInt(BasePrice * Rules.Current.Price));

        /// <summary>At load (GameNetworkManager.Start, with the weapon copies): the cupboard's network copy, registered.</summary>
        internal static void MakePrefab(List<GameObject> prefabs)
        {
            if (prefab != null) return;
            var src = prefabs.FirstOrDefault(p => p.name == "StorageCloset")
                ?? prefabs.FirstOrDefault(p => p.GetComponentInChildren<PlaceableObjectsSurface>(true) != null && p.GetComponentInChildren<PlaceableShipObject>(true) != null
                                              && (p.name.ToLowerInvariant().Contains("closet") || p.name.ToLowerInvariant().Contains("cupboard")));
            if (src == null) { Plugin.Log.LogWarning("Storage Shelves: the ship's cupboard wasn't found; shelves can't be bought"); return; }
            var go = LethalLib.Modules.NetworkPrefabs.CloneNetworkPrefab(src, "CompanyRnD_Shelf");
            int removed = 0;
            foreach (var c in go.GetComponentsInChildren<PlaceableShipObject>(true)) { Object.DestroyImmediate(c); removed++; }
            foreach (var c in go.GetComponentsInChildren<AutoParentToShip>(true)) { Object.DestroyImmediate(c); removed++; }
            var root = go.GetComponent<NetworkObject>();
            int surfaces = 0, layer = LayerMask.NameToLayer("Colliders");
            foreach (var s in go.GetComponentsInChildren<PlaceableObjectsSurface>(true))
            {
                s.parentTo = root; // its own copy, never the ship's cupboard
                surfaces++;
                if (s.placeableBounds is BoxCollider b && layer >= 0)
                {
                    // a thin floor under the surface, on a layer items land on (Company storage drops them back onto it)
                    var f = new GameObject("CompanyRnD_ShelfFloor"); f.layer = layer;
                    f.transform.SetParent(b.transform, false);
                    var box = f.AddComponent<BoxCollider>();
                    box.center = b.center - new Vector3(0f, b.size.y * 0.5f, 0f);
                    box.size = new Vector3(b.size.x, 0.01f, b.size.z);
                }
            }
            go.AddComponent<Findable>();
            prefab = go;
            Plugin.Log.LogInfo($"Storage Shelves: made from the ship's {src.name} ({surfaces} shelf surfaces; {removed} ship-only parts taken out)");
        }

        // ---------------- the Company (host spawns; every game registers each as movable) ----------------
        /// <summary>Every frame. Host: spawns the bought shelves once the Company's map is in. Everyone: each shelf is movable.</summary>
        public static void Tick(bool atBase)
        {
            if (!atBase) { spawnedThisVisit = false; registered.Clear(); return; }
            if (Net.IsHost && !spawnedThisVisit) { spawnedThisVisit = true; SpawnAll(); }
            var ids = Store.S.ShelfIds;
            var sm = NetworkManager.Singleton?.SpawnManager;
            if (ids == null || sm == null) return;
            for (int k = 0; k < ids.Count; k++)
                if (sm.SpawnedObjects.TryGetValue(ids[k], out var no) && no != null && !registered.Contains(ids[k]))
                {
                    registered.Add(ids[k]);
                    Movables.Add(MovableId(k), no.gameObject, $"{Name} {k + 1}");
                }
        }
        static readonly HashSet<ulong> registered = new HashSet<ulong>();

        static void SpawnAll()
        {
            if (!Ready || RoundManager.Instance == null) return;
            Store.S.ShelfIds = new List<ulong>();
            spawned.Clear(); registered.Clear();
            int n = Mathf.Min(Store.S.Shelves, Max);
            for (int k = 0; k < n; k++) SpawnOne(k);
            if (n > 0) { Plugin.Log.LogInfo($"Storage Shelves: {n} put up at the Company"); Store.Save(); Net.BroadcastState(); }
        }

        static void SpawnOne(int k)
        {
            if (!Movables.Saved(MovableId(k), out var pos, out var yaw))
            {
                (pos, yaw) = DefaultSpot(k);
                if (Store.S.Movables == null) Store.S.Movables = new Dictionary<string, float[]>();
                Store.S.Movables[MovableId(k)] = new[] { pos.x, pos.y, pos.z, yaw };
            }
            var go = Object.Instantiate(prefab, pos, Quaternion.Euler(0f, yaw, 0f));
            var no = go.GetComponent<NetworkObject>();
            no.Spawn();
            spawned.Add(no);
            Store.S.ShelfIds.Add(no.NetworkObjectId);
        }

        /// <summary>A new shelf's first spot: in a row 4 m in front of the first bench (or of the ship), 1.6 m apart.</summary>
        static (Vector3, float) DefaultSpot(int k)
        {
            Transform from = Stations.All.Count > 0 && Stations.All[0].Root != null ? Stations.All[0].Root.transform : StartOfRound.Instance?.elevatorTransform;
            if (from == null) return (Vector3.zero, 0f);
            var fwd = Vector3.ProjectOnPlane(from.forward, Vector3.up).normalized;
            var right = Vector3.Cross(Vector3.up, fwd);
            var at = from.position + fwd * 4f + right * (1.6f * k) + Vector3.up * 2f;
            if (Physics.Raycast(at, Vector3.down, out var hit, 8f, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore)) at = hit.point;
            float yaw = Quaternion.LookRotation(-fwd).eulerAngles.y; // facing the bench
            return (at, yaw);
        }

        /// <summary>Host, after the game deleted the items left at the Company (Company storage wrote them down first).</summary>
        static void DespawnAll()
        {
            foreach (var no in spawned) if (no != null && no.IsSpawned) { try { no.Despawn(true); } catch (System.Exception e) { Plugin.Log.LogWarning("Storage Shelves: " + e.Message); } }
            spawned.Clear(); registered.Clear();
            if (Store.S.ShelfIds != null && Store.S.ShelfIds.Count > 0) { Store.S.ShelfIds = new List<ulong>(); Net.BroadcastState(); }
        }

        internal static void StartSession() { spawned.Clear(); registered.Clear(); spawnedThisVisit = false; if (Net.IsHost) Store.S.ShelfIds = new List<ulong>(); }

        /// <summary>The visit is over: the host takes the shelves away with the rest of the moon's props.</summary>
        [HarmonyPatch(typeof(RoundManager), nameof(RoundManager.DespawnPropsAtEndOfRound))]
        internal static class LeavePatch
        {
            static void Postfix() { if (Net.IsHost && spawned.Count > 0) DespawnAll(); }
        }

        // ---------------- buying ----------------
        /// <summary>The STORE line (always for sale, up to the cap).</summary>
        public static Shop.Entry Entry() => !Ready || Store.S.Shelves >= Max ? null
            : new Shop.Entry { Id = Id, Name = Name, About = $"Another ship cupboard, standing at the Company. Move it with B; what you leave on it stays. You have {Store.S.Shelves}.", Price = Price, ListPrice = Price, Items = new List<string>() };

        /// <summary>Host: bought (already paid for). Put up now if the ship is at the Company, else on the next visit.</summary>
        public static int Bought(int amount)
        {
            int add = Mathf.Clamp(amount, 0, Max - Store.S.Shelves);
            if (add <= 0) return 0;
            int from = Store.S.Shelves;
            Store.S.Shelves += add;
            if (Research.AtCompany && spawnedThisVisit && Ready) for (int k = from; k < Store.S.Shelves; k++) SpawnOne(k);
            Plugin.Log.LogInfo($"Storage Shelves: {add} bought ({Store.S.Shelves} in all)");
            return add;
        }

        public static void OnFired()
        {
            if (Plugin.Config2.KeepScrap.Value) return; // they go with what's kept at the Company
            Store.S.Shelves = 0;
        }
    }
}
