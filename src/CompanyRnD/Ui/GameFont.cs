using System.Linq;
using TMPro;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>The game's terminal font for every piece of our UI (STYLEBOOK.md: never TextMeshPro's default font). It is
    /// read from the ship's terminal, including one that isn't active, and kept once found, so text made where there's no
    /// terminal in view (the Wayfinder on a moon) still gets it. Text made before it can be found is fixed by Apply later.</summary>
    internal static class GameFont
    {
        static TMP_FontAsset font;

        /// <summary>The terminal font, or null if no terminal has been loaded yet.</summary>
        public static TMP_FontAsset Terminal
        {
            get
            {
                if (font != null) return font;
                font = Object.FindObjectOfType<Terminal>()?.screenText?.textComponent?.font;
                if (font == null)
                    font = Resources.FindObjectsOfTypeAll<Terminal>().Select(t => t != null ? t.screenText?.textComponent?.font : null).FirstOrDefault(f => f != null);
                return font;
            }
        }

        /// <summary>Puts the terminal font on this text if it hasn't got it yet. Cheap to call every frame.</summary>
        public static void Apply(TMP_Text t)
        {
            if (t == null) return;
            var f = Terminal;
            if (f != null && t.font != f) t.font = f;
        }

        /// <summary>For the self-test: does this text use the terminal font?</summary>
        public static bool Uses(TMP_Text t) => t != null && Terminal != null && t.font == Terminal;
    }

    /// <summary>The game's tip pop-up with the style book's header, "Company R&D", for every tip the mod shows.</summary>
    internal static class Tips
    {
        public const string Header = "Company R&D";
        /// <summary>The last tip shown (for the self-test).</summary>
        internal static string LastHeader, LastBody;

        public static void Show(string body) => Show(Header, body);

        /// <summary>A tip with its own title instead of the header (the user's pick for the pick-up tip, 2026-12-08: "Research this!").</summary>
        public static void Show(string title, string body)
        {
            LastHeader = title; LastBody = body;
            HUDManager.Instance?.DisplayTip(title, body, false, false, "");
        }

        /// <summary>A tip about one item: its name starts the sentence, under the Company R&D header.</summary>
        public static void About(string itemName, string body) => Show(string.IsNullOrEmpty(itemName) ? body : $"{itemName}: {body}");
    }
}
