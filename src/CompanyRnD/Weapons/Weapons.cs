using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using LethalLib.Modules;
using Unity.Netcode;
using UnityEngine;
using NetworkPrefabs = LethalLib.Modules.NetworkPrefabs;

namespace CompanyRnD
{
    /// <summary>Weapons (TECH-TREE "Weapons").
    /// - Breaching Hammer, Frag Grenade, Portable Mine: copies of the vanilla shovel and stun grenade with our own
    ///   models (recoloured if a model is missing), made when the game starts its network (copies of game objects can only be made once they exist).
    /// - Company Shotgun: the vanilla shotgun plus shells.
    /// - Portable Mine: places a real vanilla landmine, which enemies can set off too.
    /// - Turret SMG, Arc Rifle, Shrink Ray, Freeze Ray: battery guns (GearItem), recharged on the ship's charger.</summary>
    internal static partial class Weapons
    {
        internal class Copy { public string GearId, Name, From, Model; public float Size = 1f, Lift; /* higher off the ground, m: our models are thicker */ public Vector3 Turn; public Color Tint; public Item Item; public GameObject Prefab; }
        public const string HammerName = "Breaching Hammer", FragName = "Frag Grenade", MineName = "Portable Mine";
        static readonly List<Copy> copies = new List<Copy>
        {
            new Copy { GearId = "hammer", Name = HammerName, From = "Shovel", Model = "BreachingHammer", Lift = 0.06f, Tint = new Color(1f, 0.55f, 0.25f) },
            new Copy { GearId = "frag", Name = FragName, From = "Stun grenade", Model = "FragGrenade", Lift = 0.03f, Size = 0.6f, Turn = new Vector3(-22f, -95f, -94f), Tint = new Color(0.45f, 0.6f, 0.3f) },
            new Copy { GearId = "mine", Name = MineName, From = "Stun grenade", Model = "PortableMine", Size = 0.75f, Turn = new Vector3(22f, 85f, 94f), Tint = new Color(1f, 0.5f, 0.15f) },
        };
        static bool made;

        /// <summary>The last moment to add network prefabs: the weapon copies, kits and ammo are made here.</summary>
        [HarmonyPatch(typeof(GameNetworkManager), "Start")]
        internal static class MakeCopiesPatch
        {
            // a prefix, so the copies are registered before LethalLib hands its list to the network
            [HarmonyPrefix] static void Prefix() { MakeCopies(); Kits.Register(); Ammo.Register(); } // ammo last (saves keep items by their place)
        }

        static void MakeCopies()
        {
            if (made) return;
            var nm = NetworkManager.Singleton;
            var cfg = nm?.NetworkConfig?.Prefabs;
            if (cfg == null) { Plugin.Log.LogWarning("Weapons: network prefab list not ready; hammer and grenades unavailable"); return; }
            // the game's prefabs sit in its prefab lists; the flat list may only be filled once the network starts
            var prefabs = (cfg.Prefabs ?? new List<NetworkPrefab>())
                .Concat((cfg.NetworkPrefabsLists ?? new List<NetworkPrefabsList>()).Where(l => l != null).SelectMany(l => l.PrefabList))
                .Select(p => p?.Prefab).Where(p => p != null).Distinct().ToList();
            made = true;
            VanillaUpgrades.MakeStockCopies(prefabs);
            CompanyShelves.MakePrefab(prefabs); // the ship cupboard's copy for the Company
            foreach (var c in copies)
            {
                var src = prefabs.FirstOrDefault(p => p.GetComponent<GrabbableObject>()?.itemProperties?.itemName == c.From);
                if (src == null) { Plugin.Log.LogWarning($"Weapons: no vanilla '{c.From}' to copy for {c.Name}"); continue; }
                var go = NetworkPrefabs.CloneNetworkPrefab(src, "CompanyRnD_" + c.GearId);
                ParentSync.Off(go); // as the game's own items; the copy keeps theirs, this makes sure
                go.AddComponent<Findable>();
                var item = Object.Instantiate(src.GetComponent<GrabbableObject>().itemProperties);
                item.name = "CompanyRnD_" + c.GearId + "Item";
                item.itemName = c.Name; item.spawnPrefab = go; item.isScrap = false; item.creditsWorth = 0;
                go.GetComponent<GrabbableObject>().itemProperties = item;
                foreach (var sn in go.GetComponentsInChildren<ScanNodeProperties>(true)) sn.headerText = c.Name;
                if (go.GetComponentInChildren<ScanNodeProperties>(true) == null)
                {
                    // some vanilla items (the stun grenade) have no scan node; the game logs an error for every copy without one
                    var scan = new GameObject("ScanNode"); scan.transform.SetParent(go.transform, false);
                    int scanLayer = LayerMask.NameToLayer("ScanNode"); if (scanLayer >= 0) scan.layer = scanLayer;
                    var sc = scan.AddComponent<BoxCollider>(); sc.isTrigger = true; sc.size = Vector3.one * 0.4f;
                    var node = scan.AddComponent<ScanNodeProperties>();
                    node.headerText = c.Name; node.subText = "Company R&D gear"; node.nodeType = 0; node.maxRange = 13; node.minRange = 1; node.requiresLineOfSight = true;
                }
                if (UseModel(go, c)) item.verticalOffset += c.Lift;
                else
                    foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                        r.sharedMaterials = r.sharedMaterials.Select(m => Tint(m, c.Tint)).ToArray();
                var sg = go.GetComponent<StunGrenadeItem>();
                // (the owner's rule: nothing CRD makes is ever used up): the grenade's casing stays when it goes off, and
                // reloads from a Frag Refill or Mine Charge (Ammo.cs, Weapons.Spent.cs). Whether it's empty is kept in our own
                // save (Bought.SavePatch), not the game's item data: a new saved number would shift every other item's in old saves.
                if (sg != null) sg.DestroyGrenade = false;
                if (c.GearId == "hammer")
                {
                    var sh = go.GetComponent<Shovel>(); if (sh != null) sh.shovelHitForce = 2;
                    item.weight = Mathf.Max(item.weight, 1.12f); // heavier than a shovel
                }
                Items.RegisterItem(item);
                c.Item = item; c.Prefab = go;
                Plugin.Log.LogInfo($"Made {c.Name} from the vanilla {c.From}.");
            }
        }

        /// <summary>Puts our model in place of the copied one: centred where that was, with its longest side the same length
        /// (times Size). The old renderers are removed, not hidden: the game turns hidden ones back on whenever the item
        /// is pocketed or taken out.</summary>
        static bool UseModel(GameObject go, Copy c)
        {
            var own = Stations.Bundle?.LoadAsset<GameObject>("CompanyRnD_Prop_" + c.Model);
            if (own == null) { Plugin.Log.LogWarning($"{c.Name}: no model {c.Model}; using a recoloured {c.From}"); return false; }
            var copy = Stations.VisualCopy(go);
            var was = UsableItems.MeshBounds(copy);
            Object.DestroyImmediate(copy);
            var look = Object.Instantiate(own);
            var now = UsableItems.MeshBounds(look);
            if (was == null || now == null) { Object.DestroyImmediate(look); return false; }
            foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                if (r is MeshRenderer || r is SkinnedMeshRenderer) Object.DestroyImmediate(r, true);
            look.name = "Look";
            look.transform.SetParent(go.transform, false);
            // the copied item's own scale applies to everything inside it: undo it, since "was" already includes it
            var s = go.transform.localScale;
            look.transform.localPosition = new Vector3(was.Value.center.x / s.x, was.Value.center.y / s.y, was.Value.center.z / s.z);
            look.transform.localRotation = Quaternion.Euler(c.Turn);
            look.transform.localScale = Vector3.one * (Longest(was.Value.size) / Longest(now.Value.size) * c.Size / s.x);
            foreach (var t in look.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = go.layer;
            go.GetComponent<GrabbableObject>().mainObjectRenderer = look.GetComponentInChildren<MeshRenderer>();
            return true;
        }
        static float Longest(Vector3 v) => Mathf.Max(0.001f, v.x, v.y, v.z);

        static Material Tint(Material src, Color tint)
        {
            if (src == null) return null;
            var t = new Material(src) { name = src.name + "_rnd" };
            if (t.HasProperty("_BaseColor")) t.SetColor("_BaseColor", src.GetColor("_BaseColor") * tint);
            return t;
        }

        /// <summary>One of our weapons made from a vanilla item (hammer, frag grenade, mine)?</summary>
        public static bool IsCopy(string itemName) => copies.Any(c => c.Name == itemName);
        static bool Is(GrabbableObject g, string name) => g != null && g.itemProperties != null && g.itemProperties.itemName == name;
        static float Level(string gearId) => Rules.Effect(gearId, Store.S.Progress(gearId).EffectLevel);
    }
}
