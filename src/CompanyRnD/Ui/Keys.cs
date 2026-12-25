using GameNetcodeStuff;
using TMPro;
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
            catch { /* the input system isn't ready or the action is missing: show the default key */ }
            return $"[{fallback}]";
        }

        /// <summary>Is this player typing somewhere a letter key isn't meant for us: another mod's text box (any focused
        /// input field), or with the pause menu open?</summary>
        public static bool TypingElsewhere(PlayerControllerB me)
        {
            try
            {
                if (me != null && me.quickMenuManager != null && me.quickMenuManager.isMenuOpen) return true;
                var sel = UnityEngine.EventSystems.EventSystem.current?.currentSelectedGameObject;
                if (sel == null) return false;
                var tmp = sel.GetComponent<TMP_InputField>();
                if (tmp != null && tmp.isFocused) return true;
                var ui = sel.GetComponent<UnityEngine.UI.InputField>();
                return ui != null && ui.isFocused;
            }
            catch { return false; }
        }
    }
}
