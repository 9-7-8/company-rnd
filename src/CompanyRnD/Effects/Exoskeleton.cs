using GameNetcodeStuff;
using HarmonyLib;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Hoarding Exoskeleton (the user, 2026-11-27: replaces the Hoarder Satchel; hoarding bug specimens feed a
    /// weight-reduction path). While the game updates a player, what they carry counts as lighter; the real weight is
    /// put back straight after, so picking up and dropping items keeps adding and subtracting the true amounts.</summary>
    [HarmonyPatch(typeof(PlayerControllerB), "Update")]
    internal static class Exoskeleton
    {
        public static float Mult(float l) => Mathf.Pow(0.85f, l); // share of the extra weight you still feel: lighter every level, never below zero

        static void Prefix(PlayerControllerB __instance, out (bool on, float real, float shown) __state)
        {
            __state = (false, 0f, 0f);
            if (__instance == null || !__instance.IsOwner || __instance.carryWeight <= 1f) return;
            float lvl = Effects.LevelOf(__instance, "exo");
            if (lvl <= 0) return;
            float real = __instance.carryWeight;
            float shown = 1f + (real - 1f) * Mult(lvl);
            __instance.carryWeight = shown;
            TestLog.Log("EXO", $"lvl={lvl} real_weight={real:0.00} feels={shown:0.00}", 10f);
            __state = (true, real, shown);
        }

        static bool EmptyHanded(PlayerControllerB p)
        {
            if (p.ItemOnlySlot != null) return false;
            if (p.ItemSlots != null) foreach (var s in p.ItemSlots) if (s != null) return false;
            return true;
        }

        static void Postfix(PlayerControllerB __instance, (bool on, float real, float shown) __state)
        {
            if (!__state.on || __instance == null) return;
            // the game emptied their hands during the update (dropping everything sets carryWeight to exactly 1): nothing is carried,
            // so nothing is put back (0.20.9; before, the lighter-feeling share stayed on as weight that wasn't there)
            if (__instance.carryWeight <= 1.0001f && EmptyHanded(__instance)) { __instance.carryWeight = 1f; return; }
            // anything picked up or dropped during the update changed the shown value: carry that change over
            __instance.carryWeight = Mathf.Clamp(__state.real + (__instance.carryWeight - __state.shown), 1f, 10f);
        }
    }
}
