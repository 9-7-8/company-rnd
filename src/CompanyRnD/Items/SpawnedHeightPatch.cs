using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>The game adds 4 cm when a player drops an item (GetItemFloorPosition), but not when one falls after it spawns
    /// (FallToGround). Our resting heights expect it both times: without it, a spawned Flare Pack was buried (2026-11-29).</summary>
    [HarmonyPatch(typeof(GrabbableObject), "FallToGround")]
    internal static class SpawnedHeightPatch
    {
        static void Postfix(GrabbableObject __instance, bool justSpawned)
        {
            // when it has just spawned, the game only waits here, then calls this again
            if (justSpawned || __instance.itemProperties == null || !UsableItems.rests.Contains(__instance.itemProperties)) return;
            // the game's own ray (and the same layers): with no floor under it, the item stays where it is
            if (!Physics.Raycast(__instance.transform.position, Vector3.down, 80f, 268437760)) return;
            var parent = __instance.transform.parent;
            __instance.targetFloorPosition += parent != null ? parent.InverseTransformVector(Vector3.up * 0.04f) : Vector3.up * 0.04f;
        }
    }
}
