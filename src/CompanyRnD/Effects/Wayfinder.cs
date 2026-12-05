using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;

namespace CompanyRnD
{
    // ---------------- Wayfinder: a compass bar along the top of the screen pointing at the exits ----------------
    internal static class Wayfinder
    {
        const float HalfWidth = 320f, HalfAngle = 90f;
        static GameObject canvasGo;
        static RectTransform bar;
        static readonly List<TextMeshProUGUI> marks = new List<TextMeshProUGUI>();
        static EntranceTeleport[] doors = new EntranceTeleport[0];
        static float doorTimer;

        public static void Update()
        {
            var me = GameNetworkManager.Instance?.localPlayerController;
            float lvl = me != null && !me.isPlayerDead && StartOfRound.Instance != null && !StartOfRound.Instance.inShipPhase && !Research.AtCompany
                ? Effects.LevelOf(me, "wayfinder") : 0;
            if (lvl <= 0) { if (canvasGo != null) canvasGo.SetActive(false); return; }
            Ensure();
            canvasGo.SetActive(true);
            if ((doorTimer -= Time.deltaTime) <= 0f) { doorTimer = 3f; doors = Object.FindObjectsOfType<EntranceTeleport>(); }

            var cam = me.gameplayCamera.transform;
            var fwd = Vector3.ProjectOnPlane(cam.forward, Vector3.up);
            // inside the building you want the doors out; outside, the doors in
            var targets = doors.Where(d => d != null && d.isEntranceToBuilding != me.isInsideFactory && (lvl >= 2 || d.entranceId == 0)).ToList();
            int i = 0;
            foreach (var d in targets)
            {
                var to = Vector3.ProjectOnPlane(d.transform.position - cam.position, Vector3.up);
                float ang = Vector3.SignedAngle(fwd, to, Vector3.up);
                if (Mathf.Abs(ang) > HalfAngle) continue;
                if (i >= marks.Count) marks.Add(Mark());
                var t = marks[i++];
                GameFont.Apply(t); // made before the font could be found: fix it now
                t.gameObject.SetActive(true);
                t.rectTransform.anchoredPosition = new Vector2(ang / HalfAngle * HalfWidth, 0);
                string label = d.entranceId == 0 ? "MAIN" : "EXIT";
                t.text = lvl >= 3 ? $"v\n{label}\n{Mathf.RoundToInt(to.magnitude)}m" : $"v\n{label}";
            }
            for (; i < marks.Count; i++) marks[i].gameObject.SetActive(false);
        }

        static void Ensure()
        {
            if (canvasGo != null) return;
            canvasGo = new GameObject("CompanyRnD.Wayfinder");
            Object.DontDestroyOnLoad(canvasGo);
            var canvas = canvasGo.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 100;
            var scaler = canvasGo.AddComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920, 1080);
            var go = new GameObject("Bar", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(canvasGo.transform, false);
            bar = go.GetComponent<RectTransform>();
            bar.anchorMin = bar.anchorMax = new Vector2(0.5f, 1f); bar.pivot = new Vector2(0.5f, 1f);
            bar.anchoredPosition = new Vector2(0, -24); bar.sizeDelta = new Vector2(HalfWidth * 2, 2);
            go.GetComponent<Image>().color = new Color(TerminalMenu.Orange.r, TerminalMenu.Orange.g, TerminalMenu.Orange.b, 0.6f);
        }

#if DEBUG
        /// <summary>For the self-test: makes the bar and one mark if there are none yet, and returns the marks.</summary>
        internal static List<TextMeshProUGUI> TestMarks()
        {
            Ensure();
            if (marks.Count == 0) marks.Add(Mark());
            foreach (var m in marks) GameFont.Apply(m);
            return marks;
        }
#endif

        static TextMeshProUGUI Mark()
        {
            var go = new GameObject("Mark", typeof(RectTransform));
            go.transform.SetParent(bar, false);
            var t = go.AddComponent<TextMeshProUGUI>();
            GameFont.Apply(t); // the terminal font even on a moon, where no terminal is in view (STYLEBOOK.md)
            t.fontSize = 18; t.color = TerminalMenu.Orange; t.alignment = TextAlignmentOptions.Top; t.raycastTarget = false;
            t.rectTransform.sizeDelta = new Vector2(120, 80); t.rectTransform.pivot = new Vector2(0.5f, 1f);
            return t;
        }
    }
}
