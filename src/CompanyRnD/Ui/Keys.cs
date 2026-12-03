using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CompanyRnD
{
    /// <summary>Key labels from the player's actual bindings, so rebinds show correctly: "[E]".</summary>
    internal static class Keys
    {
        public static string Label(string action, string fallback)
        {
            try
            {
                var a = IngamePlayerSettings.Instance?.playerInput?.actions?.FindAction(action);
                var s = a?.GetBindingDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions);
                if (!string.IsNullOrEmpty(s)) return $"[{s.Split('|')[0].Trim()}]";
            }
            catch { }
            return $"[{fallback}]";
        }
    }
}
