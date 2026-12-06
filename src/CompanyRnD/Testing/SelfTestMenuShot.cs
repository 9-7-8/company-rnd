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
            yield return VanillaStoreShot();
            TerminalMenu.Open(me, "Company R&D  //  Menu check", () => new List<TerminalMenu.Row>
            {
                new TerminalMenu.Row { Text = "Status: idle" },
                new TerminalMenu.Row { Text = "Rename robot", OnChoose = () => { } },
                new TerminalMenu.Row { Text = "Random name", OnChoose = () => { } },
                new TerminalMenu.Row { Text = "Buy headlamp  $35", OnChoose = () => { } },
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

        /// <summary>The game's own store page on the terminal (BepInEx/CompanyRnD-vanillastore.png), to compare how the
        /// terminal font draws "$" there with our menus.</summary>
        static IEnumerator VanillaStoreShot()
        {
            var term = Object.FindObjectOfType<Terminal>();
            if (term == null) { Fail("menu: vanilla store", "no terminal"); yield break; }
            string err = null;
            try { term.BeginUsingTerminal(); } catch (System.Exception e) { err = e.GetBaseException().Message; }
            if (err != null) { Fail("menu: open the terminal", err); yield break; }
            yield return new WaitForSecondsRealtime(2f);
            TerminalNode node = null;
            try
            {
                term.modifyingText = true;
                term.screenText.text = "\nstore";
                term.textAdded = 5;
                node = term.ParsePlayerSentence();
                if (node != null) term.LoadNewNode(node);
            }
            catch (System.Exception e) { err = e.GetBaseException().Message; }
            if (err != null || node == null) Fail("menu: vanilla store page", err ?? "nothing came up");
            else
            {
                yield return new WaitForSecondsRealtime(1.5f);
                var screen = term.terminalUIScreen.transform;
                string shot = Path.Combine(BepInEx.Paths.BepInExRootPath, "CompanyRnD-vanillastore.png");
                yield return PlainPicture(shot, screen.position - screen.forward * 0.75f, screen.position);
                Check("menu: vanilla store picture saved", () => File.Exists(shot) ? null : "no file");
            }
            try { term.QuitTerminal(); } catch (System.Exception e) { Note("menu: closing the terminal: " + e.GetBaseException().Message); }
            yield return new WaitForSecondsRealtime(1.5f);
        }
    }
}
