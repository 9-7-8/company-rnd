using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Ship furniture and decorations placed outside the ship at the Company stay there (the user, 2026-11-27).
    /// Build mode (B) works outside the ship while landed at the Company. A piece placed outside is recorded at its
    /// Company position; while you're away it's hidden (it really rides along with the ship, as the game expects),
    /// and when you land at the Company it's put back. Moving it back inside the ship, or storing it, undoes that.</summary>
    internal static class CompanyDecor
    {
        static BoxCollider shipBox;
        static Vector3 shipBoxSize;
        static bool stretched;

        static ShipBuildModeManager Build => ShipBuildModeManager.Instance;

        public static bool AllowedHere() =>
            Research.AtCompany && StartOfRound.Instance != null && StartOfRound.Instance.shipHasLanded && !StartOfRound.Instance.shipIsLeaving;

        /// <summary>Every frame: stretch the ship's "inside" while placing outside at the Company; show or hide pieces.</summary>
        /// <summary>At the Company for as long as its map is loaded: from early in the landing until after takeoff,
        /// so pieces stay on the ground and you watch them shrink away as you leave.</summary>
        static bool CompanyMapLoaded()
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByName(Research.CompanyScene);
            return scene.IsValid() && scene.isLoaded;
        }

        static bool hooked;
        /// <summary>Re-place pieces right before each frame is drawn, after the ship has moved for that frame
        /// (furniture may be attached to the ship underneath).</summary>
        static void BeforeRender()
        {
            if (!CompanyMapLoaded()) return;
            foreach (var d in Store.S.CompanyDecor)
            {
                var p = Find(d.Id);
                if (p?.parentObject == null) continue;
                if (Build != null && Build.InBuildMode && Build.placingObject == p) continue;
                p.parentObject.transform.SetPositionAndRotation(new Vector3(d.X, d.Y, d.Z), Quaternion.Euler(d.RX, d.RY, d.RZ));
            }
        }

        public static void Tick()
        {
            if (!hooked) { Application.onBeforeRender += BeforeRender; hooked = true; }
            var sor = StartOfRound.Instance;
            if (sor == null) return;
            if (shipBox == null) { shipBox = sor.shipInnerRoomBounds as BoxCollider; if (shipBox != null) shipBoxSize = shipBox.size; }
            bool want = AllowedHere() && Build != null && Build.InBuildMode;
            if (shipBox != null && want != stretched)
            {
                stretched = want;
                shipBox.size = want ? shipBoxSize + new Vector3(160f, 60f, 160f) : shipBoxSize;
            }
            Apply();
        }

        /// <summary>Is this world position outside the ship's real (unstretched) inside?</summary>
        static bool OutsideShip(Vector3 world)
        {
            if (shipBox == null) return false;
            var local = shipBox.transform.InverseTransformPoint(world) - shipBox.center;
            var half = shipBoxSize * 0.5f;
            return Mathf.Abs(local.x) > half.x || Mathf.Abs(local.y) > half.y || Mathf.Abs(local.z) > half.z;
        }

        static readonly Dictionary<int, PlaceableShipObject> byId = new Dictionary<int, PlaceableShipObject>();
        static float lookupTimer;
        static PlaceableShipObject Find(int id)
        {
            if ((lookupTimer -= Time.deltaTime) <= 0f || !byId.ContainsKey(id))
            {
                lookupTimer = 2f; byId.Clear();
                foreach (var p in Object.FindObjectsOfType<PlaceableShipObject>()) byId[p.unlockableID] = p;
            }
            byId.TryGetValue(id, out var o);
            return o;
        }

        /// <summary>At the Company: pieces stand where they were put. Anywhere else: they're hidden.</summary>
        static void Apply()
        {
            var decor = Store.S.CompanyDecor;
            if (decor.Count == 0) return;
            bool here = CompanyMapLoaded();
            foreach (var d in decor)
            {
                var p = Find(d.Id);
                if (p == null || p.parentObject == null) continue;
                if (Build != null && Build.InBuildMode && Build.placingObject == p) continue; // being moved right now
                var root = p.parentObject;
                root.enabled = !here;               // stop it following the ship while it's standing at the Company
                if (here) root.transform.SetPositionAndRotation(new Vector3(d.X, d.Y, d.Z), Quaternion.Euler(d.RX, d.RY, d.RZ));
                Show(root.gameObject, here);
            }
        }

        /// <summary>Hidden means fully gone on other moons: not drawn, not solid, no "Sit"/"Use" spots, no light, no sound.</summary>
        /// Showing again puts back exactly what was on before hiding: furniture has helper boxes that are meant to
        /// stay invisible (switching everything on showed a red box round the microwave).
        static readonly Dictionary<GameObject, List<(Component c, bool was)>> hiddenState = new Dictionary<GameObject, List<(Component, bool)>>();
        static void Show(GameObject go, bool on)
        {
            if (!on)
            {
                if (hiddenState.ContainsKey(go)) return; // already hidden
                var saved = new List<(Component, bool)>();
                foreach (var r in go.GetComponentsInChildren<Renderer>(true)) { saved.Add((r, r.enabled)); r.enabled = false; }
                foreach (var c in go.GetComponentsInChildren<Collider>(true)) { saved.Add((c, c.enabled)); c.enabled = false; }
                foreach (var l in go.GetComponentsInChildren<Light>(true)) { saved.Add((l, l.enabled)); l.enabled = false; }
                foreach (var a in go.GetComponentsInChildren<AudioSource>(true)) { saved.Add((a, a.mute)); a.mute = true; }
                hiddenState[go] = saved;
                return;
            }
            if (!hiddenState.TryGetValue(go, out var list)) return; // never hidden: leave it exactly as the game has it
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

        /// <summary>After any placement (it runs on every player's game): record or forget the piece's Company spot.</summary>
        public static void OnPlaced(PlaceableShipObject p)
        {
            if (p == null || p.parentObject == null) return;
            var t = p.parentObject.transform;
            var decor = Store.S.CompanyDecor;
            decor.RemoveAll(d => d.Id == p.unlockableID);
            if (Research.AtCompany && OutsideShip(t.position))
            {
                var e = t.eulerAngles;
                decor.Add(new DecorSpot { Id = p.unlockableID, X = t.position.x, Y = t.position.y, Z = t.position.z, RX = e.x, RY = e.y, RZ = e.z });
                Plugin.Log.LogInfo($"Decoration {p.unlockableID} placed at the Company: {t.position}");
            }
            else { p.parentObject.enabled = true; Show(p.parentObject.gameObject, true); }
            if (Net.IsHost) { Store.Save(); Net.BroadcastState(); }
        }

        public static void OnStored(int unlockableId)
        {
            var decor = Store.S.CompanyDecor;
            if (decor.RemoveAll(d => d.Id == unlockableId) == 0) return;
            var p = Find(unlockableId);
            if (p?.parentObject != null) { p.parentObject.enabled = true; Show(p.parentObject.gameObject, true); }
            if (Net.IsHost) { Store.Save(); Net.BroadcastState(); }
        }
    }

    internal class DecorSpot { public int Id; public float X, Y, Z, RX, RY, RZ; }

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
