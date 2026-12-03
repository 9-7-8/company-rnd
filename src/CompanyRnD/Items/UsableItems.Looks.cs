using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    // Usable gear without its own model: borrowing and tinting a vanilla item's look, and the game's shaders. See UsableItems.cs.
    internal static partial class UsableItems
    {
        /// <summary>Once the game's items exist: put a recoloured copy of the vanilla model on each, and borrow its
        /// sounds, icon and how it's held.</summary>
        public static void BorrowLooks()
        {
            Weapons.BorrowSounds();
            Specimens.BorrowSounds();
            var all = StartOfRound.Instance?.allItemsList?.itemsList;
            if (all == null) return;
            foreach (var m in made)
            {
                var v = all.FirstOrDefault(i => i != null && i.itemName == m.Look);
                if (v?.spawnPrefab == null) { Plugin.Log.LogWarning($"{m.Item.itemName}: no vanilla '{m.Look}' to borrow a look from"); continue; }
                var old = m.Prefab.transform.Find("Look");
                if (!m.HasModel && old != null && old.GetComponent<MeshFilter>() != null && old.GetComponent<MeshFilter>().sharedMesh != null
                    && old.childCount == 0 && old.name == "Look" && old.GetComponent<MeshRenderer>() != null)
                {
                    Object.DestroyImmediate(old.gameObject, true);
                    var look = m.OwnLook?.Invoke() ?? (Catalog.Get(m.Id)?.ModelFrom == "Turret" ? TurretGun() : null);
                    if (look == null) look = Stations.VisualCopy(v.spawnPrefab);
                    look.name = "Look";
                    look.transform.SetParent(m.Prefab.transform, false);
                    foreach (var r in look.GetComponentsInChildren<MeshRenderer>())
                        r.sharedMaterials = r.sharedMaterials.Select(mat => Tint(mat, m.Tint, GlowsFor(m.Id))).ToArray();
                    var rends = look.GetComponentsInChildren<MeshRenderer>(true);
                    if (rends.Length > 0) m.Prefab.GetComponent<GrabbableObject>().mainObjectRenderer = rends[0];
                    // bounds from the meshes themselves: renderer bounds are empty while the prefab is inactive
                    Bounds? b = null;
                    foreach (var mf in look.GetComponentsInChildren<MeshFilter>(true))
                    {
                        if (mf.sharedMesh == null) continue;
                        var mb = mf.sharedMesh.bounds;
                        for (int cx = -1; cx <= 1; cx += 2) for (int cy = -1; cy <= 1; cy += 2) for (int cz = -1; cz <= 1; cz += 2)
                        {
                            var corner = m.Prefab.transform.InverseTransformPoint(mf.transform.TransformPoint(mb.center + Vector3.Scale(mb.extents, new Vector3(cx, cy, cz))));
                            if (b == null) b = new Bounds(corner, Vector3.zero); else { var x = b.Value; x.Encapsulate(corner); b = x; }
                        }
                    }
                    if (b != null)
                    {
                        var box = m.Prefab.GetComponent<BoxCollider>(); box.center = b.Value.center; box.size = Vector3.Max(b.Value.size, Vector3.one * 0.08f);
                        var scanBox = m.Prefab.transform.Find("ScanNode")?.GetComponent<BoxCollider>(); if (scanBox != null) scanBox.size = box.size + Vector3.one * 0.15f;
                    }
                }
                var it = m.Item;
                it.itemIcon = v.itemIcon; it.grabSFX = v.grabSFX; it.dropSFX = v.dropSFX; it.pocketSFX = v.pocketSFX; it.throwSFX = v.throwSFX;
                if (m.Hold != null) v = all.FirstOrDefault(i => i != null && i.itemName == m.Hold && i.spawnPrefab != null) ?? v;
                it.grabAnim = v.grabAnim; it.useAnim = v.useAnim; it.grabAnimationTime = v.grabAnimationTime;
                it.positionOffset = v.positionOffset; it.rotationOffset = v.rotationOffset; it.restingRotation = v.restingRotation;
                it.verticalOffset = v.verticalOffset; it.floorYOffset = v.floorYOffset; it.twoHanded = false; it.twoHandedAnimation = false;
                SetRest(m);
                if (m.Heavy)
                {
                    // carried in both hands, and rests upright on the ground (its pivot is in the middle)
                    it.twoHanded = it.twoHandedAnimation = true;
                    it.restingRotation = Vector3.zero; it.floorYOffset = 0;
                    it.verticalOffset = m.Prefab.GetComponent<BoxCollider>().size.y / 2f;
                }
                if (v.clinkAudios != null) it.clinkAudios = v.clinkAudios;
                // the Scare Horn honks like the air horn
                var tzp = v.spawnPrefab.GetComponent<TetraChemicalItem>();
                if (tzp != null && tzp.releaseGasSFX != null) GearUse.StimClip = tzp.releaseGasSFX;
                var horn = v.spawnPrefab.GetComponent<NoisemakerProp>();
                if (horn != null && horn.noiseSFX != null && horn.noiseSFX.Length > 0) GearUse.HornClip = horn.noiseSFX[0];
            }
        }

        /// <summary>How the turret gun is turned inside the Turret SMG; adjustable live with "crd turn x y z" while holding it.</summary>
        public static Vector3 TurretTurn = new Vector3(90f, 0f, 0f);

        /// <summary>The map turret's gun without its legs (the user, 2026-11-27), sized to carry: about 0.6 m long.</summary>
        static GameObject TurretGun()
        {
            var turret = TrapItems.Prefab<Turret>()?.GetComponentInChildren<Turret>(true);
            if (turret?.turretRod == null) { Plugin.Log.LogWarning("Turret SMG: no turret found to copy"); return null; }
            var gun = Stations.VisualCopy(turret.turretRod.gameObject);
            RemoveSeeThrough(gun);
            var b = MeshBounds(gun);
            if (b == null) { Object.Destroy(gun); return null; }
            float longest = Mathf.Max(b.Value.size.x, Mathf.Max(b.Value.size.y, b.Value.size.z));
            float k = longest > 0.001f ? 1.2f / longest : 1f; // the user, 2026-11-27: twice the first size
            // centre it on the item's pivot, then shrink
            var holder = new GameObject("TurretGun");
            var turn = new GameObject("Turn"); turn.transform.SetParent(holder.transform, false);
            // the turret's rod stands its gun upright; tip it flat so the barrel points forward (the user, 2026-11-27: "upright, should be flat")
            turn.transform.localRotation = Quaternion.Euler(TurretTurn);
            gun.transform.SetParent(turn.transform, false);
            gun.transform.localPosition = -b.Value.center;
            holder.transform.localScale = Vector3.one * k;
            return holder;
        }

        /// <summary>Takes the see-through parts off a copied model.</summary>
        internal static void RemoveSeeThrough(GameObject gun)
        {
            // leave out see-through parts (laser, light cone, glass): they made the gun look translucent (the user, 2026-11-27)
            foreach (var mr in gun.GetComponentsInChildren<MeshRenderer>(true).ToList())
            {
                var mats = mr.sharedMaterials;
                bool seeThrough = mats.Any(m => m != null && (m.renderQueue >= 2501 || m.name.ToLowerInvariant().Contains("laser")
                    || m.name.ToLowerInvariant().Contains("glass") || m.name.ToLowerInvariant().Contains("light") || m.name.ToLowerInvariant().Contains("beam")));
                TestLog.Log("MODEL", $"turret_part mesh=\"{mr.GetComponent<MeshFilter>()?.sharedMesh?.name}\" mats=\"{string.Join(",", mats.Where(m => m != null).Select(m => m.name + ":" + m.renderQueue))}\" kept={!seeThrough}");
                if (seeThrough) Object.DestroyImmediate(mr.gameObject);
            }
        }

        /// <summary>The space a copied model's meshes take up, in its own axes (null if it has none).</summary>
        internal static Bounds? MeshBounds(GameObject gun)
        {
            Bounds? b = null;
            foreach (var mf in gun.GetComponentsInChildren<MeshFilter>(true))
            {
                if (mf.sharedMesh == null) continue;
                var mb = mf.sharedMesh.bounds;
                for (int cx = -1; cx <= 1; cx += 2) for (int cy = -1; cy <= 1; cy += 2) for (int cz = -1; cz <= 1; cz += 2)
                {
                    var c = gun.transform.InverseTransformPoint(mf.transform.TransformPoint(mb.center + Vector3.Scale(mb.extents, new Vector3(cx, cy, cz))));
                    if (b == null) b = new Bounds(c, Vector3.zero); else { var x = b.Value; x.Encapsulate(c); b = x; }
                }
            }
            return b;
        }

        static readonly Dictionary<(Material, Color), Material> tinted = new Dictionary<(Material, Color), Material>();
        /// <summary>Battery guns all borrow the pro-flashlight, so a tint alone can look like a plain flashlight
        /// (the user, 2026-11-27): they also glow in their colour.</summary>
        static bool GlowsFor(string gearId) { var d = Catalog.Get(gearId); return d != null && d.Battery > 0 && d.Tint != Color.white; } // not the uncoloured Turret SMG

        static Material Tint(Material src, Color tint) => Tint(src, tint, false);
        static Material Tint(Material src, Color tint, bool glow)
        {
            if (glow)
            {
                var gt = Tint(src, tint, false);
                if (gt == null) return null;
                if (tinted.TryGetValue((gt, tint), out var gg)) return gg;
                gg = new Material(gt) { name = gt.name + "_glow" };
                if (gg.HasProperty("_EmissiveColor")) { gg.SetColor("_EmissiveColor", tint * 2.5f); gg.SetColor("_EmissiveColorLDR", tint); }
                if (gg.HasProperty("_EmissionColor")) gg.SetColor("_EmissionColor", tint * 2.5f);
                gg.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                tinted[(gt, tint)] = gg;
                if (shadersFixed) UseGameShader(gg);
                return gg;
            }
            if (src == null) return null;
            if (tinted.TryGetValue((src, tint), out var t)) return t;
            t = new Material(src) { name = src.name + "_rnd" };
            if (t.HasProperty("_BaseColor")) t.SetColor("_BaseColor", src.GetColor("_BaseColor") * tint);
            if (t.HasProperty("_Color")) t.SetColor("_Color", src.GetColor("_Color") * tint);
            tinted[(src, tint)] = t;
            if (shadersFixed) UseGameShader(t);
            return t;
        }

        /// <summary>Switches a material to the game's own copy of its shader, but keeps its draw order. Setting the shader
        /// resets the order, and materials with cutouts (like the turret's, at 2475) can't be seen at 2000 (2026-11-29).</summary>
        static void UseGameShader(Material m)
        {
            var game = Shader.Find(m.shader.name);
            if (game == null) return;
            int order = m.renderQueue;
            m.shader = game;
            m.renderQueue = order;
        }

        static bool shadersFixed;
        /// <summary>Tinted copies made when the mod loads still carry the bundle's placeholder shader (bright pink in game);
        /// called once the game's own shader exists, like the bundle's materials.</summary>
        public static void FixTintedShaders()
        {
            shadersFixed = true;
            foreach (var t in tinted.Values)
            {
                if (t != null) UseGameShader(t);
            }
        }
    }

    [HarmonyPatch(typeof(StartOfRound), "Start")]
    internal static class BorrowLooksPatch
    {
        static void Postfix() => UsableItems.BorrowLooks();
    }
}
