using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    // Self-test: every item with its own model is held and dropped, with screenshots. See SelfTest.cs.
    internal static partial class SelfTest
    {
        /// <summary>Picks up each item that has its own model (with the game's own grab), checks that the model is the only
        /// thing showing, and saves a screenshot of it in hand and one of the effects list, for a person to look at
        /// (BepInEx/CompanyRnD-looks). Also notes which way the player faces in the item's own axes, to work out turns.</summary>
        static IEnumerator LooksFlow()
        {
            var dir = Path.Combine(BepInEx.Paths.BepInExRootPath, "CompanyRnD-looks");
            try { if (Directory.Exists(dir)) Directory.Delete(dir, true); Directory.CreateDirectory(dir); }
            catch (Exception e) { Fail("looks: screenshot folder", e.GetBaseException().Message); yield break; }
            var want = new List<(string item, string model)> { ("Shovel", null), ("Stun grenade", null), ("Pro-flashlight", null) }; // to compare with
            want.AddRange(new[] { "scare", "flare", "arc", "shrink", "freeze", "decoy", "sporebomb", "slimetrap", "cloak", "stasis" }.Select(id => (Catalog.Get(id).Name, Catalog.Get(id).Model)));
            want.AddRange(new[] { (Weapons.HammerName, "BreachingHammer"), (Weapons.FragName, "FragGrenade"), (Weapons.MineName, "PortableMine"),
                (Kits.NameFor(Catalog.Get("plating")), "GearKit"), (Specimens.TissueItems[0], "SampleVial") });
            var p = P;
            foreach (var w in want)
            {
                if (p.currentlyHeldObjectServer != null) { p.DiscardHeldObject(); yield return new WaitForSecondsRealtime(1f); }
                var it = UsableItems.SpawnByName(w.item, p.transform.position + p.transform.forward * 1.2f);
                if (it == null) { Fail($"look: {w.item}", "couldn't make one"); continue; }
                yield return new WaitForSecondsRealtime(1.5f);
                yield return Runner.GrabReturned(p, it.NetworkObjectId);
                for (float t = 0; t < 5 && p.currentlyHeldObjectServer != it; t += 0.25f) yield return new WaitForSecondsRealtime(0.25f);
                if (p.currentlyHeldObjectServer != it) Fail($"look: {w.item}", "couldn't pick it up");
                else
                {
                    yield return new WaitForSecondsRealtime(1.5f);
                    var cam = p.gameplayCamera.transform;
                    var inv = Quaternion.Inverse(it.transform.rotation);
                    Note($"look: {w.item}: ahead {(inv * cam.forward).ToString("F2")}, up {(inv * cam.up).ToString("F2")}, size {UsableItems.MeshBounds(it.gameObject)?.size.ToString("F2")}, scale {it.transform.lossyScale.ToString("F2")}");
                    if (w.model != null)
                        Check($"look: {w.item} shows only its own model", () =>
                        {
                            var names = it.GetComponentsInChildren<MeshRenderer>().Where(r => r.enabled).Select(r => r.GetComponent<MeshFilter>()?.sharedMesh?.name ?? "(no mesh)").Distinct().ToList();
                            return names.Count == 1 && names[0] == w.model ? null : "shows " + string.Join(", ", names);
                        });
                    if (w.model == "SampleVial") yield return new WaitForSecondsRealtime(7f); // until the research tip has gone
                    ScreenCapture.CaptureScreenshot(Path.Combine(dir, w.item.Replace(" ", "") + ".png"));
                    yield return new WaitForSecondsRealtime(0.75f);
                    if (Weapons.IsCopy(w.item)) Check($"look: {w.item} isn't research scrap", () => Runner.Researchable(it) ? "the bench would take it" : null);
                    p.DiscardHeldObject();
                    yield return new WaitForSecondsRealtime(2f);
                    // on the ground: is it the right way up, and touching the floor?
                    var rends = it != null ? it.GetComponentsInChildren<MeshRenderer>().Where(r => r.enabled).ToList() : new List<MeshRenderer>();
                    if (rends.Count > 0)
                    {
                        var b = rends[0].bounds; foreach (var r in rends) b.Encapsulate(r.bounds);
                        var look = it.transform.Find("Look");
                        float? gap = Physics.Raycast(b.center + Vector3.up * 0.3f, Vector3.down, out var floor, 4f, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore)
                            ? b.min.y - floor.point.y : (float?)null;
                        if (w.model != null)
                            Check($"ground: {w.item} rests on the floor, the right way up", () => gap == null ? "no floor found"
                                : gap < -0.05f || gap > 0.06f ? $"{gap:0.00} m off the floor"
                                : UsableItems.RestUp.TryGetValue(w.model, out var up) && (look == null || Vector3.Dot(look.TransformDirection(up), Vector3.up) < 0.95f) ? "wrong side up" : null);
                        Note($"ground: {w.item}: gap {(gap == null ? "?" : gap.Value.ToString("F2"))}, model's up is {(look != null ? look.up.ToString("F2") : "?")}, size {b.size.ToString("F2")}");
                    }
                }
                if (it != null && it.NetworkObject.IsSpawned) it.NetworkObject.Despawn(true);
            }
            EffectsHud.Start("stim", 30f, 1f); EffectsHud.Start("jammer", 12f, 1f);
            yield return new WaitForSecondsRealtime(1f);
            ScreenCapture.CaptureScreenshot(Path.Combine(dir, "EffectsList.png"));
            yield return new WaitForSecondsRealtime(1f);
            Check("looks: screenshots saved", () => Directory.GetFiles(dir, "*.png").Length > want.Count / 2 ? null : $"only {Directory.GetFiles(dir, "*.png").Length}");
        }
    }
}
