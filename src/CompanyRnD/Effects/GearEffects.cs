using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;

namespace CompanyRnD
{
    /// <summary>The passive gear beyond Featherfall and Plating: Hushed Steps, Low Profile, Headlamp, Wayfinder,
    /// Fog Vision and Float Vest. Each works only for the player who bought it (TECH-TREE L7).</summary>
    internal static class GearEffects
    {
        public static float HushedMult(float l) => Mathf.Pow(0.75f, l);          // how far enemies hear you
        public static float LowProfileMult(float l) => Mathf.Pow(0.8f, l); // how far enemies see you (no floor: no cap)
        public static float FogMult(float l) => 1f + 1.5f * l;                    // how much thinner the fog is
        public static float FloatMult(float l) => Mathf.Pow(0.6f, l);             // how fast you sink and run out of air

        static PlayerControllerB Local => GameNetworkManager.Instance?.localPlayerController;

        /// <summary>Called every frame (after animation) from the Runner, everywhere, not only at the Company.</summary>
        public static void Tick()
        {
            Headlamps();
            Wayfinder.Update();
            FogVision();
            FloatVest();
        }

        // ---------------- Headlamp: a hands-free light on your head, seen by everyone ----------------
        static readonly Dictionary<PlayerControllerB, Light> lamps = new Dictionary<PlayerControllerB, Light>();
        /// <summary>Players who switched their Headlamp off (the user, 2026-11-27: needs an on/off key). Everyone's game knows.</summary>
        public static readonly HashSet<ulong> LampOff = new HashSet<ulong>();

        /// <summary>Local: the headlamp key was pressed.</summary>
        public static void ToggleLamp(PlayerControllerB me)
        {
            bool turnOff = !LampOff.Contains(me.playerClientId);
            Net.Send(new Request { Type = "lamp", Slot = (int)me.playerClientId, Value = turnOff ? 0 : 1 });
            TestLog.Log("HEADLAMP", $"toggle on={!turnOff}");
        }
        public static void SetLamp(ulong clientId, bool on) { if (on) LampOff.Remove(clientId); else LampOff.Add(clientId); }
        static void Headlamps()
        {
            var players = StartOfRound.Instance?.allPlayerScripts;
            if (players == null) return;
            foreach (var pl in players)
            {
                if (pl == null) continue;
                float lvl = pl.isPlayerControlled && !pl.isPlayerDead ? Effects.LevelOf(pl, "headlamp") : 0;
                lamps.TryGetValue(pl, out var lamp);
                if (lvl <= 0 || LampOff.Contains(pl.playerClientId)) { if (lamp != null) lamp.enabled = false; continue; }
                if (lamp == null)
                {
                    // copy the game's own helmet light (already set up for its lighting), so it looks like a flashlight
                    var src = pl.allHelmetLights != null && pl.allHelmetLights.Length > 0 ? pl.allHelmetLights[0] : pl.helmetLight;
                    if (src == null || pl.gameplayCamera == null) continue;
                    lamp = Object.Instantiate(src.gameObject, pl.gameplayCamera.transform).GetComponent<Light>();
                    lamp.name = "CompanyRnD.Headlamp";
                    lamp.transform.localPosition = new Vector3(0f, 0.15f, 0.1f);
                    lamp.transform.localRotation = Quaternion.identity;
                    lamps[pl] = lamp;
                    lamp.gameObject.SetActive(true);
                }
                lamp.enabled = true;
                lamp.range = 14f + 5f * lvl;
                lamp.spotAngle = Mathf.Min(90f, 55f + 8f * lvl);
            }
        }

        // ---------------- Fog Vision: the fog is thinner, for you only ----------------
        static readonly Dictionary<Object, float> fogOriginal = new Dictionary<Object, float>();
        static float fogTimer, fogApplied;
        static void FogVision()
        {
            var me = Local;
            float lvl = me != null && !me.isPlayerDead && !Research.AtCompany ? Effects.LevelOf(me, "fogvision") : 0;
            if ((fogTimer -= Time.deltaTime) > 0f && lvl == fogApplied) return;
            fogTimer = 2f;
            if (lvl == 0) { RestoreFog(); fogApplied = 0; return; }
            float mult = FogMult(lvl);
            foreach (var f in Object.FindObjectsOfType<LocalVolumetricFog>())
            {
                if (!fogOriginal.ContainsKey(f)) fogOriginal[f] = f.parameters.meanFreePath;
                f.parameters.meanFreePath = fogOriginal[f] * mult;
            }
            foreach (var v in Object.FindObjectsOfType<Volume>())
            {
                if (v.sharedProfile == null || !v.sharedProfile.TryGet<Fog>(out var fog)) continue;
                if (!fogOriginal.ContainsKey(fog)) fogOriginal[fog] = fog.meanFreePath.value;
                fog.meanFreePath.value = fogOriginal[fog] * mult;
            }
            fogApplied = lvl;
        }
        static void RestoreFog()
        {
            foreach (var kv in fogOriginal)
            {
                if (kv.Key is LocalVolumetricFog f && f != null) f.parameters.meanFreePath = kv.Value;
                else if (kv.Key is Fog fog && fog != null) fog.meanFreePath.value = kv.Value;
            }
            fogOriginal.Clear();
        }

        // ---------------- Float Vest: sink more slowly in quicksand and water, run out of air more slowly ----------------
        static float lastSink = -1f, lastAir = -1f;
        static void FloatVest()
        {
            var me = Local;
            if (me == null || me.isPlayerDead) { lastSink = lastAir = -1f; return; }
            float lvl = Effects.LevelOf(me, "floatvest");
            if (lvl > 0)
            {
                float m = FloatMult(lvl);
                if (lastSink >= 0f && me.sinkingValue > lastSink) me.sinkingValue = lastSink + (me.sinkingValue - lastSink) * m;
                if (lastAir >= 0f && StartOfRound.Instance.drowningTimer < lastAir) StartOfRound.Instance.drowningTimer = lastAir - (lastAir - StartOfRound.Instance.drowningTimer) * m;
            }
            lastSink = me.sinkingValue; lastAir = StartOfRound.Instance.drowningTimer;
        }
    }

    // ---------------- Hushed Steps: noises you make reach less far ----------------
    [HarmonyPatch(typeof(RoundManager), nameof(RoundManager.PlayAudibleNoise))]
    internal static class HushedStepsPatch
    {
        static void Prefix(Vector3 noisePosition, ref float noiseRange, ref float noiseLoudness)
        {
            var players = StartOfRound.Instance?.allPlayerScripts;
            if (players == null) return;
            foreach (var pl in players)
            {
                if (pl == null || !pl.isPlayerControlled || (pl.transform.position - noisePosition).sqrMagnitude > 2.25f) continue;
                float lvl = Effects.LevelOf(pl, "hushed");
                if (lvl <= 0) return;
                float m = GearEffects.HushedMult(lvl);
                noiseRange *= m; noiseLoudness *= m;
                return;
            }
        }
    }

    // ---------------- Low Profile: enemies have to be closer to see you ----------------
    [HarmonyPatch(typeof(EnemyAI))]
    internal static class LowProfilePatch
    {
        static bool Hidden(EnemyAI ai, PlayerControllerB pl, int range)
        {
            if (pl == null) return false;
            if (Specimens.Unseen(pl)) { TestLog.Log("UNSEEN", $"enemy={TestLog.E(ai)} ignored_player={pl.playerClientId} (cloak or spore cloud)", 2f, "unseen" + ai.NetworkObjectId); return true; }
            float lvl = Effects.LevelOf(pl, "lowprofile");
            if (lvl <= 0) return false;
            var eye = ai.eye != null ? ai.eye.position : ai.transform.position;
            return Vector3.Distance(eye, pl.gameplayCamera.transform.position) > range * GearEffects.LowProfileMult(lvl);
        }

        [HarmonyPostfix, HarmonyPatch(nameof(EnemyAI.CheckLineOfSightForPlayer))]
        static void One(EnemyAI __instance, int range, ref PlayerControllerB __result)
        { if (Hidden(__instance, __result, range)) __result = null; }

        [HarmonyPostfix, HarmonyPatch(nameof(EnemyAI.CheckLineOfSightForClosestPlayer))]
        static void Closest(EnemyAI __instance, int range, ref PlayerControllerB __result)
        { if (Hidden(__instance, __result, range)) __result = null; }

        [HarmonyPostfix, HarmonyPatch(nameof(EnemyAI.GetAllPlayersInLineOfSightNonAlloc),
            new[] { typeof(PlayerControllerB[]), typeof(float), typeof(int), typeof(Transform), typeof(float), typeof(int) })]
        static void AllNonAlloc(EnemyAI __instance, PlayerControllerB[] playersArray, int range, ref int __result)
        {
            if (playersArray == null || __result <= 0) return;
            int n = 0;
            for (int i = 0; i < __result && i < playersArray.Length; i++)
                if (!Hidden(__instance, playersArray[i], range)) playersArray[n++] = playersArray[i];
            for (int i = n; i < __result && i < playersArray.Length; i++) playersArray[i] = null;
            __result = n;
        }

        [HarmonyPostfix, HarmonyPatch(nameof(EnemyAI.GetAllPlayersInLineOfSight))]
        static void All(EnemyAI __instance, int range, ref PlayerControllerB[] __result)
        {
            if (__result == null) return;
            var kept = __result.Where(p => !Hidden(__instance, p, range)).ToArray();
            __result = kept.Length > 0 ? kept : null;
        }
    }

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

        static TextMeshProUGUI Mark()
        {
            var go = new GameObject("Mark", typeof(RectTransform));
            go.transform.SetParent(bar, false);
            var t = go.AddComponent<TextMeshProUGUI>();
            var font = Object.FindObjectOfType<Terminal>()?.screenText?.textComponent?.font;
            if (font != null) t.font = font;
            t.fontSize = 18; t.color = TerminalMenu.Orange; t.alignment = TextAlignmentOptions.Top; t.raycastTarget = false;
            t.rectTransform.sizeDelta = new Vector2(120, 80); t.rectTransform.pivot = new Vector2(0.5f, 1f);
            return t;
        }
    }
}
