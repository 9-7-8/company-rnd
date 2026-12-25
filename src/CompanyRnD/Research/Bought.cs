using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>The owner's rule "money buys gear, scrap buys progression": nothing bought from a store can be
    /// researched. Each bought item is marked by itself (its network id), not by its kind: a shovel from the store can't go
    /// on a bench, a shovel found on a moon still can. Marked: everything the dropship brings (the game's store, CRD STORE,
    /// other mods' store items, the Gold Store's scrap), and gear a robot made. Not marked: scrap from CRD SCRAP (the owner:
    /// a "frustration stopper" for when one missing piece would sink a run). The host marks and sends the list to everyone
    /// with the rest of the research state; the marks are kept with the ship's items when the game saves, at the Company
    /// (Company storage) and in ShipInventoryUpdated's chute.
    /// Money scrap (MoneyScrap: silver bars, gold nuggets and ore, the Credits Card, casino chip bags) can never be
    /// researched, bought or found.</summary>
    internal static class Bought
    {
        // ---------------- the rule ----------------
        static bool On => Plugin.Config2 == null || Plugin.Config2.RefuseBought.Value;

        internal const string DefaultMoneyScrap = "Silver bar*, Silver bars*, Gold Nugget, Silver Nugget, Bronze Nugget, Gold Ore, Silver Ore, Bronze Ore, Credits Card, ChipBag*, Chip bag*";

        /// <summary>Is this item marked as bought (this game's copy of the host's list)?</summary>
        public static bool Is(GrabbableObject g) => g != null && g.NetworkObject != null && Store.S.Bought.Contains(g.NetworkObjectId);

        /// <summary>Why this item can't go on a bench, or null if nothing here stops it.</summary>
        public static string Refusal(GrabbableObject g)
        {
            if (g == null || g.itemProperties == null) return null;
            if (IsMoney(g)) return $"{g.itemProperties.itemName} is money: it can't be researched";
            if (On && Is(g)) return "Bought items can't be researched";
            return null;
        }

        // ---------------- money scrap (MoneyScrap, and Api.AddMoneyScrap) ----------------
        static string patternsFrom;
        static List<Regex> patterns = new List<Regex>();
        internal static readonly HashSet<string> FromMods = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);

        /// <summary>Money scrap: its item name (or its item's asset name, or the object's name, for Lethal Casino's chip bags,
        /// which aren't in the game's item list) matches one of the MoneyScrap names. * stands for anything.</summary>
        public static bool IsMoney(GrabbableObject g)
        {
            if (g == null || g.itemProperties == null) return false;
            var it = g.itemProperties;
            return IsMoneyName(it.itemName) || IsMoneyName(it.name) || IsMoneyName(g.gameObject.name.Replace("(Clone)", "").Trim());
        }

        public static bool IsMoneyName(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            if (FromMods.Contains(name)) return true;
            var text = Plugin.Config2?.MoneyScrap.Value ?? "";
            if (text != patternsFrom)
            {
                patternsFrom = text;
                patterns = text.Split(',', ';', '\n').Select(s => s.Trim()).Where(s => s.Length > 0)
                    .Select(s => new Regex("^" + Regex.Escape(s).Replace("\\*", ".*") + "$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)).ToList();
            }
            foreach (var p in patterns) if (p.IsMatch(name)) return true;
            return false;
        }

        // ---------------- marking (host) ----------------
        static bool dirty;

        public static void Mark(GrabbableObject g, string why)
        {
            if (!Net.IsHost || g == null || g.NetworkObject == null || !g.NetworkObject.IsSpawned) return;
            var id = g.NetworkObjectId;
            if (Store.S.Bought.Contains(id)) return;
            Store.S.Bought.Add(id);
            dirty = true;
            if (told++ < 40) Plugin.Log.LogInfo($"Marked as bought ({why}): {g.itemProperties?.itemName} #{id}");
        }
        static int told;

        /// <summary>Host, every couple of seconds: forgets items that are gone (the game can give their number to a new item
        /// after 2 minutes), and sends the list when it changed.</summary>
        public static void HostTick()
        {
            if (!Net.IsHost) return;
            var spawned = NetworkManager.Singleton?.SpawnManager?.SpawnedObjects;
            if (spawned != null && Store.S.Bought.Count > 0 && Store.S.Bought.RemoveAll(id => !spawned.ContainsKey(id)) > 0) dirty = true;
            if (dirty) { dirty = false; Net.BroadcastState(); }
        }

        // ---------------- the dropship (every store's delivery) ----------------
        /// <summary>Scrap that came from CRD SCRAP on this delivery: never marked.</summary>
        internal static readonly HashSet<ulong> FromScrapStore = new HashSet<ulong>();

        /// <summary>The dropship's doors open and its items appear: whatever is new between the prefix and the postfix
        /// came from a store, so it is marked as bought.</summary>
        [HarmonyPatch(typeof(ItemDropship), "OpenShipDoorsOnServer")]
        internal static class DropshipPatch
        {
            [HarmonyPriority(Priority.First)]
            static void Prefix(ItemDropship __instance, out HashSet<ulong> __state)
            {
                __state = null;
                if (!Net.IsHost || !__instance.shipLanded || __instance.shipDoorsOpened) return;
                FromScrapStore.Clear();
                __state = new HashSet<ulong>(Object.FindObjectsByType<GrabbableObject>(FindObjectsSortMode.None)
                    .Where(g => g.NetworkObject != null && g.NetworkObject.IsSpawned).Select(g => g.NetworkObjectId));
            }

            /// <summary>Last, after every mod that adds its own items to the delivery: everything new is bought.</summary>
            [HarmonyPriority(Priority.Last)]
            static void Postfix(HashSet<ulong> __state)
            {
                if (__state == null) return;
                int n = 0;
                foreach (var g in Object.FindObjectsByType<GrabbableObject>(FindObjectsSortMode.None))
                {
                    if (g == null || g.NetworkObject == null || !g.NetworkObject.IsSpawned || __state.Contains(g.NetworkObjectId)) continue;
                    if (FromScrapStore.Contains(g.NetworkObjectId)) continue;
                    Mark(g, "dropship"); n++;
                }
                FromScrapStore.Clear();
                if (n > 0) Plugin.Log.LogInfo($"Dropship: {n} bought item{(n == 1 ? "" : "s")} marked; they can't be researched");
                HostTick();
            }
        }

        // ---------------- kept with the ship's items when the game saves ----------------
        /// <summary>Just before the game saves the ship's items: which of them (by their place in the game's list) are
        /// bought. The same list the game makes, in the same frame, with the same checks, so the places match.</summary>
        [HarmonyPatch(typeof(GameNetworkManager), "SaveItemsInShip")]
        internal static class SavePatch
        {
            static void Prefix()
            {
                try
                {
                    var sor = StartOfRound.Instance;
                    if (!Net.IsHost || sor == null || sor.isChallengeFile) return;
                    var array = Object.FindObjectsByType<GrabbableObject>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
                    var places = new List<int>(); var names = new List<string>(); var spent = new List<int>();
                    int k = 0;
                    var items = sor.allItemsList.itemsList;
                    for (int i = 0; i < array.Length && i <= sor.maxShipItemCapacity; i++)
                    {
                        var g = array[i];
                        if (!items.Contains(g.itemProperties) || g.deactivated || g.itemProperties.spawnPrefab == null || g.itemUsedUp) continue;
                        if (Is(g)) { places.Add(k); names.Add(g.itemProperties.itemName); }
                        if (Weapons.IsSpentCasing(g)) spent.Add(k); // empty grenade casings, by the same places
                        k++;
                    }
                    Store.S.BoughtSaved = places; Store.S.BoughtSavedNames = names; Store.S.BoughtSavedCount = k; Store.S.SpentSaved = spent;
                    // the dropship-to-chute route: ShipInventoryUpdated keeps its own list
                    Store.S.ChuteBought = Chute.Saved();
                }
                catch (System.Exception e) { Plugin.Log.LogWarning("Couldn't note which ship items were bought: " + e.Message); }
            }
        }

        /// <summary>What the last load found (the host's StartOfRound.Start loads the ship's items before Company R&amp;D
        /// loads its own save, which then takes this list).</summary>
        static List<ulong> loaded = new List<ulong>();
        static List<GrabbableObject> spawning;

        internal static List<ulong> TakeLoaded() { var l = loaded; loaded = new List<ulong>(); return l; }

        /// <summary>Around the game putting the saved ship items back: collect each one as it appears, then match them to
        /// the saved "bought" places once the game is done (a finalizer, so it also runs if the load threw).</summary>
        [HarmonyPatch(typeof(StartOfRound), "LoadShipGrabbableItems")]
        internal static class LoadPatch
        {
            static void Prefix() { spawning = new List<GrabbableObject>(); loaded = new List<ulong>(); }
            static void Finalizer() { var list = spawning; spawning = null; if (list != null) Match(list); }
        }

        /// <summary>While the game puts the saved ship items back: each one, in order.</summary>
        [HarmonyPatch(typeof(NetworkObject), nameof(NetworkObject.Spawn))]
        internal static class SpawnPatch
        {
            static void Postfix(NetworkObject __instance)
            {
                if (spawning == null || __instance == null) return;
                var g = __instance.GetComponent<GrabbableObject>();
                if (g != null) spawning.Add(g);
            }
        }

        /// <summary>The saved places, matched to the items just put back. Only if the counts and names agree: another mod that
        /// changes how the game saves items could shift the places, and then no mark is better than a wrong one.</summary>
        static void Match(List<GrabbableObject> back)
        {
            try
            {
                var s = ReadSaved();
                if (s == null || (s.places.Count == 0 && s.spent.Count == 0)) return;
                if (back.Count != s.count) { Plugin.Log.LogWarning($"Bought items: the game put back {back.Count} ship items but {s.count} were noted; the bought marks are dropped this time"); return; }
                // empty grenade casings stay empty (only our casings are touched, whatever the place)
                foreach (int at in s.spent) if (at >= 0 && at < back.Count) Weapons.MarkSpent(back[at]);
                for (int i = 0; i < s.places.Count; i++)
                {
                    int at = s.places[i];
                    if (at < 0 || at >= back.Count) continue;
                    var g = back[at];
                    var want = i < s.names.Count ? s.names[i] : null;
                    if (g?.itemProperties == null || (want != null && g.itemProperties.itemName != want)) { Plugin.Log.LogWarning($"Bought items: ship item {at} is {g?.itemProperties?.itemName}, not {want}; not marked"); continue; }
                    loaded.Add(g.NetworkObjectId);
                }
                Plugin.Log.LogInfo($"Bought items: {loaded.Count} of the ship's items were bought in a store (from the save)");
            }
            catch (System.Exception e) { Plugin.Log.LogWarning("Couldn't read which ship items were bought: " + e.Message); }
        }

        class SavedList { public List<int> places; public List<string> names; public int count; public List<int> spent; }

        /// <summary>The R&amp;D save's bought list, read straight from its file (the save itself loads a moment later).</summary>
        static SavedList ReadSaved()
        {
            var s = Store.Peek();
            if (s == null) return null;
            return new SavedList { places = s.BoughtSaved ?? new List<int>(), names = s.BoughtSavedNames ?? new List<string>(), count = s.BoughtSavedCount, spent = s.SpentSaved ?? new List<int>() };
        }

        // ---------------- ShipInventoryUpdated's chute (soft: only if it's installed) ----------------
        /// <summary>The chute turns items into a list and back. A bought item going in is noted by its name and value; an item
        /// with the same name and value coming out is marked again.</summary>
        internal static class Chute
        {
            static bool tried;
            static readonly List<string> stored = new List<string>(); // host: "name|value" of bought items in the chute

            internal static List<string> Saved() => new List<string>(stored);
            internal static void StartSession() { stored.Clear(); if (Net.IsHost) stored.AddRange(Store.S.ChuteBought ?? new List<string>()); }

            internal static void TryPatch(Harmony h)
            {
                if (tried) return;
                tried = true;
                var store = TypeFinder.Find("ShipInventoryUpdated.Scripts.ChuteStore");
                var retrieve = TypeFinder.Find("ShipInventoryUpdated.Scripts.ChuteRetrieve");
                if (store == null || retrieve == null) return;
                try
                {
                    h.Patch(AccessTools.Method(store, "StoreHeldItem"), prefix: new HarmonyMethod(typeof(Chute), nameof(StorePrefix)));
                    h.Patch(AccessTools.Method(retrieve, "SpawnItemServer"), postfix: new HarmonyMethod(typeof(Chute), nameof(SpawnPostfix)));
                    Plugin.Log.LogInfo("ShipInventoryUpdated: bought items keep their mark through the chute");
                }
                catch (System.Exception e) { Plugin.Log.LogWarning("ShipInventoryUpdated: couldn't follow bought items through the chute: " + e.GetBaseException().Message); }
            }

            static string Key(string name, int value) => name + "|" + value;

            /// <summary>The storing player's game: a bought item is going in; the host notes it.</summary>
            static void StorePrefix(GameNetcodeStuff.PlayerControllerB player)
            {
                var g = player != null ? player.currentlyHeldObjectServer : null;
                if (g == null || g.itemProperties == null || !Is(g)) return;
                Net.Send(new Request { Type = "chutebought", Item = g.itemProperties.itemName, Value = g.scrapValue });
            }

            internal static void OnHost(Request r) { if (!string.IsNullOrEmpty(r.Item)) stored.Add(Key(r.Item, r.Value)); }

            /// <summary>Host: an item came out of the chute. Its value is in the chute's own record.</summary>
            static void SpawnPostfix(object[] __args, NetworkObject __result)
            {
                if (!Net.IsHost || __result == null || stored.Count == 0) return;
                var g = __result.GetComponent<GrabbableObject>();
                if (g?.itemProperties == null) return;
                int value = __args != null && __args.Length > 0 && __args[0] != null ? Traverse.Create(__args[0]).Field("SCRAP_VALUE").GetValue<int>() : g.scrapValue;
                if (stored.Remove(Key(g.itemProperties.itemName, value))) Mark(g, "out of the chute");
            }
        }
    }
}
