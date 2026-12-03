using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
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
    internal static class Weapons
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

        [HarmonyPatch(typeof(GameNetworkManager), "Start")]
        internal static class MakeCopiesPatch
        {
            // a prefix, so the copies are registered before LethalLib hands its list to the network
            [HarmonyPrefix] static void Prefix() { MakeCopies(); Kits.Register(); }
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
            foreach (var c in copies)
            {
                var src = prefabs.FirstOrDefault(p => p.GetComponent<GrabbableObject>()?.itemProperties?.itemName == c.From);
                if (src == null) { Plugin.Log.LogWarning($"Weapons: no vanilla '{c.From}' to copy for {c.Name}"); continue; }
                var go = NetworkPrefabs.CloneNetworkPrefab(src, "CompanyRnD_" + c.GearId);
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
                if (sg != null) sg.DestroyGrenade = true; // no useless spent shell left behind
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

        // ---------------- Breaching Hammer: also breaks locked doors open ----------------
        [HarmonyPatch(typeof(Shovel), "HitShovel")]
        internal static class HammerPatch
        {
            static void Postfix(Shovel __instance, bool cancel)
            {
                if (cancel || !Is(__instance, HammerName)) return;
                var p = __instance.playerHeldBy;
                if (p == null || p != StartOfRound.Instance?.localPlayerController) return;
                var cam = p.gameplayCamera.transform;
                foreach (var h in Physics.SphereCastAll(cam.position, 0.4f, cam.forward, 2.2f, ~0, QueryTriggerInteraction.Collide))
                {
                    var door = h.collider.GetComponentInParent<DoorLock>() ?? h.collider.GetComponentInChildren<DoorLock>();
                    if (door == null || !door.isLocked) continue;
                    door.UnlockDoorSyncWithServer();
                    TestLog.Log("HAMMER", $"broke_lock at={TestLog.P(door.transform.position)}");
                    HUDManager.Instance?.DisplayTip(HammerName, "The lock gives way.", false, false, "");
                    break;
                }
            }
        }

        // ---------------- grenades ----------------
        static bool fragExploding;

        /// <summary>A Portable Mine skips the grenade's explosion entirely (sound, flash, effect): when its timer runs out it
        /// quietly becomes a landmine where it lies, and the thrown item disappears.</summary>
        [HarmonyPatch(typeof(StunGrenadeItem), "ExplodeStunGrenade")]
        internal static class MineArmsPatch
        {
            [HarmonyPriority(Priority.First)]
            static bool Prefix(StunGrenadeItem __instance)
            {
                if (!Is(__instance, MineName)) return true;
                if (__instance.hasExploded) return false;
                __instance.hasExploded = true;
                if (Net.IsHost) PlaceMine(SafeSpot(__instance));
                if (__instance.playerThrownBy != null) __instance.playerThrownBy.activatingItem = false;
                __instance.DestroyObjectInHand(__instance.playerThrownBy);
                Vanish(__instance);
                return false;
            }
        }

        [HarmonyPatch(typeof(StunGrenadeItem), "ExplodeStunGrenade")]
        internal static class GrenadePatch
        {
            static void Prefix(StunGrenadeItem __instance, out bool __state)
            {
                __state = !__instance.hasExploded; // only act on the real explosion
                if (__state && Is(__instance, FragName)) fragExploding = true; // no flash
            }

            static System.Exception Finalizer(System.Exception __exception) { fragExploding = false; return __exception; }

            static void Postfix(StunGrenadeItem __instance, bool __state)
            {
                fragExploding = false;
                if (__state && Is(__instance, FragName)) Vanish(__instance);
                if (!__state) return;
                var at = __instance.transform.position + Vector3.up * 0.2f;
                if (Is(__instance, FragName))
                {
                    float lvl = Level("frag");
                    // every player's game runs this, the way landmines do: each handles its own player and the enemies
                    TestLog.Log("FRAG", $"exploded at={TestLog.P(at)} kill_m={2f + 0.5f * lvl:0.0} hurt_m={5f + lvl:0} lvl={lvl} enemies_within_hurt={Object.FindObjectsOfType<EnemyAI>().Count(x => !x.isEnemyDead && Vector3.Distance(x.transform.position, at) < 5f + lvl)}");
                    Landmine.SpawnExplosion(at, true, 2f + 0.5f * lvl, 5f + lvl, Rules.Whole(40 + 10 * lvl), 0f, null, false);
                }
                else if (__instance.itemProperties?.itemName == "Stun grenade") VanillaUpgrades.OnStunGrenade(__instance, at);

            }
        }

        /// <summary>Our grenades are gone once they go off (the user, 2026-11-27: thrown ones were left lying there). A thrown
        /// grenade isn't in anyone's hand, so the game's own clean-up doesn't remove it: hide it in every game at once, and
        /// the host deletes it a moment later (after its sound).</summary>
        static void Vanish(GrabbableObject g)
        {
            if (g == null) return;
            foreach (var r in g.GetComponentsInChildren<Renderer>()) r.enabled = false;
            g.grabbable = false; g.grabbableToEnemies = false;
            foreach (var c in g.GetComponentsInChildren<Collider>()) c.enabled = false;
            TestLog.Log("GRENADE", $"vanished item=\"{g.itemProperties?.itemName}\" held={g.isHeld}");
            if (Net.IsHost) StartOfRound.Instance.StartCoroutine(DespawnLater(g, 2f));
        }

        static IEnumerator DespawnLater(GrabbableObject g, float seconds)
        {
            yield return new WaitForSeconds(seconds);
            if (g != null && g.NetworkObject != null && g.NetworkObject.IsSpawned && !g.isHeld) g.NetworkObject.Despawn(true);
        }

        /// <summary>A frag grenade blows up instead of flashing.</summary>
        [HarmonyPatch(typeof(StunGrenadeItem), "StunExplosion")]
        internal static class NoFlashPatch
        {
            static bool Prefix() => !fragExploding;
        }

        // ---------------- Portable Mine ----------------
        static GameObject minePrefab;
        /// <summary>Where a Portable Mine arms (the user, 2026-11-27: it armed under her and killed her). If it never left the
        /// thrower's hands, or landed right by them, it goes 2.5 m ahead of them instead (short of any wall).</summary>
        static Vector3 SafeSpot(StunGrenadeItem g)
        {
            var at = g.transform.position;
            var who = g.playerThrownBy ?? g.playerHeldBy;
            if (who == null) return at;
            var feet = who.transform.position;
            if (!g.isHeld && Vector3.Distance(new Vector3(at.x, feet.y, at.z), feet) > 2f) { TestLog.Log("MINE", $"lands_where_thrown at={TestLog.P(at)} from_player={Vector3.Distance(at, feet):0.0}"); return at; }
            TestLog.Log("MINE", $"moved_ahead held={g.isHeld} landed={TestLog.P(at)} player={TestLog.P(feet)}");
            var fwd = Vector3.ProjectOnPlane(who.transform.forward, Vector3.up).normalized;
            float dist = 2.5f;
            if (Physics.Raycast(feet + Vector3.up * 0.5f, fwd, out var wall, dist, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore))
                dist = Mathf.Max(1.3f, wall.distance - 0.4f);
            return feet + fwd * dist + Vector3.up * 0.3f;
        }

        public static void PlaceMine(Vector3 at)
        {
            if (!Net.IsHost) return;
            if (minePrefab == null)
                minePrefab = TrapItems.Prefab<Landmine>();
            if (minePrefab == null) { Plugin.Log.LogWarning("Portable Mine: no landmine found in the game's moons"); return; }
            var parent = RoundManager.Instance?.mapPropsContainer != null ? RoundManager.Instance.mapPropsContainer.transform : null;
            if (Physics.Raycast(at + Vector3.up * 0.5f, Vector3.down, out var hit, 3f, StartOfRound.Instance.collidersAndRoomMaskAndDefault)) at = hit.point;
            TestLog.Log("MINE", $"placed at={TestLog.P(at)}");
            var go = Object.Instantiate(minePrefab, at, Quaternion.identity, parent);
            go.GetComponent<NetworkObject>().Spawn(true);
            go.AddComponent<EnemyTripsMine>();
            var mine = go.GetComponentInChildren<Landmine>();
            if (mine != null) StartOfRound.Instance.StartCoroutine(ArmWhenClear(mine));
        }

        /// <summary>A new mine stays off until nobody is standing on or right beside it (up to 10 s), then arms.</summary>
        static IEnumerator ArmWhenClear(Landmine mine)
        {
            mine.ToggleMineServerRpc(false);
            yield return new WaitForSeconds(1f);
            float give = Time.time + 10f;
            while (mine != null && Time.time < give &&
                   StartOfRound.Instance.allPlayerScripts.Any(pl => pl != null && pl.isPlayerControlled && !pl.isPlayerDead && Vector3.Distance(pl.transform.position, mine.transform.position) < 1.6f))
                yield return new WaitForSeconds(0.25f);
            if (mine != null && !mine.hasExploded) mine.ToggleMineServerRpc(true);
        }

        /// <summary>Host only: an enemy standing on one of our mines sets it off (vanilla mines only react to players).</summary>
        internal class EnemyTripsMine : MonoBehaviour
        {
            Landmine mine; float next;
            void Start() { mine = GetComponentInChildren<Landmine>(); }
            void Update()
            {
                if (mine == null || mine.hasExploded || !mine.mineActivated || Time.time < next) return;
                next = Time.time + 0.25f;
                foreach (var e in RoundManager.Instance.SpawnedEnemies)
                    if (e != null && !e.isEnemyDead && Vector3.Distance(e.transform.position, mine.transform.position) < 1.3f)
                    { mine.ExplodeMineServerRpc(); enabled = false; return; }
            }
        }

        // ---------------- battery guns ----------------
        public static AudioClip ShotClip, ZapClip, EmptyClip;
        static readonly int EnemyMask = 1 << 19; // the game's "Enemies" layer

        /// <summary>Battery used per shot: 25% less per cooldown level (TECH-TREE: the battery is the magazine).</summary>
        public static float Cost(GearDef g, int lvl) => Mathf.Max(0.0001f, g.Battery * Mathf.Pow(0.75f, Rules.Steps(g.Id, "cooldown", lvl)));
        public static int Shots(GearDef g, int lvl) => Mathf.FloorToInt(1f / Cost(g, lvl) + 0.001f);
        /// <summary>Is there enough charge for a shot? The tiny margin is for rounding: 25 shots of 4% should all fit in a full charge.</summary>
        public static bool CanFire(float charge, float cost) => charge >= cost * 0.998f;

        public static void Fire(GearItem it, PlayerControllerB p, GearDef g, GearProgress prog)
        {
            var bat = it.insertedBattery;
            float cost = Cost(g, prog.CooldownLevel);
            float charge = bat == null ? 0f : it.Exact.Now(bat.charge);
            if (bat == null || bat.empty || !CanFire(charge, cost))
            {
                if (EmptyClip != null) p.itemAudio?.PlayOneShot(EmptyClip);
                HUDManager.Instance?.DisplayTip(g.Name, "Battery empty. Charge it on the ship.", false, false, "");
                return;
            }
            TestLog.Log("GUN", $"gear={it.GearId} battery_before={bat.charge:0.000} cost={cost:0.000}");
            charge = Mathf.Max(0f, charge - cost);
            bool empty = charge <= 0.001f;
            if (empty) charge = 0f;
            bat.charge = charge; bat.empty = empty;
            // The game sends the charge as a whole percentage, and that replaces the battery on every player's game, including
            // this one. Never 0 unless it's really empty: the game wouldn't let you use it, even with a shot left.
            int percent = empty ? 0 : Mathf.Max(1, Mathf.RoundToInt(charge * 100f));
            it.Exact.Sent(charge, percent);
            it.SyncBatteryServerRpc(percent);
            bat = it.insertedBattery; // on the host, that has just replaced it
            bat.charge = charge; bat.empty = empty;
            var clip = it.GearId == "smg" ? ShotClip : ZapClip;
            if (clip != null) p.itemAudio?.PlayOneShot(clip, it.GearId == "smg" ? 0.45f : 0.8f);

            int raw = Mathf.Max(1, prog.EffectLevel);
            float lvl = Rules.Effect(it.GearId, raw);
            float range = it.GearId == "smg" ? 30f : 25f;
            var e = Aim(p, range);
            TestLog.Log("GUN", $"gear={it.GearId} target={TestLog.E(e)} battery_after={bat.charge:0.000}");
            if (it.GearId == "smg")
            {
                // muzzle flash, seen by everyone
                var cam = p.gameplayCamera.transform;
                var muzzle = it.transform.position + cam.forward * 0.65f;
                Net.Send(new Request { Type = "beam", GearId = "smg", Pos = new[] { muzzle.x, muzzle.y, muzzle.z, muzzle.x, muzzle.y, muzzle.z } });
            }
            else
            {
                // the beam: to the enemy hit, or to whatever wall is in the way
                var cam = p.gameplayCamera.transform;
                var from = it.transform.position + cam.forward * 0.25f;
                var to = e != null ? e.transform.position + Vector3.up * 0.8f
                    : Physics.Raycast(cam.position, cam.forward, out var wh, range, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore) ? wh.point : cam.position + cam.forward * range;
                Net.Send(new Request { Type = "beam", GearId = it.GearId, Pos = new[] { from.x, from.y, from.z, to.x, to.y, to.z } });
            }
            if (e == null) return;
            switch (it.GearId)
            {
                case "smg": e.HitEnemyOnLocalClient(1, p.gameplayCamera.transform.forward, p, true, -1); break;
                case "arc": e.HitEnemyOnLocalClient(Rules.Whole(1 + lvl), p.gameplayCamera.transform.forward, p, true, -1); break;
            }
            Net.Send(new Request { Type = "use", GearId = it.GearId, Value = raw, Pos = new[] { e.transform.position.x, e.transform.position.y, e.transform.position.z, 0f }, Name = e.NetworkObjectId.ToString() });
        }

        /// <summary>The enemy under the crosshair, if no wall is in the way.</summary>
        static EnemyAI Aim(PlayerControllerB p, float range)
        {
            var cam = p.gameplayCamera.transform;
            int walls = StartOfRound.Instance.collidersAndRoomMaskAndDefault;
            float wallAt = Physics.Raycast(cam.position, cam.forward, out var w, range, walls, QueryTriggerInteraction.Ignore) ? w.distance : range;
            foreach (var h in Physics.SphereCastAll(cam.position, 0.3f, cam.forward, wallAt, EnemyMask, QueryTriggerInteraction.Collide).OrderBy(h => h.distance))
            {
                var det = h.collider.GetComponent<EnemyAICollisionDetect>();
                if (det?.mainScript != null && !det.mainScript.isEnemyDead) return det.mainScript;
            }
            return null;
        }

        /// <summary>Host: what a battery gun does to the enemy it hit.</summary>
        public static void OnHostHit(Request r)
        {
            if (!ulong.TryParse(r.Name, out var id) || !NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(id, out var no)) return;
            var e = no.GetComponent<EnemyAI>();
            if (e == null || e.isEnemyDead) return;
            float lvl = Rules.Effect(r.GearId, Mathf.Max(1, r.Value));
            TestLog.Log("GUN", $"host_hit gear={r.GearId} enemy={TestLog.E(e)} lvl={lvl}");
            switch (r.GearId)
            {
                case "smg": StunAll(e, 0.5f); break;                 // flinch: most enemies back off
                case "arc": StunAll(e, 1.5f + 0.5f * lvl); break;
                case "freeze": FreezeRay.OnHostHit(e, lvl); break; // chill, then shatter
                case "shrink":
                    Net.NoticeAllRaw(new Reply { Type = "shrink", NetId = id, Slot = Mathf.RoundToInt(15 + 10 * lvl) });
                    break;
            }
        }

        /// <summary>Host: stun an enemy in every player's game (its AI may run on any of them).</summary>
        public static void StunAll(EnemyAI e, float seconds)
        {
            if (e == null) return;
            Net.NoticeAllRaw(new Reply { Type = "stun", NetId = e.NetworkObjectId, Pos = new[] { seconds, 0f, 0f, 0f } });
        }

        /// <summary>This player's game: stun it, even right after another stun (the game ignores stuns for a moment otherwise).</summary>
        public static void StunHere(EnemyAI e, float seconds)
        {
            if (e == null || e.isEnemyDead) return;
            e.postStunInvincibilityTimer = -1f; // the game only accepts a stun while this is below 0 (0 blocked every stun, 2026-11-27)
            e.SetEnemyStunned(true, seconds, null);
        }
        public static void StunHere(ulong id, float seconds)
        {
            if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(id, out var no)) StunHere(no.GetComponent<EnemyAI>(), seconds);
        }

        /// <summary>Every player's game: shrink an enemy to half size for a while. Shrinking it again only adds time.</summary>
        public static void Shrink(ulong id, int seconds)
        {
            if (!NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(id, out var no)) return;
            var e = no.GetComponent<EnemyAI>();
            if (e == null) return;
            bool running = Shrunk.ContainsKey(id);
            Shrunk[id] = Time.time + seconds;
            if (!running) StartOfRound.Instance.StartCoroutine(ShrinkFor(e, id));
        }
        public static readonly Dictionary<ulong, float> Shrunk = new Dictionary<ulong, float>();
        public static bool IsShrunk(EnemyAI e) => e != null && Shrunk.TryGetValue(e.NetworkObjectId, out var until) && Time.time < until;

        static IEnumerator ShrinkFor(EnemyAI e, ulong id)
        {
            var t = e.transform; var full = t.localScale;
            TestLog.Log("SHRINK", $"start enemy={TestLog.E(e)} scale={full.x:0.00}");
            for (float k = 0; k < 1f; k += Time.deltaTime * 3f) { if (t == null) { Shrunk.Remove(id); yield break; } t.localScale = full * Mathf.Lerp(1f, 0.5f, k); yield return null; }
            while (e != null && !e.isEnemyDead && Shrunk.TryGetValue(id, out var until) && Time.time < until)
            {
                // the enemy sets its own speed every frame; whichever game runs its AI slows it again right after
                if (e.agent != null && e.IsOwner) e.agent.speed = Mathf.Min(e.agent.speed, 2.5f);
                yield return null;
            }
            if (t != null) t.localScale = full;
            Shrunk.Remove(id);
            TestLog.Log("SHRINK", $"end enemy={TestLog.E(e)}");
        }

        /// <summary>Every player's game: a jagged beam of light for a ray gun's shot (like the zap gun's, in the gun's colour).</summary>
        public static void Beam(string gearId, float[] p)
        {
            if (gearId == "smg") { MuzzleFlash(new Vector3(p[0], p[1], p[2])); return; }
            if (gearId == "stim") { GearUse.StimBurst(new Vector3(p[0], p[1], p[2])); return; }
            var col = gearId == "freeze" ? new Color(0.35f, 0.75f, 1f) : gearId == "shrink" ? new Color(1f, 0.3f, 0.9f) : new Color(0.4f, 1f, 0.45f);
            var mat = Lidar.Glow(col);
            if (mat == null) return;
            var from = new Vector3(p[0], p[1], p[2]); var to = new Vector3(p[3], p[4], p[5]);
            var go = new GameObject("CompanyRnD.Beam");
            var lr = go.AddComponent<LineRenderer>();
            lr.sharedMaterial = mat; lr.widthMultiplier = 0.05f; lr.useWorldSpace = true;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            StartOfRound.Instance.StartCoroutine(Crackle(lr, from, to, 0.25f));
        }

        /// <summary>A quick yellow flash: a burst of glowing dots and a light, gone in a blink.</summary>
        static void MuzzleFlash(Vector3 at)
        {
            var col = new Color(1f, 0.8f, 0.3f);
            var mat = Lidar.Glow(col);
            var go = new GameObject("CompanyRnD.MuzzleFlash"); go.transform.position = at;
            if (mat != null)
            {
                var pts = new List<Vector3>(); for (int i = 0; i < 14; i++) pts.Add(Random.insideUnitSphere * 0.07f);
                go.AddComponent<MeshFilter>().sharedMesh = Lidar.Dots(pts, 0.03f);
                var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            // a copy of the game's own helmet light, so it lights up the room the way the game's lights do
            var helmet = StartOfRound.Instance?.localPlayerController?.allHelmetLights?.FirstOrDefault();
            if (helmet != null)
            {
                var l = Object.Instantiate(helmet.gameObject, go.transform, false).GetComponent<Light>();
                l.transform.localPosition = Vector3.zero; l.type = LightType.Point; l.color = col; l.range = 6f; l.enabled = true;
                l.gameObject.SetActive(true);
            }
            Object.Destroy(go, 0.06f);
        }

        static IEnumerator Crackle(LineRenderer lr, Vector3 from, Vector3 to, float seconds)
        {
            int n = Mathf.Clamp(Mathf.CeilToInt(Vector3.Distance(from, to) / 0.6f), 4, 40);
            lr.positionCount = n;
            float end = Time.time + seconds;
            while (lr != null && Time.time < end)
            {
                for (int i = 0; i < n; i++)
                {
                    float t = i / (n - 1f);
                    var jitter = i == 0 || i == n - 1 ? Vector3.zero : Random.insideUnitSphere * 0.12f;
                    lr.SetPosition(i, Vector3.Lerp(from, to, t) + jitter);
                }
                yield return new WaitForSeconds(0.04f);
            }
            if (lr != null) Object.Destroy(lr.gameObject);
        }

        /// <summary>Sounds borrowed from the vanilla shotgun and zap gun once the game's items exist.</summary>
        public static void BorrowSounds()
        {
            var mine = TrapItems.Prefab<Landmine>()?.GetComponentInChildren<Landmine>(true);
            if (mine != null) GearUse.JamClip = mine.mineDeactivate;
            var all = StartOfRound.Instance?.allItemsList?.itemsList;
            if (all == null) return;
            var sg = all.FirstOrDefault(i => i?.spawnPrefab?.GetComponent<ShotgunItem>() != null)?.spawnPrefab.GetComponent<ShotgunItem>();
            if (sg != null && sg.gunShootSFX != null && sg.gunShootSFX.Length > 0) ShotClip = sg.gunShootSFX[0];
            var zap = all.FirstOrDefault(i => i?.spawnPrefab?.GetComponent<PatcherTool>() != null)?.spawnPrefab.GetComponent<PatcherTool>();
            if (zap != null)
            {
                if (zap.beginShockClips != null && zap.beginShockClips.Length > 0) ZapClip = zap.beginShockClips[0];
                EmptyClip = zap.outOfBatteriesClip;
            }
        }
    }

    /// <summary>A battery gun's exact charge, on the game of whoever is firing it. The game only syncs whole percentages, so after
    /// each shot it would lose the rest, or give it back: from cooldown level 8, the Turret SMG's shots were free (2026-11-29).
    /// The rounded charge comes back a moment later, or after more shots when you aren't the host. Any charge we sent
    /// recently is only that, so it's ignored. Anything else is real, such as charging it or someone else firing it.</summary>
    internal class ExactCharge
    {
        const float Recent = 3f, Near = 0.0055f; // seconds, and just over half a percent
        float exact = -1f;
        readonly System.Collections.Generic.List<(float at, float charge)> sent = new System.Collections.Generic.List<(float, float)>();

        /// <summary>The real charge, given what the battery says now.</summary>
        public float Now(float battery) => Now(battery, Time.time);
        internal float Now(float battery, float time)
        {
            if (exact < 0f) return battery;
            sent.RemoveAll(s => time - s.at > Recent);
            if (Mathf.Abs(battery - exact) <= Near) return exact;
            foreach (var s in sent) if (Mathf.Abs(battery - s.charge) < 0.001f) return exact;
            exact = -1f; sent.Clear(); // it's been charged, or used by someone else
            return battery;
        }

        /// <summary>A shot has left this much, and this percentage is being sent to everyone.</summary>
        public void Sent(float left, int percent) => Sent(left, percent, Time.time);
        internal void Sent(float left, int percent, float time) { exact = left; sent.Add((time, percent / 100f)); }
    }
}
