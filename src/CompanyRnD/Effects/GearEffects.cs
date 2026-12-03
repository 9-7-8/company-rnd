using System.Collections.Generic;
using GameNetcodeStuff;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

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
}
