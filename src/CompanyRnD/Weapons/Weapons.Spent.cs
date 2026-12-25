using System.Collections.Generic;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    // the Frag Grenade and Portable Mine are never used up (the owner's rule). See Ammo.cs.
    internal static partial class Weapons
    {
        /// <summary>Our grenades whose casing stays when they go off and reloads from store ammo.</summary>
        public static bool IsSpendable(StunGrenadeItem g) => Is(g, FragName) || Is(g, MineName);
        static string GearIdOf(GrabbableObject g) => Is(g, FragName) ? "frag" : "mine";

        /// <summary>Reloads asked for and not yet answered (so one click can't use two refills).</summary>
        static readonly HashSet<ulong> reloading = new HashSet<ulong>();

        /// <summary>Every player's game: the grenade went off. Its casing stays where it is (in a hand or on the floor), empty.</summary>
        static void Spent(StunGrenadeItem g)
        {
            if (g == null) return;
            g.hasExploded = true; g.pinPulled = true;
            g.grabbable = true; g.grabbableToEnemies = true;
            if (g.playerHeldBy != null && g.playerHeldBy == StartOfRound.Instance?.localPlayerController) g.SetControlTipForGrenade();
            TestLog.Log("GRENADE", $"spent item=\"{g.itemProperties?.itemName}\" held={g.isHeld}");
        }

        /// <summary>Every player's game: the host says this casing was reloaded. Ready to pull the pin again.</summary>
        public static void Rearm(ulong id)
        {
            reloading.Remove(id);
            var sm = NetworkManager.Singleton?.SpawnManager;
            if (sm == null || !sm.SpawnedObjects.TryGetValue(id, out var no)) return;
            var g = no.GetComponent<StunGrenadeItem>();
            if (g == null || !IsSpendable(g)) return;
            if (g.pullPinCoroutine != null) { g.StopCoroutine(g.pullPinCoroutine); g.pullPinCoroutine = null; }
            g.hasExploded = false; g.pinPulled = false; g.inPullingPinAnimation = false; g.explodeTimer = 0f;
            g.hasCollided = false; g.gotExplodeOnThrowRPC = false;
            try { g.itemAnimator?.Rebind(); } catch { /* an animator that is switched off can't rebind: it starts fresh when it comes back on */ }
            if (g.playerHeldBy != null && g.playerHeldBy == StartOfRound.Instance?.localPlayerController) g.SetControlTipForGrenade();
            TestLog.Log("GRENADE", $"rearmed item=\"{g.itemProperties?.itemName}\"");
        }

        /// <summary>Using an empty casing reloads it from a carried refill (the holder's game), and never throws it.</summary>
        [HarmonyPatch(typeof(StunGrenadeItem), nameof(StunGrenadeItem.ItemActivate))]
        internal static class SpentUsePatch
        {
            [HarmonyPriority(Priority.First)]
            static bool Prefix(StunGrenadeItem __instance, bool buttonDown)
            {
                if (!IsSpendable(__instance) || !__instance.hasExploded) return true;
                var p = __instance.playerHeldBy;
                if (buttonDown && __instance.IsOwner && p != null && p == StartOfRound.Instance?.localPlayerController
                    && !reloading.Contains(__instance.NetworkObjectId) && Ammo.TryReload(p, __instance, GearIdOf(__instance)))
                    reloading.Add(__instance.NetworkObjectId);
                return false;
            }
        }

        /// <summary>An empty casing's tip says what it takes.</summary>
        [HarmonyPatch(typeof(StunGrenadeItem), nameof(StunGrenadeItem.SetControlTipForGrenade))]
        internal static class SpentTipPatch
        {
            static bool Prefix(StunGrenadeItem __instance)
            {
                if (!IsSpendable(__instance) || !__instance.hasExploded) return true;
                if (__instance.IsOwner) HUDManager.Instance?.ChangeControlTipMultiple(new[] { $"Empty : load a {Ammo.For(GearIdOf(__instance))?.Name} [LMB]" }, true, __instance.itemProperties);
                return false;
            }
        }

        /// <summary>An empty casing (for the save, and for players who join).</summary>
        public static bool IsSpentCasing(GrabbableObject g) => g is StunGrenadeItem sg && IsSpendable(sg) && sg.hasExploded;

        /// <summary>Marks a casing empty without any explosion (a save put it back, or the host told a player who joined).</summary>
        public static void MarkSpent(GrabbableObject g) { if (g is StunGrenadeItem sg && IsSpendable(sg)) { sg.hasExploded = true; sg.pinPulled = true; } }

        /// <summary>Every player's game: the host says this casing is empty (it may take a moment to appear here).</summary>
        public static System.Collections.IEnumerator MarkSpentSoon(ulong id)
        {
            for (float until = Time.time + 10f; Time.time < until;)
            {
                var sm = NetworkManager.Singleton?.SpawnManager;
                if (sm != null && sm.SpawnedObjects.TryGetValue(id, out var no)) { MarkSpent(no.GetComponent<GrabbableObject>()); yield break; }
                yield return null;
            }
        }

        /// <summary>Host: tell a player who just joined which casings are empty.</summary>
        public static void TellSpent(ulong client)
        {
            foreach (var g in Object.FindObjectsByType<StunGrenadeItem>(FindObjectsSortMode.None))
                if (IsSpentCasing(g) && g.NetworkObject != null && g.NetworkObject.IsSpawned) Net.ReplyTo(client, new Reply { Type = "spent", NetId = g.NetworkObjectId });
        }
    }
}
