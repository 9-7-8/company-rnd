using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    // Breaching Hammer. See Weapons.cs.
    internal static partial class Weapons
    {
        // ---------------- Breaching Hammer: also breaks locked doors open ----------------
        [HarmonyPatch(typeof(Shovel), "HitShovel")]
        internal static class HammerPatch
        {
            static void Postfix(Shovel __instance, bool cancel)
            {
                if (cancel || !Is(__instance, HammerName)) return;
                var p = __instance.playerHeldBy;
                if (p == null || p != StartOfRound.Instance?.localPlayerController) return;
                var cam = p.gameplayCamera.transform;
                foreach (var h in Physics.SphereCastAll(cam.position, 0.4f, cam.forward, 2.2f, ~0, QueryTriggerInteraction.Collide))
                {
                    var door = h.collider.GetComponentInParent<DoorLock>() ?? h.collider.GetComponentInChildren<DoorLock>();
                    if (door == null || !door.isLocked) continue;
                    door.UnlockDoorSyncWithServer();
                    TestLog.Log("HAMMER", $"broke_lock at={TestLog.P(door.transform.position)}");
                    HUDManager.Instance?.DisplayTip(HammerName, "The lock gives way.", false, false, "");
                    break;
                }
            }
        }
    }
}
