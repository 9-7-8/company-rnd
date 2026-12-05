using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CompanyRnD
{
    /// <summary>A list on the left of the screen of the mod's effects on you now, and how long each has left: seconds for
    /// short ones, otherwise moons or quotas (the user, 2026-11-28). A key hides it until it's pressed again (or the game
    /// restarts); the config hides it for good or changes the key.</summary>
    internal static class EffectsHud
    {
        static bool hidden;
        static GameObject canvasGo;
        static TextMeshProUGUI text;
        static float next;

        /// <summary>Short effects you started (gear id -> Time.time when it ends).</summary>
        static readonly Dictionary<string, float> timed = new Dictionary<string, float>();
        public static void Start(string gearId, float seconds)
        {
            timed.TryGetValue(gearId, out var until);
            timed[gearId] = Mathf.Max(until, Time.time + seconds);
        }

        public static void Toggle() { hidden = !hidden; next = 0f; TestLog.Log("HUD", $"effects_hidden={hidden}"); }

        public static void Tick(PlayerControllerB me)
        {
            if (me == null || me.isPlayerDead) timed.Clear();
            if (me == null || me.isPlayerDead || hidden || !Plugin.Config2.ShowEffects.Value || TerminalMenu.IsOpen || me.inTerminalMenu)
            { if (canvasGo != null) canvasGo.SetActive(false); next = 0f; return; }
            if (Time.time < next) return;
            next = Time.time + 0.25f;
            var lines = Lines(me);
            if (lines.Count == 0) { if (canvasGo != null) canvasGo.SetActive(false); return; }
            Ensure();
            canvasGo.SetActive(true);
            text.text = $"EFFECTS  [{Plugin.Config2.EffectsKey.Value.ToUpperInvariant()}]\n" + string.Join("\n", lines);
        }

        /// <summary>One line per effect: the ones running out soonest first.</summary>
        internal static List<string> Lines(PlayerControllerB me)
        {
            var lines = new List<string>();
            var secs = timed.Where(t => t.Value > Time.time).Select(t => (name: Catalog.Get(t.Key)?.Name ?? t.Key, left: t.Value - Time.time)).ToList();
            float cloak = Specimens.CloakLeft(me), cover = Specimens.CoverLeft(me);
            if (cloak > 0f) secs.Add((Catalog.Get("cloak").Name, cloak));
            if (cover > 0f) secs.Add((Catalog.Get("sporebomb").Name + " cover", cover));
            foreach (var s in secs.OrderBy(s => s.left)) lines.Add($"{s.name}: {Mathf.CeilToInt(s.left)} s");

            var key = Effects.PlayerKey(me);
            if (key == null) return lines;
            // one line for each: researched ones are permanent for the whole crew (the user, 2026-12-05); otherwise a kit's
            // effect from an old save, the strongest (the one that counts), then the longest lasting
            var mine = Kits.Passive.Where(g => Rules.On(g.Id))
                .Select(g => (g, e: Effects.ResearchedLevel(g.Id) > 0 ? new ActiveEffect { GearId = g.Id, Permanent = true }
                    : Effects.Affecting(key, g.Id).OrderByDescending(e => e.Level).ThenByDescending(Research.Lasting).FirstOrDefault()))
                .Where(x => x.e != null).OrderBy(x => Research.Lasting(x.e)).ThenBy(x => x.g.Name).ToList();
            foreach (var (g, e) in mine)
            {
                bool off = g.Id == "headlamp" && GearEffects.LampOff.Contains(me.playerClientId);
                lines.Add($"{g.Name}{(off ? " (off)" : "")}: {Left(e)}");
            }
            return lines;
        }

        internal static string Left(ActiveEffect e)
        {
            if (e.Permanent) return "permanent";
            if (e.UntilQuota >= 0)
            {
                int q = Mathf.Max(1, e.UntilQuota - Store.S.NextDeadline + 1); // 1: ends at the next deadline
                return q == 1 ? "1 quota left" : $"{q} quotas left";
            }
            return e.MoonsLeft == 1 ? "1 moon left" : $"{e.MoonsLeft} moons left";
        }

        static void Ensure()
        {
            if (canvasGo != null) return;
            canvasGo = new GameObject("CompanyRnD.Effects");
            Object.DontDestroyOnLoad(canvasGo);
            var canvas = canvasGo.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 90;
            var scaler = canvasGo.AddComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920, 1080);
            var go = new GameObject("List", typeof(RectTransform));
            go.transform.SetParent(canvasGo.transform, false);
            text = go.AddComponent<TextMeshProUGUI>();
            var font = Object.FindObjectOfType<Terminal>()?.screenText?.textComponent?.font;
            if (font != null) text.font = font;
            text.fontSize = 18; text.color = TerminalMenu.Orange; text.alignment = TextAlignmentOptions.Left; text.raycastTarget = false;
            // left edge, half way up: between the game's health (top left) and chat (bottom left)
            var rt = text.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 0.5f);
            rt.anchoredPosition = new Vector2(36f, 40f); rt.sizeDelta = new Vector2(420f, 380f);
        }
    }
}
