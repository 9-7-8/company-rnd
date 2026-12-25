using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Ship furniture and decorations placed outside the ship at the Company stay there.
    /// Build mode (B) works outside the ship while landed at the Company. A piece placed outside is recorded at its
    /// Company position; while the Company isn't loaded it's hidden (it really rides along with the ship, as the game
    /// expects), and while it is (landing, standing there, taking off) it's held at its spot. Moving it back inside the
    /// ship, or storing it, undoes that.
    /// Furniture is made of several linked parts (a root that follows the ship, sometimes a second part, the object
    /// itself, its main model): every part is held and hidden together, or some of it trails after the ship.</summary>
    internal static class CompanyDecor
    {
        static BoxCollider shipBox;
        static Vector3 shipBoxSize;
        static bool stretched, hooked;

        static ShipBuildModeManager Build => ShipBuildModeManager.Instance;

        public static bool AllowedHere() =>
            Research.AtCompany && StartOfRound.Instance != null && StartOfRound.Instance.shipHasLanded && !StartOfRound.Instance.shipIsLeaving;

        /// <summary>At the Company for as long as its map is loaded: from early in the landing until after takeoff.</summary>
        static bool CompanyMapLoaded()
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByName(Research.CompanyScene);
            return scene.IsValid() && scene.isLoaded;
        }

        /// <summary>Every piece of a piece of furniture that moves with the ship: each renderer and collider found under
        /// its linked objects, lifted to the top-most object below the ship (that's what the ship carries along).</summary>
        static List<Transform> Parts(PlaceableShipObject p)
        {
            var ship = StartOfRound.Instance != null ? StartOfRound.Instance.elevatorTransform : null;
            var seeds = new[] { p.parentObject != null ? p.parentObject.transform : null, p.parentObjectSecondary, p.transform,
                                p.mainTransform, p.mainMesh != null ? p.mainMesh.transform : null }.Where(t => t != null).Distinct().ToList();
            var ours = new HashSet<Component>();
            foreach (var seed in seeds)
            {
                foreach (var r in seed.GetComponentsInChildren<Renderer>(true)) ours.Add(r);
                foreach (var c in seed.GetComponentsInChildren<Collider>(true)) ours.Add(c);
            }
            var found = new HashSet<Transform>();
            foreach (var seed in seeds) found.Add(Lift(seed, ship, ours));
            foreach (var c in ours) found.Add(Lift(c.transform, ship, ours));
            found.Remove(ship);
            var all = found.Where(t => t != null).ToList();
            return all.Where(t => !all.Any(o => o != t && t.IsChildOf(o))).ToList();
        }

        /// <summary>Climbs from t toward the ship, but only through parents whose every renderer and collider belongs
        /// to this piece of furniture, so a shared container (and with it part of the ship) is never moved or hidden.</summary>
        static Transform Lift(Transform t, Transform ship, HashSet<Component> ours)
        {
            if (ship == null || !t.IsChildOf(ship) || t == ship) return t;
            while (t.parent != null && t.parent != ship)
            {
                var up = t.parent;
                bool onlyOurs = up.GetComponentsInChildren<Renderer>(true).All(ours.Contains)
                             && up.GetComponentsInChildren<Collider>(true).All(ours.Contains)
                             && up.GetComponentsInChildren<PlaceableShipObject>(true).All(x => x.transform.IsChildOf(t) || ours.Contains(x.placeObjectCollider));
                if (!onlyOurs) break;
                t = up;
            }
            return t;
        }

        static string PathOf(Transform t)
        {
            var parts = new List<string>();
            for (var x = t; x != null; x = x.parent) parts.Add(x.name);
            parts.Reverse();
            return string.Join("/", parts);
        }

        // ---------------- each piece's parts, remembered ----------------
        // Hold runs twice a frame for every piece standing at the Company, on every moon. Working out a piece's parts walks
        // its hierarchy several times, so the answer is kept for a second, and dropped at once when the piece is released
        // (picked up in build mode, placed, stored).
        class Known { public PlaceableShipObject Piece; public List<Transform> Parts; public string[] Paths; public float Until; }
        static readonly Dictionary<int, Known> known = new Dictionary<int, Known>();

        static Known PartsOf(PlaceableShipObject p)
        {
            if (known.TryGetValue(p.unlockableID, out var k) && k.Piece == p && Time.time < k.Until && Alive(k.Parts)) return k;
            var parts = Parts(p);
            return known[p.unlockableID] = new Known { Piece = p, Parts = parts, Paths = parts.Select(PathOf).ToArray(), Until = Time.time + 1f };
        }

        static bool Alive(List<Transform> parts)
        {
            foreach (var t in parts) if (t == null) return false;
            return true;
        }

        // ---------------- every frame ----------------
        public static void Tick()
        {
            if (!hooked) { Application.onBeforeRender += Hold; hooked = true; }
            var sor = StartOfRound.Instance;
            if (sor == null) return;
            // the ship's own "inside" box, read again each time it isn't stretched: bigger-ship mods (Wider Ship, 2 Story Ship)
            // change it or swap it, and putting back an old size would undo theirs
            if (!stretched) shipBox = sor.shipInnerRoomBounds as BoxCollider;
            // while placing outside at the Company, the ship's "inside" is stretched so the game accepts the spot
            // (not for ShipInventoryUpdated's chute, which stays inside the ship; the owner's words: "ship chute should
            // not be allowed to be placed outside the ship on gordion")
            bool want = AllowedHere() && Build != null && Build.InBuildMode && !InsideOnly(Build.placingObject);
            if (shipBox != null && want != stretched)
            {
                if (want) shipBoxSize = shipBox.size; // its size right now, whatever another mod made it
                stretched = want;
                shipBox.size = want ? shipBoxSize + new Vector3(160f, 60f, 160f) : shipBoxSize;
            }
            WatchBuildMode();
            RecordPending();
            BringInsideOnlyBack();
            Hold();
        }

        // ---------------- things that stay inside the ship ----------------
        static readonly Dictionary<int, bool> insideOnly = new Dictionary<int, bool>();

        /// <summary>ShipInventoryUpdated's chute: it can be moved about inside the ship, never out of it at the Company.
        /// Known by its own scripts (ShipInventoryUpdated.Scripts.Chute...), so a renamed unlockable is still found.</summary>
        internal static bool InsideOnly(PlaceableShipObject p)
        {
            if (p == null) return false;
            if (insideOnly.TryGetValue(p.unlockableID, out var known)) return known;
            var root = p.parentObject != null ? p.parentObject.gameObject : p.transform.root.gameObject;
            bool chute = root.GetComponentsInChildren<MonoBehaviour>(true).Concat(p.GetComponentsInParent<MonoBehaviour>(true))
                .Any(m => m != null && (m.GetType().FullName ?? "").StartsWith("ShipInventoryUpdated.Scripts.Chute"));
            insideOnly[p.unlockableID] = chute;
            if (chute) Plugin.Log.LogInfo($"Decoration {p.unlockableID} ({p.name}) is ShipInventoryUpdated's chute: it stays inside the ship at the Company");
            return chute;
        }

        static float insideCheck;
        /// <summary>A chute that was put outside at the Company by an older version goes back to the ship.</summary>
        static void BringInsideOnlyBack()
        {
            if (Time.time < insideCheck || Store.S.CompanyDecor.Count == 0) return;
            insideCheck = Time.time + 2f;
            foreach (var d in Store.S.CompanyDecor.ToList())
            {
                var p = Find(d.Id);
                if (p == null || !InsideOnly(p)) continue;
                Store.S.CompanyDecor.Remove(d);
                Release(p);
                Build?.ResetShipObjectToDefaultPosition(p); // its spot inside the ship it came with (every game does this, as the list is shared)
                if (p.parentObject != null) p.parentObject.MoveToOffset();
                Plugin.Log.LogInfo($"Decoration {p.unlockableID} ({p.name}) was outside at the Company; it's back in the ship");
                if (Net.IsHost) { Store.Save(); Net.BroadcastState(); }
            }
        }

        /// <summary>Holds pieces at their Company spot while the Company is loaded, hides them otherwise. Runs in
        /// LateUpdate and again right before drawing, after the ship has moved for the frame.</summary>
        static void Hold()
        {
            var decor = Store.S.CompanyDecor;
            if (decor.Count == 0) return;
            bool here = CompanyMapLoaded();
            foreach (var d in decor)
            {
                var p = Find(d.Id);
                if (p == null) continue;
                if (Build != null && Build.InBuildMode && Build.placingObject == p) continue; // being moved right now
                if (pending.ContainsKey(d.Id)) continue;                                         // just placed: settling
                if (p.parentObject != null) p.parentObject.enabled = !here; // stop it following the ship meanwhile
                var k = PartsOf(p);
                var parts = k.Parts;
                for (int i = 0; i < parts.Count; i++)
                {
                    if (here)
                    {
                        var pose = d.PoseFor(k.Paths[i], i);
                        if (pose != null) parts[i].SetPositionAndRotation(new Vector3(pose[0], pose[1], pose[2]), Quaternion.Euler(pose[3], pose[4], pose[5]));
                    }
                    Show(parts[i].gameObject, here);
                }
            }
        }

        static PlaceableShipObject lastMoving;
        /// <summary>When build mode picks up a piece that's standing at the Company, hand it back to the game
        /// (following the ship, everything visible) so the move works the normal way.</summary>
        static void WatchBuildMode()
        {
            var moving = Build != null && Build.InBuildMode ? Build.placingObject : null;
            if (moving != null && moving != lastMoving && Store.S.CompanyDecor.Any(d => d.Id == moving.unlockableID)) Release(moving);
            lastMoving = moving;
        }

        static readonly Dictionary<int, PlaceableShipObject> byId = new Dictionary<int, PlaceableShipObject>();
        static float lookupTimer;
        static PlaceableShipObject Find(int id)
        {
            if (Time.time >= lookupTimer || !byId.ContainsKey(id))
            {
                lookupTimer = Time.time + 2f; byId.Clear();
                foreach (var p in Object.FindObjectsOfType<PlaceableShipObject>()) byId[p.unlockableID] = p;
            }
            byId.TryGetValue(id, out var o);
            return o;
        }

        /// <summary>Is this world position outside the ship's real (unstretched) inside?</summary>
        static bool OutsideShip(Vector3 world)
        {
            if (shipBox == null) return false;
            var local = shipBox.transform.InverseTransformPoint(world) - shipBox.center;
            var half = shipBoxSize * 0.5f;
            return Mathf.Abs(local.x) > half.x || Mathf.Abs(local.y) > half.y || Mathf.Abs(local.z) > half.z;
        }

        // ---------------- hiding: put back exactly what was on (furniture has helper boxes meant to stay invisible) ----------------
        static readonly Dictionary<GameObject, List<(Component c, bool was)>> hiddenState = new Dictionary<GameObject, List<(Component, bool)>>();
        static void Show(GameObject go, bool on)
        {
            if (!on)
            {
                if (hiddenState.TryGetValue(go, out var held))
                {
                    // Other mods' own Update can switch a collider back on (SCP-2006's TV sets its tape slot on every
                    // frame while the local player holds a VHS tape), which made a hidden piece usable. Keep them off;
                    // this runs in LateUpdate and before drawing, over the hidden pieces' saved colliders only.
                    foreach (var (hc, _) in held)
                        if (hc is Collider col && col != null && col.enabled) col.enabled = false;
                    return;
                }
                var saved = new List<(Component, bool)>();
                foreach (var r in go.GetComponentsInChildren<Renderer>(true)) { saved.Add((r, r.enabled)); r.enabled = false; }
                foreach (var c in go.GetComponentsInChildren<Collider>(true)) { saved.Add((c, c.enabled)); c.enabled = false; }
                foreach (var l in go.GetComponentsInChildren<Light>(true)) { saved.Add((l, l.enabled)); l.enabled = false; }
                foreach (var a in go.GetComponentsInChildren<AudioSource>(true)) { saved.Add((a, a.mute)); a.mute = true; }
                hiddenState[go] = saved;
                return;
            }
            if (!hiddenState.TryGetValue(go, out var list)) return;
            foreach (var (c, was) in list)
            {
                if (c == null) continue;
                switch (c)
                {
                    case Renderer r: r.enabled = was; break;
                    case Collider col: col.enabled = was; break;
                    case Light l: l.enabled = was; break;
                    case AudioSource a: a.mute = was; break;
                }
            }
            hiddenState.Remove(go);
        }

        static void Release(PlaceableShipObject p)
        {
            if (p == null) return;
            known.Remove(p.unlockableID);
            if (p.parentObject != null) p.parentObject.enabled = true;
            foreach (var t in Parts(p)) Show(t.gameObject, true);
        }

        // ---------------- placing and storing (these run on every player's game) ----------------
        /// <summary>The game only moves furniture to its new spot on the following frame(s), and only while its
        /// "follow the ship" part is on. So: switch that on, wait a few frames, then record where everything ended up.
        /// (Recording at once saved the old spot and snapped the piece back, which looked like a cancelled move.)</summary>
        public static void OnPlaced(PlaceableShipObject p, Vector3 placedAt)
        {
            if (p == null) return;
            // A joining player's game puts every piece where the host has it (SyncShipUnlockablesClientRpc calls
            // PlaceShipObject for each one). That isn't a move: keep the host's record, so a piece standing at the
            // Company stays hidden while away (the client saw the Company furniture, the host didn't).
            if (JoinSync)
            {
                Plugin.Log.LogInfo($"Decoration {p.unlockableID} ({p.name}) put in place by the host's join sync: {(Store.S.CompanyDecor.Any(d => d.Id == p.unlockableID) ? "standing at the Company, kept" : "inside the ship")}");
                return;
            }
            Store.S.CompanyDecor.RemoveAll(d => d.Id == p.unlockableID);
            if (p.parentObject != null) { p.parentObject.enabled = true; p.parentObject.MoveToOffset(); }
            Release(p);
            pending[p.unlockableID] = (p, placedAt, Time.frameCount + 3);
        }

        /// <summary>True while the game runs the host's join sync on this (client) game.</summary>
        internal static bool JoinSync;

        static readonly Dictionary<int, (PlaceableShipObject p, Vector3 at, int frame)> pending = new Dictionary<int, (PlaceableShipObject, Vector3, int)>();

        static void RecordPending()
        {
            if (pending.Count == 0) return;
            foreach (var kv in pending.ToList())
            {
                if (Time.frameCount < kv.Value.frame) continue;
                pending.Remove(kv.Key);
                var p = kv.Value.p; var placedAt = kv.Value.at;
                if (p == null) continue;
                if (Research.AtCompany && OutsideShip(placedAt) && !InsideOnly(p))
                {
                    var spot = new DecorSpot { Id = p.unlockableID };
                    foreach (var t in Parts(p))
                    {
                        var e = t.eulerAngles;
                        spot.Paths.Add(PathOf(t));
                        spot.Poses.Add(new[] { t.position.x, t.position.y, t.position.z, e.x, e.y, e.z });
                    }
                    Store.S.CompanyDecor.Add(spot);
                    Plugin.Log.LogInfo($"Decoration {p.unlockableID} ({p.name}) placed at the Company at {placedAt}, parts: {string.Join(" | ", spot.Paths)}");
                }
                else Plugin.Log.LogInfo($"Decoration {p.unlockableID} ({p.name}) placed inside the ship at {placedAt}");
                if (Net.IsHost) { Store.Save(); Net.BroadcastState(); }
            }
        }

        public static void OnStored(int unlockableId)
        {
            if (Store.S.CompanyDecor.RemoveAll(d => d.Id == unlockableId) == 0) return;
            Release(Find(unlockableId));
            if (Net.IsHost) { Store.Save(); Net.BroadcastState(); }
        }
    }

#pragma warning disable CS0649 // older saves fill these from JSON
    internal class DecorSpot
    {
        public int Id;
        public List<float[]> Poses = new List<float[]>(); // one per part: x, y, z, rotation x, y, z
        public List<string> Paths = new List<string>();   // which part each pose belongs to (by its place in the scene)
        public float[] PoseFor(string path, int i)
        {
            int k = Paths.IndexOf(path);
            if (k >= 0 && k < Poses.Count) return Poses[k];
            return Paths.Count == 0 ? PoseOf(i) : null;
        }
        public float X, Y, Z, RX, RY, RZ;                // older saves: the root part only
        public float[] PoseOf(int i) =>
            i < Poses.Count ? Poses[i] : (i == 0 && Poses.Count == 0 ? new[] { X, Y, Z, RX, RY, RZ } : null);
#pragma warning restore CS0649
    }

    /// <summary>The game's build mode, so furniture can be placed, moved and stored at the Company as well as in the ship.</summary>
    [HarmonyPatch(typeof(ShipBuildModeManager))]
    internal static class BuildModePatches
    {
        /// <summary>Build mode also works outside the ship while landed at the Company.</summary>
        [HarmonyPostfix, HarmonyPatch(nameof(ShipBuildModeManager.PlayerMeetsConditionsToBuild))]
        static void Conditions(ref bool __result)
        {
            if (__result || !CompanyDecor.AllowedHere()) return;
            var p = GameNetworkManager.Instance?.localPlayerController;
            if (p == null || p.isPlayerDead || p.isTypingChat || p.inSpecialInteractAnimation || p.inTerminalMenu) return;
            if (Vector3.Distance(p.transform.position, StartOfRound.Instance.elevatorTransform.position) > 80f) return;
            __result = true;
        }

        /// <summary>A piece was set down: record where it ended up, so it stays there.</summary>
        [HarmonyPostfix, HarmonyPatch(nameof(ShipBuildModeManager.PlaceShipObject))]
        static void Placed(Vector3 placementPosition, PlaceableShipObject placeableObject) => CompanyDecor.OnPlaced(placeableObject, placementPosition);

        /// <summary>A piece went into storage: forget its place at the Company.</summary>
        [HarmonyPostfix, HarmonyPatch(nameof(ShipBuildModeManager.StoreShipObjectClientRpc))]
        static void Stored(int unlockableID) => CompanyDecor.OnStored(unlockableID);
    }

    /// <summary>Marks the host's join sync on a client (see CompanyDecor.OnPlaced). A finalizer, so the mark is cleared
    /// even if the game's method throws.</summary>
    [HarmonyPatch(typeof(StartOfRound), nameof(StartOfRound.SyncShipUnlockablesClientRpc))]
    internal static class JoinSyncPatch
    {
        static void Prefix()
        {
#if DEBUG
            if (MpDecorTest.NoFix) return; // negative control for the two-player check
#endif
            if (!Net.IsHost) CompanyDecor.JoinSync = true;
        }
        static void Finalizer() => CompanyDecor.JoinSync = false;
    }
}
