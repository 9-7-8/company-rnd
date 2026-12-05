using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>One screenshot of a bench menu, to check its look against STYLEBOOK.md (--rnd-menushot, from
    /// tools/selftest.sh menushot): opens TerminalMenu with sample rows (a plain line, a chosen row, a normal row, a
    /// dimmed one), saves BepInEx/CompanyRnD-menushot.png, closes it and checks the player gets their controls back.</summary>
    internal static partial class SelfTest
    {
        internal static bool MenuShot => HasFlag("--rnd-menushot");

        static IEnumerator MenuShotRun()
        {
            var me = StartOfRound.Instance.localPlayerController;
            TerminalMenu.Open(me, "Company R&D  //  Menu check", () => new List<TerminalMenu.Row>
            {
                new TerminalMenu.Row { Text = "Status: idle" },
                new TerminalMenu.Row { Text = "Rename robot", OnChoose = () => { } },
                new TerminalMenu.Row { Text = "Random name", OnChoose = () => { } },
                new TerminalMenu.Row { Text = "Buy plating  $60", OnChoose = () => { }, Enabled = false },
            });
            yield return new WaitForSecondsRealtime(1f);
            Check("menu: open", () => TerminalMenu.IsOpen ? null : "it didn't open");
            string shot = Path.Combine(BepInEx.Paths.BepInExRootPath, "CompanyRnD-menushot.png");
            if (File.Exists(shot)) File.Delete(shot);
            ScreenCapture.CaptureScreenshot(shot);
            yield return new WaitForSecondsRealtime(2f);
            Check("menu: screenshot saved", () => File.Exists(shot) ? null : "no file");
            TerminalMenu.Close();
            yield return null;
            Check("menu: closed, controls back", () => !TerminalMenu.IsOpen && !me.disableLookInput && !me.disableMoveInput && !me.disableInteract ? null : "still locked");
        }
    }
}
