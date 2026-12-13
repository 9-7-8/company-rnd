using System.Collections.Generic;
using GameNetcodeStuff;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CompanyRnD
{
    /// <summary>0.19.3 (the owner, 2026-12-12: "looking at our CRD research bots should pop their names up above their heads"):
    /// look at a research robot (crosshair on it or its bench, within about 4 m) and its name shows above its head, with what
    /// it's working on under it. Each player's own screen only; it fades in, and out again when you look away. In the
    /// style book's look: the terminal font, in capitals, in the orange. [Interface] RobotNames turns it off.</summary>
    internal static class RobotNames
    {
        const float Reach = 4f, Radius = 0.45f, FadePerSecond = 5f;
        static GameObject canvasGo;
        static readonly List<TextMeshProUGUI> labels = new List<TextMeshProUGUI>();
        static readonly List<float> shown = new List<float>();   // 0..1, per robot
        static readonly HashSet<string> logged = new HashSet<string>();
        static bool wasAtBase;

        /// <summary>The robot the player looks at now, or -1 (for the self-test).</summary>
        internal static int Looking { get; private set; } = -1;
        /// <summary>How far robot i's name has faded in (0 hidden, 1 fully shown), and what it says (for the self-test).</summary>
        internal static float Shown(int i) => i >= 0 && i < shown.Count ? shown[i] : 0f;
        internal static string Text(int i) => i >= 0 && i < labels.Count && labels[i] != null && labels[i].gameObject.activeSelf ? labels[i].text : null;

        public static void Tick(PlayerControllerB me, bool atBase)
        {
            if (atBase != wasAtBase) { wasAtBase = atBase; logged.Clear(); }
            var cam = me != null ? me.gameplayCamera : null;
            bool on = atBase && cam != null && !me.isPlayerDead && Plugin.Config2.RobotNames.Value && !TerminalMenu.IsOpen && !me.inTerminalMenu;
            int n = on ? Mathf.Min(Stations.All.Count, Store.S.Robots.Count) : 0;
            Looking = on ? LookedAt(cam.transform, n) : -1;
            if (Looking >= 0)
            {
                var name = Store.S.Robots[Looking].Name;
                if (logged.Add(name)) Plugin.Log.LogInfo($"Robot name shown: {name} ({Status(Store.S.Robots[Looking])})");
            }

            bool any = false;
            while (shown.Count < n) shown.Add(0f);
            for (int i = 0; i < shown.Count; i++)
            {
                shown[i] = i < n ? Mathf.MoveTowards(shown[i], i == Looking ? 1f : 0f, Time.deltaTime * FadePerSecond) : 0f;
                any |= shown[i] > 0f;
            }
            if (!any) { if (canvasGo != null) canvasGo.SetActive(false); return; }

            Ensure();
            canvasGo.SetActive(true);
            for (int i = 0; i < Mathf.Max(n, labels.Count); i++)
            {
                var label = Label(i);
                var st = i < n ? Stations.All[i] : null;
                if (st == null || st.Root == null || !st.Root.activeInHierarchy || shown[i] <= 0f) { label.gameObject.SetActive(false); continue; }
                var vp = cam.WorldToViewportPoint(Top(st));
                if (vp.z <= 0f) { label.gameObject.SetActive(false); continue; }
                label.gameObject.SetActive(true);
                GameFont.Apply(label);
                var rt = label.rectTransform;
                rt.anchorMin = rt.anchorMax = new Vector2(vp.x, vp.y);
                var robot = Store.S.Robots[i];
                label.text = $"{(robot.Name ?? "").ToUpperInvariant()}\n<size=16>{Status(robot).ToUpperInvariant()}</size>";
                label.alpha = shown[i];
            }
        }

        /// <summary>The second line: what the robot is doing.</summary>
        internal static string Status(Robot r)
        {
            var pr = r.Current;
            if (pr != null)
            {
                if (pr.Track == "repair") return pr.Done ? "Repair finished: confirm at the bench" : "Repairing a broken robot";
                var g = Catalog.Get(pr.GearId);
                var what = g != null ? $"{g.Name} ({Research.TrackName(pr.Track)})" : pr.InputItem;
                return pr.Done ? $"Finished: {what}" : $"Researching {what}";
            }
            if (r.Making != null) return $"Making {Catalog.Get(r.Making.GearId)?.Name ?? r.Making.GearId}";
            return "Idle";
        }

        /// <summary>Just above the robot's head (the head bone; a placeholder station has none).</summary>
        static Vector3 Top(Stations.Station st) =>
            (st.Head != null ? st.Head.position : st.Root.transform.position + Vector3.up * 1.6f) + Vector3.up * 0.45f;

        /// <summary>The robot whose body or bench the crosshair is on, nearest first, within reach and in plain view.</summary>
        static int LookedAt(Transform cam, int n)
        {
            var ray = new Ray(cam.position, cam.forward);
            int best = -1; float bestT = Reach;
            for (int i = 0; i < n; i++)
            {
                var st = Stations.All[i];
                if (st.Root == null || !st.Root.activeInHierarchy) continue;
                float t = float.MaxValue;
                if (st.BenchCol != null && st.BenchCol.Raycast(ray, out var hit, Reach)) t = hit.distance;
                // the robot itself: a short upright line from its head down through its body
                var head = st.Head != null ? st.Head.position : st.Root.transform.position + Vector3.up * 1.6f;
                for (float down = 0f; down <= 1.2f; down += 0.3f)
                {
                    var pt = head - Vector3.up * down;
                    float along = Vector3.Dot(pt - ray.origin, ray.direction);
                    if (along <= 0f || along > Reach) continue;
                    if ((ray.origin + ray.direction * along - pt).sqrMagnitude <= Radius * Radius && InView(cam.position, pt, st.Root.transform))
                        t = Mathf.Min(t, along);
                }
                if (t < bestT) { bestT = t; best = i; }
            }
            return best;
        }

        /// <summary>Nothing but the station itself between the camera and this point (walls, crates, the ship).</summary>
        static bool InView(Vector3 from, Vector3 to, Transform station)
        {
            var mask = StartOfRound.Instance != null ? StartOfRound.Instance.collidersAndRoomMaskAndDefault : Physics.DefaultRaycastLayers;
            foreach (var h in Physics.RaycastAll(from, to - from, Vector3.Distance(from, to), mask, QueryTriggerInteraction.Ignore))
                if (h.transform != null && !h.transform.IsChildOf(station)) return false;
            return true;
        }

        static TextMeshProUGUI Label(int i)
        {
            while (labels.Count <= i)
            {
                var go = new GameObject($"Robot{labels.Count}", typeof(RectTransform));
                go.transform.SetParent(canvasGo.transform, false);
                var t = go.AddComponent<TextMeshProUGUI>();
                GameFont.Apply(t);
                t.fontSize = 24; t.color = TerminalMenu.Orange; t.alignment = TextAlignmentOptions.Bottom; t.raycastTarget = false;
                t.enableWordWrapping = false; t.overflowMode = TextOverflowModes.Overflow;
                var rt = t.rectTransform;
                rt.pivot = new Vector2(0.5f, 0f); rt.sizeDelta = new Vector2(600f, 80f); rt.anchoredPosition = Vector2.zero;
                go.SetActive(false);
                labels.Add(t);
            }
            return labels[i];
        }

        static void Ensure()
        {
            if (canvasGo != null) return;
            labels.Clear();
            canvasGo = new GameObject("CompanyRnD.RobotNames");
            Object.DontDestroyOnLoad(canvasGo);
            var canvas = canvasGo.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 80;
            var scaler = canvasGo.AddComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920, 1080);
        }
    }
}
