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
        /// <summary>The level each short effect was used at (for its description; 0 = not known).</summary>
        static readonly Dictionary<string, float> timedLevel = new Dictionary<string, float>();
        public static void Start(string gearId, float seconds, float level = 0f)
        {
            timed.TryGetValue(gearId, out var until);
            timed[gearId] = Mathf.Max(until, Time.time + seconds);
            if (level > 0f) timedLevel[gearId] = level;
        }

        /// <summary>The key, pressed by the player. It says so on screen, so the list never goes away without a word (0.19.3).</summary>
        public static void Toggle()
        {
            hidden = !hidden; next = 0f;
            Plugin.Log.LogInfo($"Effects list {(hidden ? "hidden" : "shown")} with its key ({Plugin.Config2.EffectsKey.Value})");
            var key = Plugin.Config2.EffectsKey.Value.ToUpperInvariant();
            Tips.Show(hidden ? $"Effects list hidden. Show : [{key}]" : $"Effects list shown. Hide : [{key}]");
        }

        /// <summary>A game was loaded or joined (0.19.3, the owner: "on a reload, the effects are no longer listed"): the list
        /// shows again even if its key hid it earlier in this run of the game, and is redrawn at once.</summary>
        public static void SessionStart()
        {
            if (hidden) Plugin.Log.LogInfo("Effects list: shown again for this game (it was hidden with its key)");
            hidden = false; next = 0f; timed.Clear(); timedLevel.Clear();
        }

        /// <summary>Redraw on the next frame (the host's research arrived, or the save loaded).</summary>
        public static void Refresh() => next = 0f;

        public static void Tick(PlayerControllerB me)
        {
            if (me == null || me.isPlayerDead) timed.Clear();
            if (me == null || me.isPlayerDead || hidden || !Plugin.Config2.ShowEffects.Value || TerminalMenu.IsOpen || me.inTerminalMenu)
            { if (canvasGo != null) canvasGo.SetActive(false); next = 0f; return; }
            if (Time.time < next) return;
            next = Time.time + 0.25f;
            var entries = Entries(me);
            if (entries.Count == 0) { if (canvasGo != null) canvasGo.SetActive(false); return; }
            Ensure();
            canvasGo.SetActive(true);
            GameFont.Apply(text);
            bool details = Plugin.Config2.ShowEffectDetails.Value;
            // each effect: its name and time left, then (smaller, indented) what it means for you
            text.text = $"EFFECTS  [{Plugin.Config2.EffectsKey.Value.ToUpperInvariant()}]\n" + string.Join("\n", entries.Select(e =>
                details && !string.IsNullOrEmpty(e.detail) ? $"{e.line}\n<size=14><indent=12>{e.detail}</indent></size>" : e.line));
        }

        /// <summary>One line per effect: the ones running out soonest first.</summary>
        internal static List<string> Lines(PlayerControllerB me) => Entries(me).Select(e => e.line).ToList();

        /// <summary>Each effect's line (name and time left) and what it means for the player (5eu, 2026-12-07: "better
        /// descriptions of the implications of each effect, as part of the HUD").</summary>
        internal static List<(string line, string detail)> Entries(PlayerControllerB me)
        {
            var lines = new List<(string, string)>();
            var secs = timed.Where(t => t.Value > Time.time).Select(t => (id: t.Key, name: Catalog.Get(t.Key)?.Name ?? t.Key, left: t.Value - Time.time)).ToList();
            float cloak = Specimens.CloakLeft(me), cover = Specimens.CoverLeft(me);
            if (cloak > 0f) secs.Add(("cloak", Catalog.Get("cloak").Name, cloak));
            if (cover > 0f) secs.Add(("sporebomb cover", Catalog.Get("sporebomb").Name + " cover", cover));
            foreach (var s in secs.OrderBy(s => s.left))
            {
                timedLevel.TryGetValue(s.id, out var lvl);
                lines.Add(($"{s.name}: {Mathf.CeilToInt(s.left)} s", EffectText.Short(s.id, lvl)));
            }

            // one line for each: researched ones are permanent for the whole crew (the user, 2026-12-05); otherwise a kit's
            // effect from an old save, the strongest (the one that counts), then the longest lasting. Researched ones don't
            // depend on who you are (0.19.3: they used to wait for the player's name or Steam id)
            var key = Effects.PlayerKey(me);
            var mine = Kits.Passive.Where(g => Rules.On(g.Id) && !ShipUnlocks.IsShip(g.Id)) // 0.20.0: ship upgrades are on the ship, not on you
                .Select(g => (g, e: Effects.ResearchedLevel(g.Id) > 0 ? new ActiveEffect { GearId = g.Id, Permanent = true }
                    : key == null ? null : Effects.Affecting(key, g.Id).OrderByDescending(e => e.Level).ThenByDescending(Research.Lasting).FirstOrDefault()))
                .Where(x => x.e != null).OrderBy(x => Research.Lasting(x.e)).ThenBy(x => x.g.Name).ToList();
            foreach (var (g, e) in mine)
            {
                bool off = g.Id == "headlamp" && GearEffects.LampOff.Contains(me.playerClientId);
                // a researched one lasts the whole game, like most things, so it's just its name (her words 2026-12-20: "stuff
                // shouldn't say "permanent" since most of it is permanent by default"); only ones that run out say how long
                var left = Left(e);
                lines.Add(($"{g.Name}{(off ? " (off)" : "")}{(left.Length > 0 ? ": " + left : "")}", EffectText.Passive(g, Effects.LevelOf(me, g.Id), off)));
            }
            // other mods' lines (Api.AddEffectLine), e.g. Company Armor's worn armor (her ask 2026-12-20: "armor should show up as an effect on the left")
            foreach (var x in Extra.ToList())
            {
                string line = null, detail = null;
                try { line = x.Value.line?.Invoke(); detail = x.Value.detail?.Invoke(); }
                catch (System.Exception ex) { Plugin.Log.LogWarning($"Effects list: another mod's line '{x.Key}' failed and is left out: {ex.Message}"); Extra.Remove(x.Key); continue; }
                if (!string.IsNullOrEmpty(line)) lines.Add((line, detail));
            }
            return lines;
        }

        /// <summary>Lines other mods add (Api.AddEffectLine): id -> (line, detail), asked for each time the list is drawn.</summary>
        internal static readonly Dictionary<string, (System.Func<string> line, System.Func<string> detail)> Extra = new Dictionary<string, (System.Func<string>, System.Func<string>)>();

        /// <summary>How long it has left, or "" for one that lasts the whole game.</summary>
        internal static string Left(ActiveEffect e)
        {
            if (e.Permanent) return "";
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
            GameFont.Apply(text);
            text.fontSize = 18; text.color = TerminalMenu.Orange; text.alignment = TextAlignmentOptions.Left; text.raycastTarget = false;
            text.enableWordWrapping = true; text.overflowMode = TextOverflowModes.Overflow;
            // left edge, below the game's health figure (top left) and above chat (bottom left); the list grows down from its top
            var rt = text.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 0.5f); rt.pivot = new Vector2(0f, 1f);
            text.alignment = TextAlignmentOptions.TopLeft;
            rt.anchoredPosition = new Vector2(36f, 150f); rt.sizeDelta = new Vector2(440f, 400f);
        }
    }
}
