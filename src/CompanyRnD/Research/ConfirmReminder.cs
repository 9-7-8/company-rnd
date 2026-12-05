using System.Linq;

namespace CompanyRnD
{
    /// <summary>The user, 2026-12-05 (morning review Q9: "yes"): when the ship lands at the Company and a finished research is
    /// waiting at its robot to be confirmed, a vanilla tip says so. Shown once per landing, on every player's screen.</summary>
    internal static class ConfirmReminder
    {
        static bool landed;
        /// <summary>How many times the reminder has been shown this session (for the self-test).</summary>
        internal static int Shown;

        /// <summary>Called every frame; atBase is true from the moment the Company moon is loaded.</summary>
        public static void Tick(bool atBase)
        {
            var sor = StartOfRound.Instance;
            bool now = atBase && sor != null && sor.shipHasLanded && !sor.shipIsLeaving;
            if (now && !landed) OnLanded();
            landed = now;
        }

        /// <summary>The tip's text, or null when no finished research is waiting.</summary>
        internal static string Message()
        {
            var names = Store.S.Robots.Where(r => r.Current != null && r.Current.Done).Select(r => r.Name).ToList();
            if (names.Count == 0) return null;
            string who = names.Count == 1 ? $"{names[0]} has" : string.Join(", ", names.Take(names.Count - 1)) + $" and {names[names.Count - 1]} have";
            return $"{who} finished research. Walk up to {(names.Count == 1 ? "it" : "them")} and confirm : {Keys.Label("Interact", "E")}";
        }

        internal static void OnLanded()
        {
            var text = Message();
            if (text == null) return;
            Shown++;
            TestLog.Log("RESEARCH", $"landing_reminder text=\"{text}\"");
            HUDManager.Instance?.DisplayTip("Research waiting", text, false, false, "");
        }
    }
}
