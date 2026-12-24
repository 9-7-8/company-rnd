using System.Linq;
using GameNetcodeStuff;
using UnityEngine;

namespace CompanyRnD
{
    // Replies from the host, in every player's game. See Runner.cs.
    internal partial class Runner
    {
        // ---------------- replies from host ----------------
        public static void OnReply(Reply r)
        {
            if (r == null) return;
            if (r.Type == "shrink") { Weapons.Shrink(r.NetId, r.Slot); return; }
            if (r.Type == "value") { StartOfRound.Instance?.StartCoroutine(UsableItems.SetValue(r.NetId, r.Slot)); return; }
            if (r.Type == "lamp") { GearEffects.SetLamp(r.NetId, r.Slot != 0); return; }
            if (r.Type == "beam" && r.Pos != null && r.Pos.Length >= 6)
            {
                if (r.Item == "hook")
                {
                    if (Local != null && (int)Local.playerClientId != r.Slot)
                    {
                        var holder = new GameObject("CompanyRnD.RopeStart"); holder.transform.position = new Vector3(r.Pos[0], r.Pos[1], r.Pos[2]);
                        Object.Destroy(holder, 2f);
                        // other players see the claw leave that player's gun, if it's in view
                        var shooter = StartOfRound.Instance.allPlayerScripts.FirstOrDefault(x => x != null && (int)x.playerClientId == r.Slot);
                        var gunItem = shooter?.currentlyHeldObjectServer;
                        var claw = UsableItems.ClawOf(gunItem);
                        StartOfRound.Instance.StartCoroutine(Specimens.Rope(gunItem != null ? gunItem.transform : holder.transform, new Vector3(r.Pos[3], r.Pos[4], r.Pos[5]), 1f, claw));
                    }
                    return;
                }
                Weapons.Beam(r.Item, r.Pos); return;
            }
            if (r.Type == "jam" && r.Pos != null && r.Pos.Length >= 5) { GearUse.Jam(r.Pos); return; }
            if (r.Type == "stun" && r.Pos != null && r.Pos.Length > 0) { Weapons.StunHere(r.NetId, r.Pos[0]); return; }
            if (r.Type == "chill" && r.Pos != null && r.Pos.Length > 0) { FreezeRay.Chill(r.NetId, r.Slot, r.Pos[0]); return; }
            if (r.Type == "frozen" && r.Pos != null && r.Pos.Length > 0) { FreezeRay.Freeze(r.NetId, r.Pos[0]); return; }
            if (r.Type == "cloak" && r.Pos != null && r.Pos.Length > 0) { Specimens.Cloak(r.NetId, r.Pos[0]); return; }
            if (r.Type == "placedgone") { Specimens.Gone(r.NetId); return; }
            if (r.Type == "placed" && r.Pos != null && r.Pos.Length >= 4) { Specimens.Placed(r.Item, r.Slot, r.Pos, r.NetId); return; }
            if (r.Type == "sampled") { Specimens.MarkSampled(r.NetId); return; }
            if (r.Type == "uses")
            {
                // the host set how many uses a gear item has (crd test: unlimited)
                if (Unity.Netcode.NetworkManager.Singleton != null && Unity.Netcode.NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(r.NetId, out var no))
                {
                    var gi = no.GetComponent<GearItem>();
                    if (gi != null)
                    {
                        gi.UsesLeft = r.Slot;
                        gi.RefreshTips();
                        // 0.20.7: an empty item stays where it is (recharge or reload it); nothing is taken away
                    }
                }
                return;
            }
            if (r.Type == "rearm") { Weapons.Rearm(r.NetId); return; } // 0.20.7: a reloaded grenade
            if (r.Type == "spent") { StartOfRound.Instance?.StartCoroutine(Weapons.MarkSpentSoon(r.NetId)); return; } // 0.20.7: an empty casing
            if (r.Type == "consume") Consume(r);
            else if (r.Type == "unslot") Unslot(r.NetId);
            else if (r.Type == "grab")
            {
                var p = Local;
                if (p != null) p.StartCoroutine(GrabReturned(p, r.NetId));
            }
            else if (r.Type == "flare" && r.Pos != null && r.Pos.Length >= 4) GearUse.Flare(r.Pos);
            else if (r.Type == "notice")
            {
                if (r.Robot >= 0 && r.Anim != null) Stations.PlayOnce(r.Robot, r.Anim, 1.6f);
                if (r.Text != lastNotice)
                {
                    lastNotice = r.Text;
                    Tips.Show(r.Text);
                }
            }
        }

        /// <summary>The host took the item this player handed in (research scrap, a used kit). Found by its network id, not
        /// only by slot number: the host's copy of a player's slots can be out of step with the player's own (2026-12-04, a
        /// given Big bolt stayed in the giver's hand on both screens while the game deleted what the host thought was in that
        /// slot). This game clears its own slot, then asks the host to have everyone else clear theirs and delete it.</summary>
        static void Consume(Reply r)
        {
            var p = Local;
            if (p == null) return;
            GrabbableObject held = null;
            var sm = Unity.Netcode.NetworkManager.Singleton?.SpawnManager;
            if (r.NetId != 0 && sm != null && sm.SpawnedObjects.TryGetValue(r.NetId, out var no)) held = no.GetComponent<GrabbableObject>();
            // no id (an older host): the slot it named, as before. Slot 50 is the game's utility-belt slot
            if (held == null && r.NetId == 0)
                held = r.Slot == 50 ? p.ItemOnlySlot : p.ItemSlots != null && r.Slot >= 0 && r.Slot < p.ItemSlots.Length ? p.ItemSlots[r.Slot] : null;
            int slot = SlotOf(p, held);
            if (held == null || slot < 0 || held.itemProperties.itemName != r.Item)
            {
                TestLog.Log("RESEARCH", $"consume_failed item=\"{r.Item}\" slot={r.Slot} found=\"{held?.itemProperties?.itemName}\" in_slot={slot}");
                return;
            }
            try
            {
                ClearSlot(p, held, slot);
                Net.Send(new Request { Type = "consumed", NetId = held.NetworkObjectId });
                TestLog.Log("RESEARCH", $"consumed item=\"{r.Item}\" slot={slot} asked_slot={r.Slot}");
            }
            catch (System.Exception e) { TestLog.Log("RESEARCH", $"consume_error item=\"{r.Item}\" slot={slot} {e.GetType().Name}"); Plugin.Log.LogError(e); }
        }

        /// <summary>Everyone else: take a used-up item out of whichever player's slots it is in, on this game's copy.</summary>
        static void Unslot(ulong id)
        {
            var sm = Unity.Netcode.NetworkManager.Singleton?.SpawnManager;
            if (sm == null || !sm.SpawnedObjects.TryGetValue(id, out var no)) return;
            var g = no.GetComponent<GrabbableObject>();
            if (g == null) return;
            foreach (var pl in StartOfRound.Instance.allPlayerScripts)
            {
                if (pl == null || pl == Local) continue; // our own slots were cleared when we handed it in
                int slot = SlotOf(pl, g);
                if (slot >= 0) { ClearSlot(pl, g, slot); TestLog.Log("RESEARCH", $"unslot item=\"{g.itemProperties.itemName}\" player={pl.playerClientId} slot={slot}"); }
            }
            g.EnableItemMeshes(false); // gone from view now, before the host's delete arrives
        }

        /// <summary>Which of this player's slots holds the item (50 = the utility belt), or -1.</summary>
        static int SlotOf(PlayerControllerB pl, GrabbableObject g)
        {
            if (pl == null || g == null) return -1;
            if ((object)pl.ItemOnlySlot == g) return 50;
            if (pl.ItemSlots != null) for (int i = 0; i < pl.ItemSlots.Length; i++) if ((object)pl.ItemSlots[i] == g) return i;
            return -1;
        }

        /// <summary>What the game's DestroyItemInSlot does, for one exact item and without deleting it (the host deletes it
        /// once everyone has cleared their copy). Also safe on the belt slot, where the game's own version crashes.</summary>
        static void ClearSlot(PlayerControllerB pl, GrabbableObject g, int slot)
        {
            bool owner = pl == Local;
            var hud = HUDManager.Instance;
            pl.carryWeight = Mathf.Clamp(pl.carryWeight - (EcWeight.Of(g) - 1f), 1f, 10f); // the weight it really added (0.20.9: Extermination Crew's WeightOf)
            if (pl.isHoldingObject && pl.currentItemSlot == slot)
            {
                pl.isHoldingObject = false;
                pl.twoHanded = false;
                if (owner)
                {
                    pl.playerBodyAnimator.SetBool("cancelHolding", true);
                    pl.playerBodyAnimator.SetTrigger("Throw");
                    if (hud != null) { hud.holdingTwoHandedItem.enabled = false; hud.ClearControlTips(); }
                    pl.activatingItem = false;
                }
            }
            if (owner && hud != null)
            {
                if (slot == 50) hud.itemOnlySlotIcon.enabled = false;
                else if (slot < hud.itemSlotIcons.Length) hud.itemSlotIcons[slot].enabled = false;
            }
            if ((object)pl.currentlyHeldObjectServer == g)
            {
                if (owner) { pl.SetSpecialGrabAnimationBool(false, g); g.DiscardItemOnClient(); }
                pl.currentlyHeldObjectServer = null;
            }
            if ((object)pl.currentlyHeldObject == g) pl.currentlyHeldObject = null;
            if (slot == 50) pl.ItemOnlySlot = null; else pl.ItemSlots[slot] = null;
            g.EnableItemMeshes(false);
            if (owner) StartOfRound.Instance.SendChangedWeightEvent();
        }

        /// <summary>The host put the scrap back on the bench; pick it up the normal way (you're looking right at it).</summary>
        internal static System.Collections.IEnumerator GrabReturned(PlayerControllerB p, ulong id)
        {
            var sm = Unity.Netcode.NetworkManager.Singleton?.SpawnManager;
            float until = Time.time + 3f;
            Unity.Netcode.NetworkObject no = null;
            while (Time.time < until && (sm == null || !sm.SpawnedObjects.TryGetValue(id, out no))) yield return null;
            yield return new WaitForSeconds(0.25f); // let it settle on the bench
            if (no == null || p.FirstEmptyItemSlot(null) < 0) yield break;
            var g = no.GetComponent<GrabbableObject>();
            if (g == null || g.isHeld) yield break;
            // aim the grab ray at it for this one call, then put the view back
            var cam = p.gameplayCamera.transform;
            var keep = cam.rotation;
            cam.rotation = Quaternion.LookRotation(g.transform.position - cam.position);
            p.BeginGrabObject();
            cam.rotation = keep;
        }
    }
}
