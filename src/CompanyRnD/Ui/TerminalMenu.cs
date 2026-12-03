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
    /// <summary>A bench menu in Lethal Company's terminal style: near-black panel, orange text in the
    /// terminal's own font, 2 px square border, uppercase title over a rule, a left-aligned column of rows,
    /// and a footer of "Action : [KEY]" hints. The selected row is filled orange with black text and a '>'
    /// marker; disabled rows are 40% alpha. Arrows move, E/Enter choose; Esc, Tab or W/A/S/D close; mouse works too.</summary>
    internal static class TerminalMenu
    {
        internal class Row
        {
            public string Text;
            public Action OnChoose; // null = plain text, not selectable
            public bool Enabled = true;
            public bool Selectable => OnChoose != null;
        }

        class RowView { public GameObject Go; public Image Bg; public TextMeshProUGUI Text; }

        public static readonly Color Orange = new Color(1f, 0.42f, 0f, 1f);
        static GameObject canvasGo;
        static TextMeshProUGUI title, footer;
        static RectTransform bodyRoot;
        static readonly List<RowView> views = new List<RowView>();
        static TMP_FontAsset font;
        static int selected;
        static int openedFrame;
        static List<Row> rows = new List<Row>();
        static Func<List<Row>> build;
        static string header = "";
        static PlayerControllerB player;
        static bool typing; static string typed = ""; static Action<string> onTyped;
        const int VisibleRows = 14;       // what fits in the box
        static int scroll;                // first row shown
        static bool followSelection = true;

        public static bool IsOpen => canvasGo != null && canvasGo.activeSelf;

        public static void Open(PlayerControllerB p, string heading, Func<List<Row>> rowBuilder)
        {
            Ensure();
            player = p; header = heading; build = rowBuilder; selected = -1; typing = false; scroll = 0; followSelection = true;
            openedFrame = Time.frameCount;
            canvasGo.SetActive(true);
            p.disableLookInput = true; p.disableMoveInput = true; p.disableInteract = true;
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
            Refresh();
            selected = rows.FindIndex(r => r.Selectable);
            Refresh();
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

        public static void Update()
        {
            if (!IsOpen) return;
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
            var kb = Keyboard.current;
            if (kb == null) return;
            bool firstFrame = Time.frameCount == openedFrame; // the E that opened the menu shouldn't also choose

            if (typing)
            {
                if (kb.backspaceKey.wasPressedThisFrame && typed.Length > 0) typed = typed.Substring(0, typed.Length - 1);
                if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) { var t = typed; StopTyping(); onTyped?.Invoke(t); }
                else if (kb.escapeKey.wasPressedThisFrame || kb.tabKey.wasPressedThisFrame) StopTyping();
                Refresh();
                return;
            }

            // close: Tab, Esc (also the game's own menu key, whatever it's bound to), or start walking (W/A/S/D)
            bool walk = kb.wKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame;
            if (kb.tabKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame || MenuKeyPressed() || walk) { Close(); return; }
            if (kb.upArrowKey.wasPressedThisFrame) { Move(-1); followSelection = true; }
            if (kb.downArrowKey.wasPressedThisFrame) { Move(1); followSelection = true; }

            var mouse = Mouse.current;
            int hover = -1;
            if (mouse != null)
            {
                var mp = mouse.position.ReadValue();
                for (int i = 0; i < views.Count && scroll + i < rows.Count; i++)
                    if (views[i].Go.activeSelf && RectTransformUtility.RectangleContainsScreenPoint((RectTransform)views[i].Go.transform, mp, null)) { hover = scroll + i; break; }
                // the mouse wheel scrolls the list
                float wheel = mouse.scroll.ReadValue().y;
                if (wheel > 0.1f) { scroll--; followSelection = false; }
                else if (wheel < -0.1f) { scroll++; followSelection = false; }
                if (hover >= 0 && rows[hover].Selectable && mouse.delta.ReadValue().sqrMagnitude > 0.5f) selected = hover;
            }
            bool choose = !firstFrame && (kb.eKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame);
            if (mouse != null && mouse.leftButton.wasPressedThisFrame && hover >= 0 && rows[hover].Selectable) { selected = hover; choose = true; }
            if (choose && selected >= 0 && selected < rows.Count && rows[selected].Selectable && rows[selected].Enabled)
                rows[selected].OnChoose();
            if (IsOpen) Refresh();
        }

        static bool MenuKeyPressed()
        {
            try
            {
                var a = IngamePlayerSettings.Instance?.playerInput?.actions?.FindAction("OpenMenu");
                return a != null && a.WasPressedThisFrame();
            }
            catch { return false; }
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
            if (typing) { rows.Add(new Row { Text = "" }); rows.Add(new Row { Text = $"New name: {typed}_" }); }
            if (selected >= rows.Count || (selected >= 0 && !rows[selected].Selectable)) selected = rows.FindIndex(r => r.Selectable);
            title.text = header.ToUpperInvariant();
            // only VisibleRows fit in the box (the user, 2026-11-27: long menus overflowed): show a window that scrolls
            if (typing) scroll = rows.Count - VisibleRows;                       // the name being typed is at the bottom
            else if (followSelection && selected >= 0)
            {
                if (selected < scroll + 1) scroll = selected - 1;               // keep the line above in view (often its heading)
                if (selected >= scroll + VisibleRows) scroll = selected - VisibleRows + 1;
            }
            scroll = Mathf.Clamp(scroll, 0, Mathf.Max(0, rows.Count - VisibleRows));
            while (views.Count < VisibleRows) views.Add(MakeRow());
            for (int i = 0; i < views.Count; i++)
            {
                var v = views[i];
                int ri = scroll + i;
                if (ri >= rows.Count) { v.Go.SetActive(false); continue; }
                v.Go.SetActive(true);
                var r = rows[ri];
                var t = (r.Text ?? "").ToUpperInvariant();
                bool sel = r.Selectable && ri == selected && !typing;
                if (r.Selectable) t = (sel ? "> " : "  ") + t;
                v.Text.text = t;
                v.Bg.enabled = sel && r.Enabled;
                var c = sel && r.Enabled ? Color.black : Orange;
                if (!r.Enabled) c.a = 0.4f;
                v.Text.color = c;
            }
            int above = scroll, below = Mathf.Max(0, rows.Count - scroll - VisibleRows);
            string more = above > 0 || below > 0 ? $"     {(above > 0 ? $"^{above} " : "")}{(below > 0 ? $"v{below} " : "")}MORE" : "";
            footer.text = typing
                ? "SAVE : [ENTER]     CANCEL : [ESC]"
                : $"SELECT : [UP/DOWN]     CHOOSE : {Keys.Label("Interact", "E")}     CLOSE : [ESC]{more}";
        }

        // ---------------- canvas ----------------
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

            var term = UnityEngine.Object.FindObjectOfType<Terminal>();
            font = term?.screenText?.textComponent?.font;

            // about half the screen wide, 2 px border, black at ~88%
            var border = Panel(canvasGo.transform, "Border", Orange, new Vector2(1000, 700));
            var inner = Panel(border.transform, "Inner", new Color(0, 0, 0, 0.88f), new Vector2(996, 696));
            title = Text(inner.transform, "Title", 32, new Vector2(0, 300), new Vector2(940, 50));
            var rule = Panel(inner.transform, "Rule", Orange, new Vector2(940, 2)); rule.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 268);
            var bodyGo = new GameObject("Body", typeof(RectTransform));
            bodyGo.transform.SetParent(inner.transform, false);
            bodyRoot = bodyGo.GetComponent<RectTransform>();
            bodyRoot.sizeDelta = new Vector2(940, 520); bodyRoot.anchoredPosition = new Vector2(0, -6);
            var vl = bodyGo.AddComponent<VerticalLayoutGroup>();
            vl.childAlignment = TextAnchor.UpperLeft; vl.spacing = 2;
            vl.childControlWidth = true; vl.childControlHeight = true; vl.childForceExpandWidth = true; vl.childForceExpandHeight = false;
            var rule2 = Panel(inner.transform, "Rule2", Orange, new Vector2(940, 2)); rule2.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -282);
            footer = Text(inner.transform, "Footer", 22, new Vector2(0, -314), new Vector2(940, 36));
            canvasGo.SetActive(false);
        }

        static RowView MakeRow()
        {
            var go = new GameObject("Row", typeof(RectTransform));
            go.transform.SetParent(bodyRoot, false);
            var le = go.AddComponent<LayoutElement>(); le.minHeight = 34;
            var bg = go.AddComponent<Image>(); bg.color = Orange; bg.raycastTarget = false; bg.enabled = false;
            var t = Text(go.transform, "Text", 26, Vector2.zero, Vector2.zero);
            var rt = t.rectTransform; rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = new Vector2(8, 0); rt.offsetMax = new Vector2(-8, 0);
            t.alignment = TextAlignmentOptions.MidlineLeft;
            return new RowView { Go = go, Bg = bg, Text = t };
        }

        static GameObject Panel(Transform parent, string name, Color c, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<RectTransform>().sizeDelta = size;
            var img = go.GetComponent<Image>(); img.color = c; img.raycastTarget = false;
            return go;
        }

        static TextMeshProUGUI Text(Transform parent, string name, float size, Vector2 pos, Vector2 box)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>(); rt.sizeDelta = box; rt.anchoredPosition = pos;
            var t = go.AddComponent<TextMeshProUGUI>();
            if (font != null) t.font = font;
            t.fontSize = size; t.color = Orange; t.alignment = TextAlignmentOptions.Left; t.richText = true;
            t.enableWordWrapping = false; t.overflowMode = TextOverflowModes.Ellipsis; t.raycastTarget = false;
            return t;
        }
    }

    /// <summary>Key labels from the player's actual bindings, so rebinds show correctly: "[E]".</summary>
    internal static class Keys
    {
        public static string Label(string action, string fallback)
        {
            try
            {
                var a = IngamePlayerSettings.Instance?.playerInput?.actions?.FindAction(action);
                var s = a?.GetBindingDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions);
                if (!string.IsNullOrEmpty(s)) return $"[{s.Split('|')[0].Trim()}]";
            }
            catch { }
            return $"[{fallback}]";
        }
    }
}

namespace CompanyRnD
{
    /// <summary>While the robot menu is open: Esc closes it instead of opening the pause menu, and Space doesn't jump
    /// (the user, 2026-11-27). The game handles both keys before the mod's own update sees them.</summary>
    [HarmonyLib.HarmonyPatch(typeof(QuickMenuManager), nameof(QuickMenuManager.OpenQuickMenu))]
    internal static class MenuEscPatch
    {
        static bool Prefix()
        {
            if (!TerminalMenu.IsOpen) return true;
            TerminalMenu.Close();
            TestLog.Log("MENU", "esc_closed_robot_menu");
            return false;
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(GameNetcodeStuff.PlayerControllerB), "Jump_performed")]
    internal static class MenuJumpPatch
    {
        static bool Prefix() => !TerminalMenu.IsOpen;
    }

    [HarmonyLib.HarmonyPatch(typeof(GameNetcodeStuff.PlayerControllerB), "Crouch_performed")]
    internal static class MenuCrouchPatch
    {
        static bool Prefix() => !TerminalMenu.IsOpen;
    }
}
