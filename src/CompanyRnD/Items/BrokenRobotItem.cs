using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine.AI;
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
            ParentSync.Off(prefab); // like the game's own items (5gj)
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
        /// <summary>At the last landing: how many the game spawned by chance, whether we moved one near the main entrance, and whether we added the guaranteed one.</summary>
        internal static int MovedLast, AddedLast, ByChanceLast, OutOfFirstRoomLast;
        /// <summary>Where the mod put the one it moved or added at the last landing (for the self-test).</summary>
        internal static Vector3? PlacedLast;

        [HarmonyPriority(Priority.Last)] // after other mods have changed the list
        static void Prefix(RoundManager __instance, ref NetworkObjectReference[] spawnedScrap, ref int[] scrapValues)
        {
            try
            {
                var item = BrokenRobotItem.Item;
                if (!Net.IsHost || item == null || Research.AtCompany || spawnedScrap == null || scrapValues == null || spawnedScrap.Length != scrapValues.Length
                    || !Rules.ItemOn(BrokenRobotItem.ItemName)) return;

                // its own random numbers, so the game's (and what else they decide) stay the same
                var rng = new System.Random(StartOfRound.Instance.randomMapSeed + 978);
                var entrances = NearEntrance.Entrances();
                int placed = 0;
                MovedLast = 0; AddedLast = 0; PlacedLast = null;
                ByChanceLast = spawnedScrap.Count(r => r.TryGet(out var o) && o.GetComponent<GrabbableObject>()?.itemProperties == item);

                // the user, 2026-12-05 (morning review Q22): "only one needs to spawn close, and 4-30m is fine. The rest can spawn
                // anywhere." So the first one the game spawned by chance is moved near the main entrance; any others stay where
                // the game put them (anywhere scrap can spawn). An item can't be moved for other players once it's spawned, so
                // it's swapped for a new one there, same value.
                for (int i = 0; i < spawnedScrap.Length && placed == 0; i++)
                {
                    if (!spawnedScrap[i].TryGet(out var old) || old.GetComponent<GrabbableObject>()?.itemProperties != item) continue;
                    if (!NearEntrance.Spot(__instance, rng, entrances, placed, out var to)) break; // no entrance found: leave them where they are
                    var moved = SpawnAt(__instance, item, to, scrapValues[i]);
                    old.Despawn(true);
                    spawnedScrap[i] = moved;
                    PlacedLast = to;
                    TestLog.Log("ROBOT", $"moved_near_entrance at={TestLog.P(to)} value={scrapValues[i]} entrance={NearEntrance.LastEntrance} dist={NearEntrance.LastDistance:0.0}{NearEntrance.LiftNote(to)}");
                    placed++;
                }
                MovedLast = placed;
                // the mines: none may stay in the first room, above the elevator (her answer, 2026-12-08), even ones the game put there
                float floor = NearEntrance.RoomFloor();
                OutOfFirstRoomLast = 0;
                if (floor < float.MaxValue)
                    for (int i = 0; i < spawnedScrap.Length; i++)
                    {
                        if (!spawnedScrap[i].TryGet(out var old) || old.GetComponent<GrabbableObject>()?.itemProperties != item || old.transform.position.y < floor) continue;
                        if (!NearEntrance.Spot(__instance, rng, entrances, 1, out var to)) break;
                        var moved = SpawnAt(__instance, item, to, scrapValues[i]);
                        old.Despawn(true);
                        spawnedScrap[i] = moved;
                        OutOfFirstRoomLast++;
                        TestLog.Log("ROBOT", $"moved_out_of_first_room at={TestLog.P(to)} value={scrapValues[i]}{NearEntrance.LiftNote(to)}");
                    }
                if (placed > 0) Plugin.Log.LogInfo($"Moved a broken robot near the facility's main entrance; any others stay where the game put them");
                if (placed > 0 || spawnedScrap.Any(r => r.TryGet(out var o) && o.GetComponent<GrabbableObject>()?.itemProperties == item)) return;

                // none at all: the guaranteed one (only while repair is on), near the main entrance
                if (!Rules.On("robot")) return;
                bool near = NearEntrance.Spot(__instance, rng, entrances, 0, out var at);
                if (!near && !Spot(__instance, rng, out at)) { Plugin.Log.LogWarning("No place on this moon for a broken robot"); return; }
                int value = (int)(rng.Next(item.minValue, item.maxValue) * __instance.scrapValueMultiplier);
                var no = SpawnAt(__instance, item, at, value);
                PlacedLast = at;
                spawnedScrap = spawnedScrap.Append(no).ToArray();
                scrapValues = scrapValues.Append(value).ToArray();
                AddedLast = 1;
                Plugin.Log.LogInfo($"No broken robot on this moon: added one (${value}){(near ? $" {NearEntrance.LastDistance:0} m from the {NearEntrance.LastEntrance}" : ", anywhere (no entrance found)")}");
                TestLog.Log("ROBOT", $"guaranteed at={TestLog.P(at)} value={value} near_entrance={near} entrance={NearEntrance.LastEntrance} dist={NearEntrance.LastDistance:0.0}{NearEntrance.LiftNote(at)}");
            }
            catch (System.Exception e) { Plugin.Log.LogError($"Couldn't add a broken robot to this moon: {e}"); } // the game's own scrap still has to be sent
        }

        static NetworkObjectReference SpawnAt(RoundManager rm, Item item, Vector3 at, int value)
        {
            var go = Object.Instantiate(item.spawnPrefab, at + Vector3.up * item.verticalOffset, Quaternion.Euler(item.restingRotation), rm.spawnedScrapContainer);
            var g = go.GetComponent<GrabbableObject>();
            g.fallTime = 0f;
            g.scrapValue = value;
            var no = go.GetComponent<NetworkObject>();
            no.Spawn();
            return no;
        }

        /// <summary>One of the moon's own scrap spots, an unused one if there is one; otherwise somewhere enemies walk.</summary>
        static bool Spot(RoundManager rm, System.Random rng, out Vector3 at)
        {
            at = Vector3.zero;
            var all = Object.FindObjectsOfType<RandomScrapSpawn>().Where(s => s != null).ToList();
            float floor = NearEntrance.RoomFloor(); // the mines: never the first room, above the elevator
            var below = all.Where(s => s.transform.position.y < floor).ToList();
            if (below.Count > 0) all = below;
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

    /// <summary>Where the one broken robot near the entrance goes (the user, 2026-12-05: "spawn closer to the entrance of the
    /// facility so that players are more likely to run into them"; later "only one needs to spawn close, and 4-30m is fine").
    /// Claude's reading: one of the facility's own scrap spots a short walk inside the main entrance, 4 to 30 m along the
    /// walkable path from where you come in (not in the doorway itself), picked at random from the nearest five.</summary>
    internal static class NearEntrance
    {
        public const float MinDistance = 4f, MaxDistance = 30f;
        const int Choices = 5;
        public static string LastEntrance = "none";
        public static float LastDistance = -1f;
        public static bool LastBelowLift; // the mines: measured from the bottom of the elevator, nothing in the first room
        public static float LastRoomFloor = float.MaxValue;
        /// <summary>The mines' first room is above this height (the elevator's top point less 4 m, the game's own line); elsewhere, no limit.</summary>
        public static float RoomFloor(MineshaftElevatorController lift = null)
        {
            if (lift == null) lift = Object.FindObjectOfType<MineshaftElevatorController>();
            return lift != null && lift.elevatorTopPoint != null ? lift.elevatorTopPoint.position.y - 4f : float.MaxValue;
        }

        /// <summary>For the test log: whether the mines have an elevator here, and if so whether this spot is in the first room.</summary>
        public static string LiftNote(Vector3 at) => LastBelowLift ? $" lift=yes first_room={(at.y >= LastRoomFloor ? "yes" : "no")}" : " lift=no";

        /// <summary>The inside end of each entrance: the main entrance first, then fire exits.</summary>
        public static List<EntranceTeleport> Entrances() =>
            Object.FindObjectsOfType<EntranceTeleport>().Where(e => e != null && !e.isEntranceToBuilding)
                .OrderBy(e => e.entranceId).ToList();

        static Vector3 Door(EntranceTeleport e) => e.entrancePoint != null ? e.entrancePoint.position : e.transform.position;

        /// <summary>How far you'd walk from a to b (straight line if the walkable map can't say).</summary>
        static float Walk(Vector3 a, Vector3 b, NavMeshPath path)
        {
            if (NavMesh.SamplePosition(a, out var ha, 3f, NavMesh.AllAreas) && NavMesh.SamplePosition(b, out var hb, 3f, NavMesh.AllAreas)
                && NavMesh.CalculatePath(ha.position, hb.position, NavMesh.AllAreas, path))
            {
                if (path.status != NavMeshPathStatus.PathComplete) return float.MaxValue; // can't walk there from this door
                float d = 0f;
                for (int i = 1; i < path.corners.Length; i++) d += Vector3.Distance(path.corners[i - 1], path.corners[i]);
                return d;
            }
            return Vector3.Distance(a, b);
        }

        /// <summary>A spot near an entrance for the n-th broken robot on this moon (0 = the main entrance).</summary>
        public static bool Spot(RoundManager rm, System.Random rng, List<EntranceTeleport> entrances, int n, out Vector3 at)
        {
            at = Vector3.zero;
            LastEntrance = "none"; LastDistance = -1f;
            if (entrances == null || entrances.Count == 0) return false;
            var main = entrances.FirstOrDefault(e => e.entranceId == 0) ?? entrances[0];
            var door = n == 0 ? main : entrances[rng.Next(entrances.Count)];
            var from = Door(door);
            var path = new NavMeshPath();
            // the mines (her report, 2026-12-08: "It should be down the elevator. It can be close to the elevator, but it should
            // never spawn in that first room"): the room you come into is above the elevator, so nothing goes up there, and the
            // walk is measured from where the elevator lets you out at the bottom. The game's own line for that room is the
            // elevator's top point less 4 m (EnemyAI.IsInMineshaftStartRoomWithPlayer)
            var lift = Object.FindObjectOfType<MineshaftElevatorController>();
            float roomFloor = RoomFloor(lift);
            bool Below(Vector3 p) => p.y < roomFloor;
            if (lift != null && lift.elevatorBottomPoint != null && Below(lift.elevatorBottomPoint.position) && !Below(from)) from = lift.elevatorBottomPoint.position;
            LastBelowLift = lift != null; LastRoomFloor = roomFloor;

            // the facility's own scrap spots; not the exact-place ones (a shelf or cupboard) if there are others: it's a big item
            var spots = Object.FindObjectsOfType<RandomScrapSpawn>().Where(s => s != null).ToList();
            spots = spots.Where(s => Below(s.transform.position)).ToList();
            var open = spots.Where(s => !s.spawnedItemsCopyPosition).ToList();
            if (open.Count == 0) open = spots.Where(s => !s.spawnUsed).ToList();
            var near = open.Select(s => (s, d: Walk(from, s.transform.position, path)))
                .Where(x => x.d >= MinDistance && x.d < float.MaxValue).OrderBy(x => x.d).ToList();
            var pick = near.Where(x => x.d <= MaxDistance).Take(Choices).ToList();
            if (pick.Count == 0) pick = near.Take(Mathf.Min(3, near.Count)).ToList(); // a sprawling facility: the nearest there are
            // a spot whose walkable floor is far below it (the game then keeps the spot itself) would drop the robot somewhere
            // nobody walks (seen 2026-12-06: 18 m down on Experimentation); try the next of the picks instead
            while (pick.Count > 0)
            {
                int k = rng.Next(pick.Count);
                var (s, d) = pick[k];
                pick.RemoveAt(k);
                Vector3 cand = s.spawnedItemsCopyPosition
                    ? (s.spawnWithParent != null ? s.spawnWithParent.position : s.transform.position)
                    : rm.GetRandomNavMeshPositionInBoxPredictable(s.transform.position, Mathf.Min(s.itemSpawnRange, 2f), rm.navHit, rng, -8193, 1f);
                if (!NavMesh.SamplePosition(cand, out _, 2f, NavMesh.AllAreas) || !Below(cand)) continue;
                if (s.spawnedItemsCopyPosition) s.spawnUsed = true;
                at = cand;
                LastEntrance = door.entranceId == 0 ? "main entrance" : $"fire exit {door.entranceId}";
                LastDistance = d;
                return true;
            }
            // no scrap spots: where enemies walk inside, near the door
            var nodes = (rm.insideAINodes ?? new GameObject[0]).Where(x => x != null && Below(x.transform.position))
                .Select(x => (x, d: Walk(from, x.transform.position, path))).Where(x => x.d >= MinDistance && x.d <= MaxDistance)
                .OrderBy(x => x.d).Take(Choices).ToList();
            if (nodes.Count == 0) return false;
            var (node, nd) = nodes[rng.Next(nodes.Count)];
            at = rm.GetRandomNavMeshPositionInBoxPredictable(node.transform.position, 2f, rm.navHit, rng, -8193, 1f);
            if (!Below(at)) at = node.transform.position;
            LastEntrance = door.entranceId == 0 ? "main entrance" : $"fire exit {door.entranceId}";
            LastDistance = nd;
            return true;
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
