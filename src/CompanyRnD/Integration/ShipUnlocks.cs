using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using BepInEx.Bootstrap;
using HarmonyLib;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>The owner's rule "money buys gear, scrap buys progression": the ship's upgrades (Teleporter, Inverse
    /// Teleporter, Signal translator, Loud horn) and, with LCGoldScrapMod, the Gold Store's (Directory-LOG, Cat o' Gold, Safe
    /// Box) are research projects. Their store lines are taken off the store pages and buying one says to research it
    /// (Terminal.LoadNewNodeIfAffordable, the one place every terminal purchase goes through, the Gold Store's too). Once
    /// researched, the host installs it the game's own way (BuyShipUnlockableServerRpc with the credits unchanged, as
    /// KeepUnlocks does after a firing), whenever the ship is idle and doesn't have it. One the ship already has (an older
    /// save, or KeepUnlocks putting it back after a firing) counts as researched.
    /// Taking an installed upgrade out of storage still works, as does KeepUnlocks.</summary>
    internal static class ShipUnlocks
    {
        internal const string GoldGuid = "LCGoldScrapMod";

        internal class Upgrade
        {
            public string Id, Name, Effect, Unlockable, GoldField;
            public string[] Tags, Items;
            public int cached = -1;
        }

        internal static readonly List<Upgrade> All = new List<Upgrade>();
        internal static bool IsShip(string id) => All.Any(u => u.Id == id);

        /// <summary>Plugin.Awake: the projects (Gold Store ones only with that mod, which loads first: a soft dependency).</summary>
        internal static void Register()
        {
            var c = Plugin.Config2;
            if (c.ShipUpgradesResearched.Value)
            {
                Add(new Upgrade
                {
                    Id = "ship_teleporter",
                    Name = "Teleporter",
                    Unlockable = "Teleporter",
                    Tags = new[] { "electronic", "signal" },
                    Items = new[] { UsableItems.CoreName },
                    Effect = "Installs the ship's Teleporter: the crew on the ship can beam a player back from anywhere."
                });
                Add(new Upgrade
                {
                    Id = "ship_inverse",
                    Name = "Inverse Teleporter",
                    Unlockable = "Inverse Teleporter",
                    Tags = new[] { "electronic", "signal" },
                    Items = new[] { UsableItems.CoreName },
                    Effect = "Installs the ship's Inverse Teleporter: beams players into the facility at random spots."
                });
                Add(new Upgrade
                {
                    Id = "ship_translator",
                    Name = "Signal Translator",
                    Unlockable = "Signal translator",
                    Tags = new[] { "signal", "speech" },
                    Items = new string[0],
                    Effect = "Installs the ship's Signal Translator: type TRANSMIT to send short messages to the crew."
                });
                Add(new Upgrade
                {
                    Id = "ship_horn",
                    Name = "Loud Horn",
                    Unlockable = "Loud horn",
                    Tags = new[] { "noisy", "music" },
                    Items = new string[0],
                    Effect = "Installs the ship's Loud Horn: a horn heard across the moon, to call the crew back."
                });
            }
            if (c.GoldStoreUpgradesResearched.Value && Chainloader.PluginInfos.ContainsKey(GoldGuid))
            {
                Add(new Upgrade
                {
                    Id = "gold_dlog",
                    Name = "Directory-LOG",
                    GoldField = "directoryLogID",
                    Tags = new[] { "precious", "navigation" },
                    Items = new string[0],
                    Effect = "Installs the Gold Store's Directory-LOG: SCAN counts the gold scrap inside, and DLOG finds it."
                });
                Add(new Upgrade
                {
                    Id = "gold_catogold",
                    Name = "Cat o' Gold",
                    GoldField = "catOGoldID",
                    Tags = new[] { "precious" },
                    Items = new string[0],
                    Effect = "Installs the Gold Store's Cat o' Gold: more gold scrap on the moons."
                });
                Add(new Upgrade
                {
                    Id = "gold_safebox",
                    Name = "Safe Box",
                    GoldField = "safeBoxID",
                    Tags = new[] { "precious", "lock" },
                    Items = new string[0],
                    Effect = "Installs the Gold Store's Safe Box: what's inside it survives the whole crew dying."
                });
            }
        }

        static void Add(Upgrade u)
        {
            if (Catalog.Get(u.Id) != null) return;
            OtherMods.Foreign.Add(u.Id);
            Catalog.Gear.Add(new GearDef { Id = u.Id, Name = u.Name, Effect = u.Effect, Tags = u.Tags, Items = u.Items, BasePrice = 0, MaxEffect = 1, DescribeLevel = l => "installed on the ship" });
            ProjectsPage.Chosen[u.Id] = ProjectsPage.Gear;
            All.Add(u);
            Plugin.Log.LogInfo($"Research project for a ship upgrade: {u.Name} ({u.Id})");
        }

        // ---------------- which unlockable each one is ----------------
        static System.Type goldType;

        /// <summary>Its place in the game's unlockables list, or -1 if it isn't there (yet).</summary>
        internal static int IdOf(Upgrade u)
        {
            var list = StartOfRound.Instance?.unlockablesList?.unlockables;
            if (list == null) return -1;
            if (u.cached >= 0 && u.cached < list.Count && Matches(u, list[u.cached], u.cached)) return u.cached;
            u.cached = -1;
            if (u.GoldField != null)
            {
                if (goldType == null && Chainloader.PluginInfos.TryGetValue(GoldGuid, out var info) && info.Instance != null)
                    goldType = info.Instance.GetType().Assembly.GetType("StoreAndTerminal");
                int id = goldType != null ? Traverse.Create(goldType).Field(u.GoldField).GetValue<int>() : -1;
                if (id >= 0 && id < list.Count) u.cached = id;
                return u.cached;
            }
            for (int i = 0; i < list.Count; i++)
                if (Matches(u, list[i], i)) return u.cached = i;
            return -1;
        }

        static bool Matches(Upgrade u, UnlockableItem it, int index) =>
            it != null && (u.Unlockable != null ? string.Equals(it.unlockableName, u.Unlockable, System.StringComparison.OrdinalIgnoreCase) : index == u.cached);

        /// <summary>The upgrade (turned on) that this unlockable is, or null.</summary>
        internal static Upgrade Gated(int unlockableId)
        {
            if (unlockableId < 0) return null;
            foreach (var u in All) if (Rules.On(u.Id) && IdOf(u) == unlockableId) return u;
            return null;
        }

        static UnlockableItem Item(int id) => StartOfRound.Instance.unlockablesList.unlockables[id];
        static bool Has(UnlockableItem it) => it.hasBeenUnlockedByPlayer || it.alreadyUnlocked;

        // ---------------- installing (host) ----------------
        /// <summary>Host, every couple of seconds: install what's researched and missing; count what the ship has as researched.</summary>
        internal static void Tick()
        {
            if (!Net.IsHost || All.Count == 0) return;
            var sor = StartOfRound.Instance;
            var term = Object.FindObjectOfType<Terminal>();
            if (sor == null || term == null || sor.firingPlayersCutsceneRunning || Store.S.FiredFrom >= 0 || sor.travellingToNewLevel) return;
            if (!sor.inShipPhase && !sor.shipHasLanded || sor.shipIsLeaving) return;
            bool changed = false;
            foreach (var u in All)
            {
                if (!Rules.On(u.Id)) continue;
                int id = IdOf(u);
                if (id < 0) continue;
                var it = Item(id);
                bool researched = Api.IsResearched(u.Id);
                if (Has(it) && !researched)
                {
                    Store.S.Progress(u.Id).Unlocked = true; changed = true;
                    Plugin.Log.LogInfo($"{u.Name}: the ship already has it, so it counts as researched");
                }
                else if (researched && !Has(it) && ShipIdle(sor))
                {
                    Plugin.Log.LogInfo($"{u.Name}: researched, so it's installed on the ship");
                    sor.BuyShipUnlockableServerRpc(id, term.groupCredits);
                }
            }
            if (changed) { Store.Save(); Net.BroadcastState(); }
        }

        static bool ShipIdle(StartOfRound sor)
        {
            try { return sor.shipAnimator == null || sor.shipAnimator.GetCurrentAnimatorStateInfo(0).tagHash == Animator.StringToHash("ShipIdle"); }
            catch { return false; }
        }

        // ---------------- the terminal ----------------
        internal static string Refusal(Upgrade u) =>
            $"{u.Name} isn't sold: it's a Company R&D research project.\nResearch it with scrap at a bench at the Company (see CRD PROJECTS GEAR), and it's installed on the ship.";

        /// <summary>Where the terminal takes the money for a ship upgrade: one that is a research project is refused here,
        /// with a page saying how to research it.</summary>
        [HarmonyPatch(typeof(Terminal), "LoadNewNodeIfAffordable")]
        internal static class BuyPatch
        {
            [HarmonyPriority(Priority.High)]
            static bool Prefix(Terminal __instance, TerminalNode node)
            {
                if (node == null || node.shipUnlockableID < 0 || All.Count == 0 || StartOfRound.Instance == null) return true;
                if (node.shipUnlockableID >= StartOfRound.Instance.unlockablesList.unlockables.Count) return true;
                var u = Gated(node.shipUnlockableID);
                if (u == null || Has(Item(node.shipUnlockableID))) return true; // installed: storage and "already have it" work as usual
                Plugin.Log.LogInfo($"Terminal: {u.Name} can't be bought (it's research)");
                __instance.LoadNewNode(TerminalCommands.Message(Refusal(u)));
                return false;
            }
        }

        /// <summary>After everyone else's (the Gold Store fills its page in its own postfix): our upgrades' lines come off the
        /// store pages, with one line saying where they went.</summary>
        [HarmonyPatch(typeof(Terminal), "TextPostProcess")]
        internal static class PagePatch
        {
            [HarmonyPriority(Priority.Last), HarmonyAfter(GoldGuid)]
            static void Postfix(ref string __result)
            {
                if (All.Count == 0 || string.IsNullOrEmpty(__result) || !__result.Contains("//") || StartOfRound.Instance == null) return;
                try { __result = Strip(__result); }
                catch (System.Exception e) { Plugin.Log.LogWarning("Couldn't take the researched upgrades off the store page: " + e.Message); }
            }
        }

        internal static string Strip(string page)
        {
            var names = new List<string>();
            foreach (var u in All)
            {
                if (!Rules.On(u.Id)) continue;
                int id = IdOf(u);
                var n = id >= 0 ? Item(id).unlockableName : u.Unlockable;
                if (!string.IsNullOrEmpty(n)) names.Add(n);
            }
            if (names.Count == 0) return page;
            var rx = new Regex(@"^[ \t]*\*[ \t]*(" + string.Join("|", names.Select(Regex.Escape)) + @")[ \t]+//[^\n]*\r?\n?", RegexOptions.IgnoreCase | RegexOptions.Multiline);
            bool first = true;
            var cut = rx.Replace(page, m =>
            {
                if (!first) return "";
                first = false;
                return "* Upgrades: researched with Company R&D (CRD PROJECTS GEAR)\n";
            });
            return cut;
        }
    }
}
