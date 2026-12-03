using System.Linq;
using GameNetcodeStuff;
using HarmonyLib;

namespace CompanyRnD
{
    /// <summary>Show our prompt in the game's own crosshair hover tip (same font, place and icon as "Grab : [E]").</summary>
    [HarmonyPatch(typeof(PlayerControllerB), "SetHoverTipAndCurrentInteractTrigger")]
    internal static class HoverTipPatch
    {
        static void Postfix(PlayerControllerB __instance)
        {
            var tip = Runner.HoverTip;
            if (tip == null || __instance != GameNetworkManager.Instance?.localPlayerController || __instance.cursorTip == null) return;
            __instance.cursorTip.text = tip;
            if (__instance.cursorIcon != null) { __instance.cursorIcon.enabled = true; __instance.cursorIcon.sprite = __instance.grabItemIcon; }
        }
    }
}
