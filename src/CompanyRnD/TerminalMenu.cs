using System;
using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CompanyRnD
{
    /// <summary>A bench menu in Lethal Company's terminal style: black panel, orange caps text in the
    /// terminal's own font, square border, a '>' marker moved with W/S or the arrows, E/Enter to choose,
    /// Tab/Esc to close, key hints in the footer. Mouse hover and click also work.</summary>
    internal static class TerminalMenu
    {
        internal class Row
        {
            public string Text;
            public Action OnChoose; // null = plain text, not selectable
            public bool Enabled = true;
            public bool Selectable => OnChoose != null;
        }

        static readonly Color Orange = new Color(1f, 0.42f, 0f, 1f);
        static GameObject canvasGo;
        static TextMeshProUGUI title, footer;
        static RectTransform bodyRoot;
        static readonly List<TextMeshProUGUI> rowTexts = new List<TextMeshProUGUI>();
        static TMP_FontAsset font;
        static int selected;
        static int openedFrame;
        static List<Row> rows = new List<Row>();
        static Func<List<Row>> build;
        static string header = "";
        static PlayerControllerB player;
        // text entry (rename)
        static bool typing; static string typed = ""; static Action<string> onTyped;

        public static bool IsOpen => canvasGo != null && canvasGo.activeSelf;

        public static void Open(PlayerControllerB p, string heading, Func<List<Row>> rowBuilder)
        {
            Ensure();
            player = p; header = heading; build = rowBuilder; selected = -1; typing = false;
            openedFrame = Time.frameCount;
            canvasGo.SetActive(true);
            p.disableLookInput = true; p.disableMoveInput = true; p.disableInteract = true;
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
            Refresh();
            selected = rows.FindIndex(r => r.Selectable);
        }

        public static void Close()
        {
            if (!IsOpen) return;
            StopTyping();
            canvasGo.SetActive(false);
            if (player != null) { player.disableLookInput = false; player.disableMoveInput = false; player.disableInteract = false; }
            Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false;
            player = null;
        }

        public static void StartTyping(string start, Action<string> done)
        {
            typing = true; typed = start ?? ""; onTyped = done;
            Keyboard.current.onTextInput += OnChar;
        }

        static void StopTyping()
        {
            if (!typing) return;
            typing = false;
            Keyboard.current.onTextInput -= OnChar;
        }

        static void OnChar(char c)
        {
            if (!typing || char.IsControl(c)) return;
            if (typed.Length < 36) typed += c;
        }

        /// <summary>Call every frame while open.</summary>
        public static void Update()
        {
            if (!IsOpen) return;
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
            var kb = Keyboard.current;
            if (kb == null) return;
            bool firstFrame = Time.frameCount == openedFrame; // the E that opened the menu shouldn't choose too

            if (typing)
            {
                if (kb.backspaceKey.wasPressedThisFrame && typed.Length > 0) typed = typed.Substring(0, typed.Length - 1);
                if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) { var t = typed; StopTyping(); onTyped?.Invoke(t); }
                else if (kb.escapeKey.wasPressedThisFrame || kb.tabKey.wasPressedThisFrame) StopTyping();
                Refresh();
                return;
            }

            if (kb.tabKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame) { Close(); return; }
            if (kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame) Move(-1);
            if (kb.sKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame) Move(1);

            // mouse: hover selects, click chooses
            var mouse = Mouse.current;
            int hover = -1;
            if (mouse != null)
            {
                var mp = mouse.position.ReadValue();
                for (int i = 0; i < rows.Count && i < rowTexts.Count; i++)
                    if (rowTexts[i].gameObject.activeSelf && RectTransformUtility.RectangleContainsScreenPoint(rowTexts[i].rectTransform, mp, null)) { hover = i; break; }
                if (hover >= 0 && rows[hover].Selectable && mouse.delta.ReadValue().sqrMagnitude > 0.5f) selected = hover;
            }
            bool choose = !firstFrame && (kb.eKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame);
            if (mouse != null && mouse.leftButton.wasPressedThisFrame && hover >= 0 && rows[hover].Selectable) { selected = hover; choose = true; }
            if (choose && selected >= 0 && selected < rows.Count && rows[selected].Selectable && rows[selected].Enabled)
                rows[selected].OnChoose();
            if (IsOpen) Refresh();
        }

        static void Move(int dir)
        {
            if (rows.Count == 0) return;
            int i = selected;
            for (int n = 0; n < rows.Count; n++)
            {
                i = (i + dir + rows.Count) % rows.Count;
                if (rows[i].Selectable) { selected = i; return; }
            }
        }

        static void Refresh()
        {
            rows = build?.Invoke() ?? new List<Row>();
            if (typing) { rows.Add(new Row { Text = "" }); rows.Add(new Row { Text = $"NEW NAME: {typed}_" }); }
            if (selected >= rows.Count || (selected >= 0 && !rows[selected].Selectable)) selected = rows.FindIndex(r => r.Selectable);
            title.text = header.ToUpperInvariant();
            while (rowTexts.Count < rows.Count) rowTexts.Add(Text(bodyRoot, "Row", font, 24, Vector2.zero, new Vector2(940, 30), TextAlignmentOptions.TopLeft));
            for (int i = 0; i < rowTexts.Count; i++)
            {
                var tx = rowTexts[i];
                if (i >= rows.Count) { tx.gameObject.SetActive(false); continue; }
                tx.gameObject.SetActive(true);
                var r = rows[i];
                var t = (r.Text ?? "").ToUpperInvariant();
                if (r.Selectable)
                {
                    bool sel = i == selected && !typing;
                    t = (sel ? "> " : "  ") + t;
                    if (!r.Enabled) t = $"<alpha=#66>{t}</alpha>";
                    else if (sel) t = $"<mark=#FF6A0033>{t}</mark>";
                }
                tx.text = t;
            }
            footer.text = typing ? "TYPE A NAME   [ENTER] SAVE   [ESC] CANCEL"
                                 : "[W/S] SELECT   [E] CHOOSE   [TAB] CLOSE";
        }

        // ---------------- build the canvas once ----------------
        static void Ensure()
        {
            if (canvasGo != null) return;
            canvasGo = new GameObject("CompanyRnD.Menu");
            UnityEngine.Object.DontDestroyOnLoad(canvasGo);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 500;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920, 1080); scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            // the terminal's font, so it matches (falls back to TMP's default)
            var term = UnityEngine.Object.FindObjectOfType<Terminal>();
            font = term?.screenText?.textComponent?.font;

            // 2 px orange border, then black at ~85%
            var border = Panel(canvasGo.transform, "Border", Orange, new Vector2(1000, 700));
            var inner = Panel(border.transform, "Inner", new Color(0, 0, 0, 0.88f), new Vector2(996, 696));
            title = Text(inner.transform, "Title", font, 34, new Vector2(0, 300), new Vector2(940, 50), TextAlignmentOptions.Left);
            var rule = Panel(inner.transform, "Rule", Orange, new Vector2(940, 2)); rule.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 268);
            var bodyGo = new GameObject("Body", typeof(RectTransform));
            bodyGo.transform.SetParent(inner.transform, false);
            bodyRoot = bodyGo.GetComponent<RectTransform>();
            bodyRoot.sizeDelta = new Vector2(940, 540); bodyRoot.anchoredPosition = new Vector2(0, -10);
            var vl = bodyGo.AddComponent<VerticalLayoutGroup>();
            vl.childAlignment = TextAnchor.UpperLeft; vl.spacing = 4;
            vl.childControlWidth = true; vl.childControlHeight = true; vl.childForceExpandWidth = true; vl.childForceExpandHeight = false;
            footer = Text(inner.transform, "Footer", font, 20, new Vector2(0, -315), new Vector2(940, 34), TextAlignmentOptions.Left);
            footer.color = new Color(Orange.r, Orange.g, Orange.b, 0.7f);
            canvasGo.SetActive(false);
        }

        static GameObject Panel(Transform parent, string name, Color c, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<RectTransform>().sizeDelta = size;
            var img = go.GetComponent<Image>(); img.color = c; img.raycastTarget = false;
            return go;
        }

        static TextMeshProUGUI Text(Transform parent, string name, TMP_FontAsset font, float size, Vector2 pos, Vector2 box, TextAlignmentOptions align)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>(); rt.sizeDelta = box; rt.anchoredPosition = pos;
            var t = go.AddComponent<TextMeshProUGUI>();
            if (font != null) t.font = font;
            t.fontSize = size; t.color = Orange; t.alignment = align; t.richText = true;
            t.enableWordWrapping = true; t.overflowMode = TextOverflowModes.Truncate; t.raycastTarget = false;
            return t;
        }
    }
}
