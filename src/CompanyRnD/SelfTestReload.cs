using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CompanyRnD
{
    /// <summary>Stored items after a real crash, or really quitting (tools/reload_test.sh). It takes two launches.
    /// --rnd-reload-crash and --rnd-reload-quit start a new throwaway save, set things up and then end the game in the middle
    /// of a visit to the Company, keeping the save. --rnd-reload-check loads that save and counts everything, then deletes it.
    /// The game doesn't save the ship's items during a visit, so everything should go back to where it was in orbit.</summary>
    internal static partial class SelfTest
    {
        static bool HasFlag(string f) => Environment.GetCommandLineArgs().Any(a => a.Equals(f, StringComparison.OrdinalIgnoreCase));
        internal static bool ReloadCrash => HasFlag("--rnd-reload-crash");
        internal static bool ReloadQuit => HasFlag("--rnd-reload-quit");
        internal static bool ReloadCheck => HasFlag("--rnd-reload-check");
        internal static bool Reload => ReloadCrash || ReloadQuit || ReloadCheck;

        static bool keepSave;   // the next launch needs it

        // Stored at the Company: A and B. In the ship at the last save: C, with 2 uses left.
        static string ItemA => UsableItems.CoreName;
        static string ItemB => UsableItems.ThrusterName;
        static string ItemC => Catalog.Get("recall").Name;

        /// <summary>Where each copy of an item is, so a lost or doubled one can't be missed.</summary>
        static string Where(string item)
        {
            var all = Object.FindObjectsOfType<GrabbableObject>().Where(g => g.itemProperties != null && g.itemProperties.itemName == item && g.NetworkObject != null && g.NetworkObject.IsSpawned).ToList();
            int ship = all.Count(g => g.isInShipRoom);
            return $"{ship} in the ship, {all.Count - ship} outside";
        }

        static IEnumerator ReloadSetup()
        {
            var sor = StartOfRound.Instance;
            Check("reload: it's a new save", () => StoredOnDisk().Count == 0 && Where(ItemA) == "0 in the ship, 0 outside" && Where(ItemC) == "0 in the ship, 0 outside" ? null : $"stored {StoredNames(StoredOnDisk())}; {ItemA}: {Where(ItemA)}; {ItemC}: {Where(ItemC)}");
            var made = DebugCommands.SpawnInShip(ItemC, 1, quiet: true);
            yield return new WaitForSecondsRealtime(3f);
            var c = made.FirstOrDefault()?.GetComponent<GearItem>();
            if (c == null) { Fail("reload: put C in the ship", "couldn't"); Finish(); yield break; }
            c.UsesLeft = 2;

            // first visit: leave A and B outside
            yield return BackToCompany();
            if (!WikiSpot(out var spot)) { Fail("reload: a clear spot", "none found"); Finish(); yield break; }
            UsableItems.SpawnByName(ItemA, spot + Vector3.left);
            UsableItems.SpawnByName(ItemB, spot + Vector3.right);
            yield return new WaitForSecondsRealtime(3f);
            yield return LeaveMoon("the Company (reload, first visit)");
            yield return new WaitForSecondsRealtime(5f);
            string both = $"[{ItemA}, {ItemB}]";
            Check("reload: A and B are saved in orbit", () => StoredNames(StoredOnDisk()) == both ? null : StoredNames(StoredOnDisk()));

            // second visit: swap A and C over, which the game doesn't save
            yield return BackToCompany();
            Check("reload: A and B came back, and C is in the ship", () => Where(ItemA) == "0 in the ship, 1 outside" && Where(ItemB) == "0 in the ship, 1 outside" && Where(ItemC) == "1 in the ship, 0 outside"
                ? null : $"A: {Where(ItemA)}; B: {Where(ItemB)}; C: {Where(ItemC)}");
            var a = Outside(ItemA);
            c = Object.FindObjectsOfType<GearItem>().FirstOrDefault(g => g.itemProperties.itemName == ItemC && g.isInShipRoom);
            if (a == null || c == null) { Fail("reload: swap A and C", "one is missing"); Finish(); yield break; }
            a.transform.SetParent(sor.elevatorTransform, true);
            a.transform.position = sor.elevatorTransform.position + sor.elevatorTransform.rotation * new Vector3(-1f, 0.5f, -5f);
            a.isInShipRoom = a.isInElevator = true;
            c.transform.SetParent(RoundManager.Instance.spawnedScrapContainer, true);
            c.transform.position = spot + Vector3.forward;
            c.isInShipRoom = c.isInElevator = false;
            yield return new WaitForSecondsRealtime(1f);
            Store.Save(); // the mod saves its file often, such as when research changes
            Check("reload: swapped over, with one of each", () => Where(ItemA) == "1 in the ship, 0 outside" && Where(ItemC) == "0 in the ship, 1 outside" ? null : $"A: {Where(ItemA)}; C: {Where(ItemC)}");
            Check("no Company R&D errors in the log", () => errors.Count == 0 ? null : $"{errors.Count} error(s); first: {errors[0]}");
            if (failed > 0) { Finish(); yield break; }

            keepSave = true;
            if (ReloadCrash)
            {
                WriteResults();
                yield return new WaitForSecondsRealtime(1f);
                Process.GetCurrentProcess().Kill(); // a real crash: nothing gets to save or tidy up, and only this game is ended
                yield break;
            }
            // the same as choosing to leave in the menu
            Plugin.Log.LogInfo("[SELFTEST] leaving the game, as the menu does");
            GameNetworkManager.Instance.Disconnect();
            for (float t = 0; t < 30 && Object.FindObjectOfType<MenuManager>() == null; t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);
            Check("reload: back at the main menu", () => Object.FindObjectOfType<MenuManager>() != null ? null : "it never came up");
            Finish();
        }

        static IEnumerator ReloadCheckRun()
        {
            // C was in the ship, and A and B were at the Company. Whatever was done during the visit is undone
            string both = $"[{ItemA}, {ItemB}]";
            Check("after loading: A and B are still in the saved list", () => StoredNames(StoredOnDisk()) == both ? null : StoredNames(StoredOnDisk()));
            Check("after loading, in orbit: only C is in the ship", () => Where(ItemC) == "1 in the ship, 0 outside" && Where(ItemA) == "0 in the ship, 0 outside" && Where(ItemB) == "0 in the ship, 0 outside"
                ? null : $"A: {Where(ItemA)}; B: {Where(ItemB)}; C: {Where(ItemC)}");
            Check("after loading: C still has 2 uses", () =>
            {
                var c = Object.FindObjectsOfType<GearItem>().FirstOrDefault(g => g.itemProperties.itemName == ItemC);
                return c == null ? "it's gone" : c.UsesLeft == 2 ? null : $"{c.UsesLeft} uses";
            });
            yield return BackToCompany();
            Check("after loading, at the Company: A and B are outside, C is in the ship, and there's one of each", () =>
                Where(ItemA) == "0 in the ship, 1 outside" && Where(ItemB) == "0 in the ship, 1 outside" && Where(ItemC) == "1 in the ship, 0 outside" ? null : $"A: {Where(ItemA)}; B: {Where(ItemB)}; C: {Where(ItemC)}");
            yield return LeaveMoon("the Company (after loading)");
            yield return new WaitForSecondsRealtime(5f);
            Check("after loading, back in orbit: the list still has A and B", () => StoredNames(StoredOnDisk()) == both ? null : StoredNames(StoredOnDisk()));
            Check("no Company R&D errors in the log", () => errors.Count == 0 ? null : $"{errors.Count} error(s); first: {errors[0]}");
            Finish();
        }
    }
}
