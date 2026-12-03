using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CompanyRnD
{
    /// <summary>While the robot menu is open: Esc closes it instead of opening the pause menu, and Space doesn't jump
    /// (the user, 2026-11-27). The game handles both keys before the mod's own update sees them.</summary>
    [HarmonyLib.HarmonyPatch(typeof(QuickMenuManager), nameof(QuickMenuManager.OpenQuickMenu))]
    internal static class MenuEscPatch
    {
        static bool Prefix()
        {
            if (!TerminalMenu.IsOpen) return true;
            TerminalMenu.Close();
            TestLog.Log("MENU", "esc_closed_robot_menu");
            return false;
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(GameNetcodeStuff.PlayerControllerB), "Jump_performed")]
    internal static class MenuJumpPatch
    {
        static bool Prefix() => !TerminalMenu.IsOpen;
    }

    [HarmonyLib.HarmonyPatch(typeof(GameNetcodeStuff.PlayerControllerB), "Crouch_performed")]
    internal static class MenuCrouchPatch
    {
        static bool Prefix() => !TerminalMenu.IsOpen;
    }
}
