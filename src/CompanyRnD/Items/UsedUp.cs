using System;
using System.Collections;
using System.Collections.Generic;
using GameNetcodeStuff;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Takes a used-up item out of a player's hand once, and makes sure nobody is left holding nothing.
    /// The bug (the owner: "using up the lidar pulse made it bugged and stuck in my hand"): on the host, the
    /// "spend" message is handled straight away, its "uses: 0" answer already took the item out of the hand, and then the
    /// gear's own code did it a second time. The game's second despawn threw ("Object is not spawned") before it told
    /// the player's game the throw was over, so <c>throwingObject</c> stayed on, and the game never clears that on death,
    /// revive, orbit or landing: no grabbing, dropping, switching or using anything for the rest of the session.</summary>
    internal static class UsedUp
    {
        static readonly HashSet<int> done = new HashSet<int>();

        /// <summary>True once this item has been taken out of someone's hand as used up (so nothing does it twice).</summary>
        public static bool Already(GrabbableObject item) => item != null && done.Contains(item.GetInstanceID());

        /// <summary>The player's game that holds it: the used-up item leaves the hand, for everyone, exactly once.</summary>
        public static void Take(PlayerControllerB p, GrabbableObject item)
        {
            if (p == null || item == null || !done.Add(item.GetInstanceID())) return;
            var no = item.NetworkObject;
            bool spawned = no != null && no.IsSpawned;
            if (spawned && p.currentlyHeldObjectServer == item)
            {
                try { p.DespawnHeldObject(); }
                catch (Exception e) { Plugin.Log.LogWarning($"Used-up {item.itemProperties?.itemName}: the game's despawn failed ({e.GetType().Name}); clearing the hand by hand"); }
            }
            else if (spawned) Net.Send(new Request { Type = "despawn", Name = no.NetworkObjectId.ToString() });
            if (!spawned) Clear(p, item, true); // nothing the game can despawn: just empty the hand here
            p.StartCoroutine(MakeSure(p, item));
        }

        /// <summary>A second later: the item is gone and the hand is free, whatever happened to the despawn.</summary>
        static IEnumerator MakeSure(PlayerControllerB p, GrabbableObject item)
        {
            yield return new WaitForSeconds(1f);
            if (p == null) yield break;
            if (item != null)
            {
                var no = item.NetworkObject;
                if (no != null && no.IsSpawned)
                {
                    if (Net.IsHost) { try { no.Despawn(true); } catch (Exception e) { Plugin.Log.LogWarning($"Used-up item despawn: {e.Message}"); } }
                    else Net.Send(new Request { Type = "despawn", Name = no.NetworkObjectId.ToString() });
                    yield return new WaitForSeconds(1f);
                    if (p == null) yield break;
                }
                if (item != null && (no == null || !no.IsSpawned)) { Clear(p, item, true); UnityEngine.Object.Destroy(item.gameObject); }
            }
            Clear(p, item, true);
        }

        /// <summary>An item reference that points at nothing usable: destroyed, or a networked item that isn't spawned.</summary>
        static bool Dead(GrabbableObject g)
        {
            if ((object)g == null) return false;
            if (g == null) return true; // destroyed
            var nm = NetworkManager.Singleton;
            var no = g.NetworkObject;
            return nm != null && nm.IsListening && no != null && !no.IsSpawned;
        }

        static bool Is(GrabbableObject a, GrabbableObject item) => (object)a != null && ((object)a == (object)item || Dead(a));

        /// <summary>Empties every hold on this item (and on anything destroyed or unspawned) for this player, and resets the
        /// flags a broken despawn leaves on. <paramref name="item"/> may be null: then only dead references go.</summary>
        internal static bool Clear(PlayerControllerB p, GrabbableObject item, bool resetFlags)
        {
            if (p == null) return false;
            bool changed = false;
            var hud = HUDManager.Instance;
            bool mine = p == StartOfRound.Instance?.localPlayerController;
            if (p.ItemSlots != null)
                for (int i = 0; i < p.ItemSlots.Length; i++)
                    if (Is(p.ItemSlots[i], item))
                    {
                        p.ItemSlots[i] = null; changed = true;
                        if (mine && hud != null && hud.itemSlotIcons != null && i < hud.itemSlotIcons.Length) hud.itemSlotIcons[i].enabled = false;
                    }
            if (Is(p.ItemOnlySlot, item))
            {
                p.ItemOnlySlot = null; changed = true;
                if (mine && hud?.itemOnlySlotIcon != null) hud.itemOnlySlotIcon.enabled = false;
            }
            var held = p.currentlyHeldObjectServer;
            bool heldGone = (object)held == null || Is(held, item);
            if (heldGone && (object)held != null)
            {
                p.currentlyHeldObjectServer = null; changed = true;
            }
            if (Is(p.currentlyHeldObject, item)) { p.currentlyHeldObject = null; changed = true; }
            if (heldGone && resetFlags)
            {
                if (p.isHoldingObject || p.twoHanded || p.twoHandedAnimation || p.activatingItem || p.throwingObject) changed = true;
                p.isHoldingObject = false;
                p.twoHanded = false;
                p.twoHandedAnimation = false;
                p.activatingItem = false;
                p.throwingObject = false;
                if (p.isGrabbingObjectAnimation && ((object)p.currentlyGrabbingObject == null || Dead(p.currentlyGrabbingObject)))
                { p.isGrabbingObjectAnimation = false; changed = true; }
                try { p.playerBodyAnimator?.SetBool("cancelHolding", false); p.playerBodyAnimator?.SetBool("Grab", false); } catch { /* an animator without these parameters (a model-replacement mod): nothing to reset */ }
                if (mine && hud != null)
                {
                    if (hud.holdingTwoHandedItem != null) hud.holdingTwoHandedItem.enabled = false;
                    if (changed) { try { hud.ClearControlTips(); } catch { /* the HUD is mid-teardown: the tips go with it */ } }
                }
            }
            if (changed)
            {
                // the weight of what's really left in the slots
                float w = 1f;
                if (p.ItemSlots != null) foreach (var s in p.ItemSlots) if (s != null && s.itemProperties != null) w += EcWeight.Extra(s);
                if (p.ItemOnlySlot != null && p.ItemOnlySlot.itemProperties != null) w += EcWeight.Extra(p.ItemOnlySlot);
                p.carryWeight = Mathf.Clamp(w, 1f, 10f);
                Plugin.Log.LogInfo($"Cleared a used-up or missing item from player #{p.playerClientId}'s hands");
            }
            return changed;
        }

        // ---------------- safety net: every game, every player ----------------

        /// <summary>For each player: since when their hands have pointed at nothing usable (or been "throwing" with nothing in hand).</summary>
        static readonly Dictionary<int, float> stuckSince = new Dictionary<int, float>();
        static float nextCheck;

        /// <summary>Twice a second, on every game: a held reference to a destroyed or unspawned object, or a "throw" with
        /// nothing in hand, that has lasted 2 seconds is cleared (the game itself never does, even on death or revive).</summary>
        internal static void Watch()
        {
            if (Time.unscaledTime < nextCheck) return;
            nextCheck = Time.unscaledTime + 0.5f;
            var sor = StartOfRound.Instance;
            if (sor?.allPlayerScripts == null) return;
            foreach (var p in sor.allPlayerScripts)
            {
                if (p == null) continue;
                int key = p.GetInstanceID();
                if (!Stuck(p)) { stuckSince.Remove(key); continue; }
                if (!stuckSince.TryGetValue(key, out var since)) { stuckSince[key] = Time.unscaledTime; continue; }
                if (Time.unscaledTime - since < 2f) continue;
                stuckSince.Remove(key);
                Clear(p, null, true);
            }
        }

        static bool Stuck(PlayerControllerB p)
        {
            if (Dead(p.currentlyHeldObjectServer) || Dead(p.currentlyHeldObject) || Dead(p.ItemOnlySlot)) return true;
            if (p.ItemSlots != null) foreach (var s in p.ItemSlots) if (Dead(s)) return true;
            // the throw (or hold) never finished, and there's nothing in hand any more
            bool empty = p.currentlyHeldObjectServer == null;
            return empty && (p.throwingObject || p.isHoldingObject || p.twoHanded);
        }

        /// <summary>Revive, landing: a clean start for every player's hands (only what points at nothing is touched).</summary>
        internal static void SweepAll()
        {
            var sor = StartOfRound.Instance;
            if (sor?.allPlayerScripts == null) return;
            stuckSince.Clear();
            foreach (var p in sor.allPlayerScripts) if (p != null && Stuck(p)) Clear(p, null, true);
            done.Clear(); // the used-up items are long gone by now
        }

        // The local player's own Update drives the twice-a-second hands check (Watch keeps its own timer).
        [HarmonyPatch(typeof(PlayerControllerB), "Update")]
        static class WatchPatch { static void Postfix(PlayerControllerB __instance) { if (__instance != null && __instance == StartOfRound.Instance?.localPlayerController) Watch(); } }

        // Everyone is brought back at the end of a day: every player's hands start clean.
        [HarmonyPatch(typeof(StartOfRound), "ReviveDeadPlayers")]
        static class RevivePatch { static void Postfix() { try { SweepAll(); } catch (Exception e) { Plugin.Log.LogWarning($"Hands check on revive: {e.Message}"); } } }

        // The same clean start as the ship lands.
        [HarmonyPatch(typeof(StartOfRound), "OnShipLandedMiscEvents")]
        static class LandPatch { static void Postfix() { try { SweepAll(); } catch (Exception e) { Plugin.Log.LogWarning($"Hands check on landing: {e.Message}"); } } }
    }
}
