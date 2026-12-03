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
                        // someone who thought it had uses left (joined late, or was handed it) finds out it's empty
                        if (r.Slot <= 0 && gi.playerHeldBy != null && gi.playerHeldBy == Local && Local.currentlyHeldObjectServer == gi) Local.DespawnHeldObject();
                    }
                }
                return;
            }
            if (r.Type == "consume")
            {
                var p = Local;
                // slot 50 is the game's utility-belt slot, where one-handed tools like the boombox go
                var held = p == null ? null : r.Slot == 50 ? p.ItemOnlySlot
                    : p.ItemSlots != null && r.Slot >= 0 && r.Slot < p.ItemSlots.Length ? p.ItemSlots[r.Slot] : null;
                if (held != null && held.itemProperties.itemName == r.Item)
                {
                    try
                    {
                        if (r.Slot == 50)
                        {
                            // the game's own "destroy item in slot" crashes on the belt slot (2026-11-27): drop it, then the host deletes it
                            var id = held.NetworkObjectId;
                            if (p.currentlyHeldObjectServer == held) p.DiscardHeldObject();
                            Net.Send(new Request { Type = "despawn", Name = id.ToString() });
                        }
                        else p.DestroyItemInSlotAndSync(r.Slot);
                        TestLog.Log("RESEARCH", $"consumed item=\"{r.Item}\" slot={r.Slot}");
                    }
                    catch (System.Exception e) { TestLog.Log("RESEARCH", $"consume_error item=\"{r.Item}\" slot={r.Slot} {e.GetType().Name}"); Plugin.Log.LogError(e); }
                }
                else TestLog.Log("RESEARCH", $"consume_failed item=\"{r.Item}\" slot={r.Slot} found=\"{held?.itemProperties?.itemName}\"");
            }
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
                    HUDManager.Instance?.DisplayTip("Company R&D", r.Text, false, false, "");
                }
            }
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
