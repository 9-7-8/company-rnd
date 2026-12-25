using System.Collections;
using System.Collections.Generic;
using System.Linq;
using LethalLib.Modules;
using Unity.Netcode;
using UnityEngine;
using NetworkPrefabs = LethalLib.Modules.NetworkPrefabs;

namespace CompanyRnD
{
    /// <summary>Gear you carry and use (LMB): Recall Beacon, Trap Jammer, Scare Horn, Stim Shot, Flare Pack; and the
    /// broken teleporter core scrap. Until real models exist, each borrows a vanilla item's model, recoloured.
    /// Prefabs are made when the mod loads (so every player's game knows them); the borrowed
    /// look is put on once the game's own items exist.</summary>
    internal static partial class UsableItems
    {
        internal class Made { public string Id, Look; public Color Tint; public Item Item; public GameObject Prefab; public bool Scrap, HasModel; public System.Func<GameObject> OwnLook; public bool Heavy; public string Model, Hold; /* held like this vanilla item instead of Look */ }
        static readonly List<Made> made = new List<Made>();
        public const string CoreName = "Broken teleporter core";
        public const string ThrusterName = "Cracked jetpack thruster";

        public static void Register()
        {
            // the scrap that the Recall Beacon is researched from
            Make(null, CoreName, "Magic 7 ball", "TeleporterCore", new Color(0.35f, 0.95f, 1f), scrap: true, rarity: 12, min: 100, max: 220, weight: 1.1f);
            // the Featherfall input (Hairdryer was the only one)
            Make(null, ThrusterName, "Large axle", "JetThruster", Color.white, scrap: true, rarity: 14, min: 60, max: 140, weight: 1.25f);
            foreach (var g in Catalog.Gear.Where(x => x.Look != null))
                Make(g.Id, g.Name, g.Look, g.Model, g.Tint, scrap: false, rarity: 0, min: 0, max: 0, weight: 1.05f);
        }

        /// <summary>Which of our models' own axes points up when it's on the ground (models not listed rest like the
        /// vanilla item they borrow from).</summary>
        internal static readonly Dictionary<string, Vector3> RestUp = new Dictionary<string, Vector3>
        {
            ["SporeBomb"] = Vector3.up,
            ["SlimeTrap"] = Vector3.up,
            ["StasisMine"] = Vector3.up,
            ["GearKit"] = Vector3.up,
            ["MusicBox"] = Vector3.up,
            ["ArcRifle"] = Vector3.right,
            ["FreezeRay"] = Vector3.right,
            ["ShrinkRay"] = Vector3.right,
            ["FlarePack"] = Vector3.right,
            ["SampleVial"] = Vector3.right, // on their sides
            ["ScareHorn"] = Vector3.forward,
            ["ShadeCloak"] = Vector3.forward,
        };

        /// <summary>Items whose resting height (SetRest) expects the 4 cm the game adds when a player drops something.</summary>
        internal static readonly HashSet<Item> rests = new HashSet<Item>();

        /// <summary>Makes an item rest with that side of its model up, just touching the floor. On the ground the game turns
        /// items by restingRotation's x and z (y is its own), and puts them verticalOffset + 4 cm above the floor.</summary>
        static void SetRest(Made m)
        {
            var look = m.Prefab.transform.Find("Look");
            if (!m.HasModel || m.Model == null || look == null || !RestUp.TryGetValue(m.Model, out var axis)) return;
            var fit = MeshBounds(look.gameObject);
            if (fit == null) return;
            var a = look.localRotation * axis;
            float z = Mathf.Atan2(a.x, a.y), r = Mathf.Sqrt(a.x * a.x + a.y * a.y);
            m.Item.restingRotation = new Vector3(Mathf.Atan2(-a.z, r) * Mathf.Rad2Deg, 0f, z * Mathf.Rad2Deg);
            m.Item.verticalOffset = Vector3.Dot(fit.Value.extents - fit.Value.center, axis) - 0.04f;
            rests.Add(m.Item);
        }

        internal static Made Make(string gearId, string name, string look, string model, Color tint, bool scrap, int rarity, int min, int max, float weight, string kitFor = null, Vector3 turn = default, string ammoFor = null)
        {
            var prefab = NetworkPrefabs.CreateNetworkPrefab("CompanyRnD_" + name.Replace(" ", ""));
            ParentSync.Off(prefab); // like the game's own items
            int props = LayerMask.NameToLayer("Props");
            if (props >= 0) prefab.layer = props;
            prefab.tag = "PhysicsProp";
            // a stand-in shape until the borrowed model is put on (BorrowLooks)
            var placeholder = GameObject.CreatePrimitive(PrimitiveType.Cube);
            placeholder.name = "Look"; placeholder.transform.SetParent(prefab.transform, false);
            placeholder.transform.localScale = Vector3.one * 0.2f; Object.DestroyImmediate(placeholder.GetComponent<Collider>());
            var box = prefab.AddComponent<BoxCollider>(); box.size = Vector3.one * 0.25f;
            var scan = new GameObject("ScanNode"); scan.transform.SetParent(prefab.transform, false);
            int scanLayer = LayerMask.NameToLayer("ScanNode"); if (scanLayer >= 0) scan.layer = scanLayer;
            var sc = scan.AddComponent<BoxCollider>(); sc.isTrigger = true; sc.size = Vector3.one * 0.4f;
            var node = scan.AddComponent<ScanNodeProperties>();
            node.headerText = name; node.subText = scrap ? "Value: " : "Company R&D gear"; node.nodeType = scrap ? 2 : 0; node.maxRange = 13; node.minRange = 1; node.requiresLineOfSight = true;
            var audio = prefab.AddComponent<AudioSource>(); audio.playOnAwake = false; audio.spatialBlend = 1f; audio.rolloffMode = AudioRolloffMode.Linear; audio.maxDistance = 30f;

            var item = ScriptableObject.CreateInstance<Item>();
            item.name = "CompanyRnD_" + name.Replace(" ", "") + "Item";
            item.itemName = name; item.spawnPrefab = prefab; item.isScrap = scrap; item.weight = weight;
            item.minValue = min; item.maxValue = max; item.canBeGrabbedBeforeGameStart = true;
            item.disallowUtilitySlot = true; // picked up into your hands like other gear, not onto the utility belt
            item.itemSpawnsOnGround = true;  // like vanilla items: without it a newly spawned item does not land where it was put (a caught specimen vanished)
            var def = gearId != null ? Catalog.Get(gearId) : null;
            item.toolTips = gearId != null ? new[] { def != null && def.Battery > 0 ? "Fire : [LMB]" : "Use : [LMB]" } : new string[0];
            if (kitFor != null) item.toolTips = new[] { "Use kit : [LMB]" };
            // battery guns use the battery bar for their charge; other gear uses it to show the cooldown
            if (def != null) { item.requiresBattery = true; item.batteryUsage = 100000f; }
            item.saveItemVariable = gearId != null; // uses left
            item.meshVariants = new Mesh[0]; item.materialVariants = new Material[0]; item.clinkAudios = new AudioClip[0];
            item.spawnPositionTypes = new List<ItemGroup>();

            GrabbableObject g;
            if (gearId != null)
            {
                var c = prefab.AddComponent<GearItem>(); c.GearId = gearId; g = c;
                if (def != null) c.insertedBattery = new Battery(false, 1f); // copies start fully charged / ready
            }
            else if (kitFor != null) { var k = prefab.AddComponent<KitItem>(); k.GearId = kitFor; g = k; }
            else if (ammoFor != null) { var a = prefab.AddComponent<AmmoItem>(); a.GearId = ammoFor; g = a; } // Ammo.cs
            else g = prefab.AddComponent<PhysicsProp>();
            g.grabbable = true; g.grabbableToEnemies = true; g.itemProperties = item;
            g.mainObjectRenderer = placeholder.GetComponent<MeshRenderer>();

            // our own small model, if the bundle has it (otherwise a recoloured vanilla one goes on later)
            var own = model != null ? Stations.Bundle?.LoadAsset<GameObject>("CompanyRnD_Prop_" + model) : null;
            if (own != null)
            {
                Object.DestroyImmediate(placeholder);
                var lookGo = Object.Instantiate(own, prefab.transform, false);
                lookGo.name = "Look";
                lookGo.transform.localRotation = Quaternion.Euler(gearId != null ? Catalog.Get(gearId).ModelTurn : turn);
                var fit = MeshBounds(prefab); // in the item's own axes, however the model is turned
                if (fit != null)
                {
                    box.center = fit.Value.center;
                    box.size = Vector3.Max(fit.Value.size, Vector3.one * 0.12f); // thin things (a flare on the floor) couldn't be picked up
                    sc.size = box.size + Vector3.one * 0.15f;
                }
                g.mainObjectRenderer = lookGo.GetComponentInChildren<MeshRenderer>();
                // a separate moving part on the model (the grapple's claw), baked in the same frame so it lines up
                var partName = gearId != null ? Catalog.Get(gearId)?.ModelPart : null;
                var part = partName != null ? Stations.Bundle?.LoadAsset<GameObject>("CompanyRnD_Prop_" + partName) : null;
                if (part != null) { var pg = Object.Instantiate(part, lookGo.transform, false); pg.name = "Claw"; }
                if (tint != Color.white) // so two items sharing a model still look different
                    foreach (var r in lookGo.GetComponentsInChildren<MeshRenderer>(true))
                        r.sharedMaterials = r.sharedMaterials.Select(mat => Tint(mat, tint)).ToArray();
            }

            prefab.AddComponent<Findable>();
            NetworkPrefabs.RegisterNetworkPrefab(prefab);
            if (scrap && rarity > 0) Items.RegisterScrap(item, rarity, Levels.LevelTypes.All);
            else Items.RegisterItem(item); // specimens: scrap with a value, but never found lying around
            var result = new Made { Id = gearId, Look = look, Tint = tint, Item = item, Prefab = prefab, Scrap = scrap, HasModel = own != null, Model = model, Hold = gearId != null ? Catalog.Get(gearId).Hold : null };
            made.Add(result);
            return result;
        }

        /// <summary>The host spawns a piece of usable gear at a player's feet.</summary>
        public static void SpawnFor(string gearId, Vector3 at)
        {
            var m = made.FirstOrDefault(x => x.Id == gearId);
            if (m == null) return;
            var go = Object.Instantiate(m.Prefab, at + Vector3.up * 0.4f, Quaternion.identity, RoundManager.Instance.spawnedScrapContainer);
            go.GetComponent<GrabbableObject>().fallTime = 0f;
            go.GetComponent<NetworkObject>().Spawn();
        }

        public static bool IsItemGear(string gearId) => made.Any(x => x.Id == gearId);

        /// <summary>The claw part of an item's model (the Ceiling Hook's), if it has one.</summary>
        public static Transform ClawOf(GrabbableObject item) => item != null ? item.transform.Find("Look/Claw") : null;

        /// <summary>The host spawns scrap by name at a spot, with a value in its range.</summary>
        public static GrabbableObject SpawnScrapByName(string itemName, Vector3 at, int value = 0)
        {
            var item = StartOfRound.Instance?.allItemsList?.itemsList?.FirstOrDefault(i => i != null && i.itemName == itemName);
            if (item?.spawnPrefab == null) { Plugin.Log.LogWarning($"No item called {itemName}"); return null; }
            var go = Object.Instantiate(item.spawnPrefab, at + Vector3.up * 0.4f, Quaternion.identity, RoundManager.Instance.spawnedScrapContainer);
            var g = go.GetComponent<GrabbableObject>(); g.fallTime = 0f;
            var no = go.GetComponent<NetworkObject>(); no.Spawn();
            int v = value > 0 ? value : Random.Range(item.minValue, item.maxValue + 1);
            g.SetScrapValue(v);
            // our own message: the game's SyncScrapValuesClientRpc is for a whole moon's scrap, and resets its totals
            Net.NoticeAllRaw(new Reply { Type = "value", NetId = no.NetworkObjectId, Slot = v });
            return g;
        }

        /// <summary>Every player's game: the value of scrap the host just made (which may take a moment to appear here).</summary>
        public static IEnumerator SetValue(ulong id, int value)
        {
            for (float until = Time.time + 10f; Time.time < until;)
            {
                var sm = NetworkManager.Singleton?.SpawnManager;
                if (sm != null && sm.SpawnedObjects.TryGetValue(id, out var no))
                {
                    var g = no.GetComponent<GrabbableObject>();
                    if (g != null) g.SetScrapValue(value);
                    yield break;
                }
                yield return null;
            }
        }

        /// <summary>The host spawns any item by name (vanilla, or our copies) at a spot.</summary>
        public static GrabbableObject SpawnByName(string itemName, Vector3 at)
        {
            var item = StartOfRound.Instance?.allItemsList?.itemsList?.FirstOrDefault(i => i != null && i.itemName == itemName);
            if (item?.spawnPrefab == null) { Plugin.Log.LogWarning($"No item called {itemName} to give"); return null; }
            var go = Object.Instantiate(item.spawnPrefab, at + Vector3.up * 0.4f, Quaternion.identity, RoundManager.Instance.spawnedScrapContainer);
            var g = go.GetComponent<GrabbableObject>(); g.fallTime = 0f;
            go.GetComponent<NetworkObject>().Spawn();
            return g;
        }
    }
}
