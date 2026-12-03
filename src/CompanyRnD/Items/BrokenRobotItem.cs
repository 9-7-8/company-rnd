using System.Linq;
using HarmonyLib;
using LethalLib.Modules;
using NetworkPrefabs = LethalLib.Modules.NetworkPrefabs;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>"Broken robot": new scrap, a curled-up robot found on moons. Researching it at a bench
    /// ("repair") gives you another robot, in the broken one's colour. Built when the mod loads, from the
    /// curled model in the bundle, and registered with LethalLib (network prefab + scrap spawn).</summary>
    internal static class BrokenRobotItem
    {
        public const string ItemName = "Broken robot";
        public static Item Item;
        const int Rarity = 8; // like an uncommon vanilla scrap

        public static void Register(AssetBundle bundle)
        {
            var model = bundle?.LoadAsset<GameObject>("CompanyRnD_BrokenRobotModel");
            if (model == null) { Plugin.Log.LogWarning("No broken robot model in the bundle; the item is off."); return; }

            var prefab = NetworkPrefabs.CreateNetworkPrefab("CompanyRnD_BrokenRobot");
            int props = LayerMask.NameToLayer("Props");
            if (props >= 0) prefab.layer = props;
            prefab.tag = "PhysicsProp";
            var look = Object.Instantiate(model, prefab.transform);
            look.name = "Model";
            foreach (var t in look.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = prefab.layer;

            // pivot in the middle of the model, like vanilla boxy scrap, so borrowed hold offsets fit
            var rends = look.GetComponentsInChildren<MeshRenderer>(true);
            var b = rends[0].bounds; foreach (var r in rends) b.Encapsulate(r.bounds);
            look.transform.localPosition -= b.center - prefab.transform.position;
            halfHeight = b.extents.y;
            var box = prefab.AddComponent<BoxCollider>();
            box.center = Vector3.zero; box.size = b.size;

            // scan node (right-click scan shows its name and value)
            var scan = new GameObject("ScanNode");
            scan.transform.SetParent(prefab.transform, false);
            scan.transform.localPosition = box.center;
            int scanLayer = LayerMask.NameToLayer("ScanNode");
            if (scanLayer >= 0) scan.layer = scanLayer;
            var sc = scan.AddComponent<BoxCollider>(); sc.isTrigger = true; sc.size = Vector3.one * 0.5f;
            var node = scan.AddComponent<ScanNodeProperties>();
            node.headerText = ItemName; node.subText = "Value: "; node.nodeType = 2; node.maxRange = 13; node.minRange = 1; node.requiresLineOfSight = true;

            Item = ScriptableObject.CreateInstance<Item>();
            Item.name = "CompanyRnD_BrokenRobotItem";
            Item.itemName = ItemName;
            Item.spawnPrefab = prefab;
            Item.isScrap = true;
            Item.twoHanded = true; Item.twoHandedAnimation = true;
            Item.weight = 1.45f;                 // about 45 lb, like other heavy two-handed scrap
            Item.minValue = 120; Item.maxValue = 220; // the game scales these down (about 48-88 credits)
            Item.canBeGrabbedBeforeGameStart = true;
            Item.isConductiveMetal = true;
            Item.verticalOffset = halfHeight; // pivot is in the middle, so rest it half its height above the floor
            Item.restingRotation = Vector3.zero;
            Item.positionOffset = new Vector3(0f, 0.1f, 0.25f);
            Item.rotationOffset = new Vector3(0f, 90f, 0f);
            Item.grabAnim = "HoldLung"; // the two-handed carry
            Item.toolTips = new string[0];
            // the game reads these lists without checking for null (scrap value sync threw without them)
            Item.meshVariants = new Mesh[0];
            Item.materialVariants = new Material[0];
            Item.clinkAudios = new AudioClip[0];
            Item.spawnPositionTypes = new System.Collections.Generic.List<ItemGroup>();

            var prop = prefab.AddComponent<PhysicsProp>();
            prop.grabbable = true;
            prop.grabbableToEnemies = true;
            prop.itemProperties = Item;
            prop.mainObjectRenderer = rends[0];
            prefab.AddComponent<BrokenRobotLook>();
            // the game plays drop and carry-jiggle sounds through the item's own audio source
            var audio = prefab.AddComponent<AudioSource>();
            audio.playOnAwake = false; audio.spatialBlend = 1f; audio.rolloffMode = AudioRolloffMode.Linear; audio.maxDistance = 25f;

            prefab.AddComponent<Findable>();
            NetworkPrefabs.RegisterNetworkPrefab(prefab);
            Items.RegisterScrap(Item, Rarity, Levels.LevelTypes.All);
            Plugin.Log.LogInfo("Broken robot scrap registered");
        }

        /// <summary>Borrow sounds, icon and carry animation from the large axle once the game's items exist.</summary>
        public static void BorrowFromVanilla()
        {
            if (Item == null) return;
            var axle = StartOfRound.Instance?.allItemsList?.itemsList?.FirstOrDefault(i => i != null && i.itemName == "Large axle");
            if (axle == null) return;
            Item.grabSFX = axle.grabSFX; Item.dropSFX = axle.dropSFX; Item.pocketSFX = axle.pocketSFX; Item.throwSFX = axle.throwSFX;
            Item.itemIcon = axle.itemIcon;
            Item.grabAnim = axle.grabAnim; Item.grabAnimationTime = axle.grabAnimationTime;
            Item.clinkAudios = axle.clinkAudios;

            // how it sits in your arms: copy a boxy two-handed vanilla item (both are held from the right hand
            // and offset to sit in front of you)
            // the cash register is about our size; the V-type engine is smaller (the robot ended up round the camera)
            var boxy = StartOfRound.Instance.allItemsList.itemsList.FirstOrDefault(i => i != null && i.itemName == "Cash register")
                    ?? StartOfRound.Instance.allItemsList.itemsList.FirstOrDefault(i => i != null && i.itemName == "V-type engine");
            if (boxy != null)
            {
                Item.positionOffset = boxy.positionOffset; Item.rotationOffset = boxy.rotationOffset;
                Item.grabAnim = boxy.grabAnim; Item.grabAnimationTime = boxy.grabAnimationTime;
                Plugin.Log.LogInfo($"Broken robot held like the {boxy.itemName}: offset {boxy.positionOffset}, rotation {boxy.rotationOffset}, anim {boxy.grabAnim}");
            }
        }
        static float halfHeight = 0.35f;

        /// <summary>Each broken robot's colour comes from its network id, so everyone sees the same colour.</summary>
        public static string PaletteFor(ulong networkObjectId)
        {
            var names = PaintShop.All.Select(p => p.name).Where(n => n != "factory").ToList();
            return names.Count == 0 ? "factory" : names[(int)(networkObjectId % (ulong)names.Count)];
        }
    }

    /// <summary>Every moon has at least one broken robot (the user, 2026-11-28). Host: the game has just spawned the moon's
    /// scrap and is about to send everyone the list. If there's no broken robot in it, spawn one at one of the moon's
    /// scrap spots and add it, so its value is sent and counted with the rest. The Company has no scrap, so it's left out,
    /// and nothing is added if broken robots or their repair are turned off.</summary>
    [HarmonyPatch(typeof(RoundManager), "waitForScrapToSpawnToSync")]
    internal static class BrokenRobotOnEveryMoon
    {
        [HarmonyPriority(Priority.Last)] // after other mods have changed the list
        static void Prefix(RoundManager __instance, ref NetworkObjectReference[] spawnedScrap, ref int[] scrapValues)
        {
            try
            {
                var item = BrokenRobotItem.Item;
                if (!Net.IsHost || item == null || Research.AtCompany || spawnedScrap == null || scrapValues == null || spawnedScrap.Length != scrapValues.Length
                    || !Rules.ItemOn(BrokenRobotItem.ItemName) || !Rules.On("robot")) return;
                if (spawnedScrap.Any(r => r.TryGet(out var o) && o.GetComponent<GrabbableObject>()?.itemProperties == item)) return;

                // its own random numbers, so the game's (and what else they decide) stay the same
                var rng = new System.Random(StartOfRound.Instance.randomMapSeed + 978);
                if (!Spot(__instance, rng, out var at)) { Plugin.Log.LogWarning("No place on this moon for a broken robot"); return; }
                int value = (int)(rng.Next(item.minValue, item.maxValue) * __instance.scrapValueMultiplier);
                var go = Object.Instantiate(item.spawnPrefab, at + Vector3.up * item.verticalOffset, Quaternion.Euler(item.restingRotation), __instance.spawnedScrapContainer);
                var g = go.GetComponent<GrabbableObject>();
                g.fallTime = 0f;
                g.scrapValue = value;
                var no = go.GetComponent<NetworkObject>();
                no.Spawn();
                spawnedScrap = spawnedScrap.Append((NetworkObjectReference)no).ToArray();
                scrapValues = scrapValues.Append(value).ToArray();
                Plugin.Log.LogInfo($"No broken robot on this moon: added one (${value})");
                TestLog.Log("ROBOT", $"guaranteed at={TestLog.P(at)} value={value}");
            }
            catch (System.Exception e) { Plugin.Log.LogError($"Couldn't add a broken robot to this moon: {e}"); } // the game's own scrap still has to be sent
        }

        /// <summary>One of the moon's own scrap spots, an unused one if there is one; otherwise somewhere enemies walk.</summary>
        static bool Spot(RoundManager rm, System.Random rng, out Vector3 at)
        {
            at = Vector3.zero;
            var all = Object.FindObjectsOfType<RandomScrapSpawn>().Where(s => s != null).ToList();
            // not the spots for an exact place (a shelf or cupboard) if there are others: it's a big item
            var best = all.Where(s => !s.spawnUsed && !s.spawnedItemsCopyPosition).ToList();
            if (best.Count == 0) best = all.Where(s => !s.spawnUsed).ToList();
            if (best.Count == 0) best = all;
            if (best.Count > 0)
            {
                var s = best[rng.Next(best.Count)];
                if (s.spawnedItemsCopyPosition)
                {
                    s.spawnUsed = true;
                    at = s.spawnWithParent != null ? s.spawnWithParent.position : s.transform.position;
                }
                else at = rm.GetRandomNavMeshPositionInBoxPredictable(s.transform.position, s.itemSpawnRange, rm.navHit, rng, -8193, 1f);
                return true;
            }
            foreach (var nodes in new[] { rm.insideAINodes, GameObject.FindGameObjectsWithTag("OutsideAINode") })
            {
                var ok = (nodes ?? new GameObject[0]).Where(n => n != null).ToList();
                if (ok.Count == 0) continue;
                at = rm.GetRandomNavMeshPositionInBoxPredictable(ok[rng.Next(ok.Count)].transform.position, 5f, rm.navHit, rng, -8193, 1f);
                return true;
            }
            return false;
        }
    }

    /// <summary>Paints a broken robot in its colour once that colour is ready.</summary>
    internal class BrokenRobotLook : MonoBehaviour
    {
        bool done;
        void Update()
        {
            if (done) return;
            var no = GetComponent<NetworkObject>();
            if (no == null || !no.IsSpawned) return;
            var m = PaintShop.Get(BrokenRobotItem.PaletteFor(no.NetworkObjectId));
            if (m == null) return;
            foreach (var r in GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = m;
            done = true;
        }
    }

    [HarmonyPatch(typeof(StartOfRound), "Start")]
    internal static class BorrowPatch
    {
        static void Postfix() { Stations.FixShaders(); BrokenRobotItem.BorrowFromVanilla(); }
    }
}

namespace CompanyRnD
{
    /// <summary>The user, 2026-11-27: the broken robot sat too low in your hands. After the game places a held item each
    /// frame, lift a held broken robot a little (in world space, so it's "up" however the hands are turned).</summary>
    [HarmonyLib.HarmonyPatch(typeof(GrabbableObject), "LateUpdate")]
    internal static class BrokenRobotHoldHigher
    {
        public const float Lift = 0.18f;
        static void Postfix(GrabbableObject __instance)
        {
            if (__instance.isHeld && !__instance.isPocketed && __instance.itemProperties != null
                && __instance.itemProperties.itemName == BrokenRobotItem.ItemName)
                __instance.transform.position += UnityEngine.Vector3.up * Lift;
        }
    }
}
