using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Ship furniture and decorations placed outside the ship at the Company stay there (the user, 2026-11-27).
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

        /// <summary>The distinct parts of a piece of furniture, top-most only, in a fixed order.</summary>
        static List<Transform> Parts(PlaceableShipObject p)
        {
            var all = new[] { p.parentObject != null ? p.parentObject.transform : null, p.parentObjectSecondary, p.transform, p.mainTransform }
                .Where(t => t != null).Distinct().ToList();
            return all.Where(t => !all.Any(o => o != t && t.IsChildOf(o))).ToList();
        }

        // ---------------- every frame ----------------
        public static void Tick()
        {
            if (!hooked) { Application.onBeforeRender += Hold; hooked = true; }
            var sor = StartOfRound.Instance;
            if (sor == null) return;
            if (shipBox == null) { shipBox = sor.shipInnerRoomBounds as BoxCollider; if (shipBox != null) shipBoxSize = shipBox.size; }
            // while placing outside at the Company, the ship's "inside" is stretched so the game accepts the spot
            bool want = AllowedHere() && Build != null && Build.InBuildMode;
            if (shipBox != null && want != stretched)
            {
                stretched = want;
                shipBox.size = want ? shipBoxSize + new Vector3(160f, 60f, 160f) : shipBoxSize;
            }
            Hold();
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
                if (p.parentObject != null) p.parentObject.enabled = !here; // stop it following the ship meanwhile
                var parts = Parts(p);
                for (int i = 0; i < parts.Count; i++)
                {
                    if (here)
                    {
                        var pose = d.PoseOf(i);
                        if (pose != null) parts[i].SetPositionAndRotation(new Vector3(pose[0], pose[1], pose[2]), Quaternion.Euler(pose[3], pose[4], pose[5]));
                    }
                    Show(parts[i].gameObject, here);
                }
            }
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
                if (hiddenState.ContainsKey(go)) return;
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
            if (p.parentObject != null) p.parentObject.enabled = true;
            foreach (var t in Parts(p)) Show(t.gameObject, true);
        }

        // ---------------- placing and storing (these run on every player's game) ----------------
        public static void OnPlaced(PlaceableShipObject p)
        {
            if (p == null || p.parentObject == null) return;
            var decor = Store.S.CompanyDecor;
            decor.RemoveAll(d => d.Id == p.unlockableID);
            if (Research.AtCompany && OutsideShip(p.parentObject.transform.position))
            {
                var spot = new DecorSpot { Id = p.unlockableID };
                foreach (var t in Parts(p))
                {
                    var e = t.eulerAngles;
                    spot.Poses.Add(new[] { t.position.x, t.position.y, t.position.z, e.x, e.y, e.z });
                }
                decor.Add(spot);
                Plugin.Log.LogInfo($"Decoration {p.unlockableID} placed at the Company ({spot.Poses.Count} parts)");
            }
            else Release(p);
            if (Net.IsHost) { Store.Save(); Net.BroadcastState(); }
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
        public float X, Y, Z, RX, RY, RZ;                // older saves: the root part only
        public float[] PoseOf(int i) =>
            i < Poses.Count ? Poses[i] : (i == 0 && Poses.Count == 0 ? new[] { X, Y, Z, RX, RY, RZ } : null);
#pragma warning restore CS0649
    }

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

        [HarmonyPostfix, HarmonyPatch(nameof(ShipBuildModeManager.PlaceShipObject))]
        static void Placed(PlaceableShipObject placeableObject) => CompanyDecor.OnPlaced(placeableObject);

        [HarmonyPostfix, HarmonyPatch(nameof(ShipBuildModeManager.StoreShipObjectClientRpc))]
        static void Stored(int unlockableID) => CompanyDecor.OnStored(unlockableID);
    }
}
