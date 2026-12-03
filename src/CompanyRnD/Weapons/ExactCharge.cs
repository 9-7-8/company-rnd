using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using HarmonyLib;
using LethalLib.Modules;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>A battery gun's exact charge, on the game of whoever is firing it. The game only syncs whole percentages, so after
    /// each shot it would lose the rest, or give it back: from cooldown level 8, the Turret SMG's shots were free (2026-11-29).
    /// The rounded charge comes back a moment later, or after more shots when you aren't the host. Any charge we sent
    /// recently is only that, so it's ignored. Anything else is real, such as charging it or someone else firing it.</summary>
    internal class ExactCharge
    {
        const float Recent = 3f, Near = 0.0055f; // seconds, and just over half a percent
        float exact = -1f;
        readonly System.Collections.Generic.List<(float at, float charge)> sent = new System.Collections.Generic.List<(float, float)>();

        /// <summary>The real charge, given what the battery says now.</summary>
        public float Now(float battery) => Now(battery, Time.time);
        internal float Now(float battery, float time)
        {
            if (exact < 0f) return battery;
            sent.RemoveAll(s => time - s.at > Recent);
            if (Mathf.Abs(battery - exact) <= Near) return exact;
            foreach (var s in sent) if (Mathf.Abs(battery - s.charge) < 0.001f) return exact;
            exact = -1f; sent.Clear(); // it's been charged, or used by someone else
            return battery;
        }

        /// <summary>A shot has left this much, and this percentage is being sent to everyone.</summary>
        public void Sent(float left, int percent) => Sent(left, percent, Time.time);
        internal void Sent(float left, int percent, float time) { exact = left; sent.Add((time, percent / 100f)); }
    }
}
