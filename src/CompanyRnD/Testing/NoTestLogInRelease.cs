#if !DEBUG
// Release builds have no test code (Thunderstore's rule, 2026-12-02): TestLog.cs and SelfTest*.cs are compiled only in
// Debug (see CompanyRnD.csproj). The game code still says TestLog.Log(...) in many places, so in Release the name
// TestLog points at these empty stand-ins instead. Their methods are [Conditional("DEBUG")], so the compiler drops
// every call to them, arguments included: nothing of the test log is left in the release DLL but this empty class.
global using TestLog = CompanyRnD.ReleaseNoLog;

using System.Diagnostics;
using UnityEngine;

namespace CompanyRnD
{
    internal static class ReleaseNoLog
    {
        [Conditional("DEBUG")] public static void Log(string area, string what, float every = 0f, string key = null) { }
        [Conditional("DEBUG")] public static void TickHeld(GameNetcodeStuff.PlayerControllerB p) { }
        public static string P(Vector3 v) => null;
        public static string E(EnemyAI e) => null;
    }
}
#endif
