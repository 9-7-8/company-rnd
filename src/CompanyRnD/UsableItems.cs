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
    /// <summary>Gear you carry and use (LMB): Recall Beacon, Trap Jammer, Scare Horn, Stim Shot, Flare Pack; and the
    /// broken teleporter core scrap. Until real models exist, each borrows a vanilla item's model, recoloured
    /// (the user, 2026-11-27). Prefabs are made when the mod loads (so every player's game knows them); the borrowed
    /// look is put on once the game's own items exist.</summary>
    internal static class UsableItems
    {
        internal class Made { public string Id, Look; public Color Tint; public Item Item; public GameObject Prefab; public bool Scrap, HasModel; }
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

        internal static void Make(string gearId, string name, string look, string model, Color tint, bool scrap, int rarity, int min, int max, float weight)
        {
            var prefab = NetworkPrefabs.CreateNetworkPrefab("CompanyRnD_" + name.Replace(" ", ""));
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
            var def = gearId != null ? Catalog.Get(gearId) : null;
            item.toolTips = gearId != null ? new[] { def != null && def.Battery > 0 ? "Fire : [LMB]" : "Use : [LMB]" } : new string[0];
            if (def != null && def.Battery > 0) { item.requiresBattery = true; item.batteryUsage = 600f; }
            item.saveItemVariable = gearId != null; // uses left
            item.meshVariants = new Mesh[0]; item.materialVariants = new Material[0]; item.clinkAudios = new AudioClip[0];
            item.spawnPositionTypes = new List<ItemGroup>();

            GrabbableObject g;
            if (gearId != null)
            {
                var c = prefab.AddComponent<GearItem>(); c.GearId = gearId; g = c;
                if (def != null && def.Battery > 0) c.insertedBattery = new Battery(false, 1f); // copies start fully charged
            }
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
                var mf = lookGo.GetComponentInChildren<MeshFilter>();
                if (mf != null && mf.sharedMesh != null)
                {
                    var b = mf.sharedMesh.bounds; // the prop is centred on its pivot
                    var tr = mf.transform;
                    box.center = prefab.transform.InverseTransformPoint(tr.TransformPoint(b.center));
                    box.size = Vector3.Scale(b.size, tr.lossyScale);
                    sc.size = box.size + Vector3.one * 0.15f;
                }
                g.mainObjectRenderer = lookGo.GetComponentInChildren<MeshRenderer>();
            }

            NetworkPrefabs.RegisterNetworkPrefab(prefab);
            if (scrap && rarity > 0) Items.RegisterScrap(item, rarity, Levels.LevelTypes.All);
            else Items.RegisterItem(item); // specimens: scrap with a value, but never found lying around
            made.Add(new Made { Id = gearId, Look = look, Tint = tint, Item = item, Prefab = prefab, Scrap = scrap, HasModel = own != null });
        }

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
                    var look = Stations.VisualCopy(v.spawnPrefab);
                    look.name = "Look";
                    look.transform.SetParent(m.Prefab.transform, false);
                    foreach (var r in look.GetComponentsInChildren<MeshRenderer>())
                        r.sharedMaterials = r.sharedMaterials.Select(mat => Tint(mat, m.Tint)).ToArray();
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
                it.grabAnim = v.grabAnim; it.useAnim = v.useAnim; it.grabAnimationTime = v.grabAnimationTime;
                it.positionOffset = v.positionOffset; it.rotationOffset = v.rotationOffset; it.restingRotation = v.restingRotation;
                it.verticalOffset = v.verticalOffset; it.floorYOffset = v.floorYOffset; it.twoHanded = false; it.twoHandedAnimation = false;
                if (v.clinkAudios != null) it.clinkAudios = v.clinkAudios;
                // the Scare Horn honks like the air horn
                var horn = v.spawnPrefab.GetComponent<NoisemakerProp>();
                if (horn != null && horn.noiseSFX != null && horn.noiseSFX.Length > 0) GearUse.HornClip = horn.noiseSFX[0];
            }
        }

        static readonly Dictionary<(Material, Color), Material> tinted = new Dictionary<(Material, Color), Material>();
        static Material Tint(Material src, Color tint)
        {
            if (src == null) return null;
            if (tinted.TryGetValue((src, tint), out var t)) return t;
            t = new Material(src) { name = src.name + "_rnd" };
            if (t.HasProperty("_BaseColor")) t.SetColor("_BaseColor", src.GetColor("_BaseColor") * tint);
            if (t.HasProperty("_Color")) t.SetColor("_Color", src.GetColor("_Color") * tint);
            tinted[(src, tint)] = t;
            return t;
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

        /// <summary>The host spawns scrap by name at a spot, with a value in its range.</summary>
        public static void SpawnScrapByName(string itemName, Vector3 at)
        {
            var item = StartOfRound.Instance?.allItemsList?.itemsList?.FirstOrDefault(i => i != null && i.itemName == itemName);
            if (item?.spawnPrefab == null) { Plugin.Log.LogWarning($"No item called {itemName}"); return; }
            var go = Object.Instantiate(item.spawnPrefab, at + Vector3.up * 0.4f, Quaternion.identity, RoundManager.Instance.spawnedScrapContainer);
            var g = go.GetComponent<GrabbableObject>(); g.fallTime = 0f;
            var no = go.GetComponent<NetworkObject>(); no.Spawn();
            int v = Random.Range(item.minValue, item.maxValue + 1);
            g.SetScrapValue(v);
            RoundManager.Instance.SyncScrapValuesClientRpc(new NetworkObjectReference[] { no }, new[] { v });
        }

        /// <summary>The host spawns any item by name (vanilla, or our copies) at a spot.</summary>
        public static void SpawnByName(string itemName, Vector3 at)
        {
            var item = StartOfRound.Instance?.allItemsList?.itemsList?.FirstOrDefault(i => i != null && i.itemName == itemName);
            if (item?.spawnPrefab == null) { Plugin.Log.LogWarning($"No item called {itemName} to give"); return; }
            var go = Object.Instantiate(item.spawnPrefab, at + Vector3.up * 0.4f, Quaternion.identity, RoundManager.Instance.spawnedScrapContainer);
            go.GetComponent<GrabbableObject>().fallTime = 0f;
            go.GetComponent<NetworkObject>().Spawn();
        }
    }

    /// <summary>A piece of usable gear. LMB uses it; it has a number of uses that's kept when the game saves.</summary>
    internal class GearItem : PhysicsProp
    {
        public string GearId;
        public int UsesLeft = -1; // -1: not set yet (worked out from the research level on first use)
        public float NextUse;     // Time.time when it can be used again (cooldown track)
        public bool HasMark; public Vector3 Mark; public bool MarkInside; // Relay Beacon: the spot it sends you back to

        public override void ItemActivate(bool used, bool buttonDown = true)
        {
            base.ItemActivate(used, buttonDown);
            if (!buttonDown || playerHeldBy == null || !IsOwner) return;
            GearUse.Use(this);
        }

        public override int GetItemDataToSave() => UsesLeft;
        public override void LoadItemSaveData(int saveData) { UsesLeft = saveData; }
    }

    internal static class GearUse
    {
        public static AudioClip HornClip;

        /// <summary>Uses come from the duration track: 1, 3, 5, ... and unlimited once it's permanent.</summary>
        public static int UsesFor(int durationLevel) => durationLevel >= 11 ? int.MaxValue : 1 + 2 * durationLevel;

        public static void Use(GearItem it)
        {
            var p = it.playerHeldBy;
            var prog = Store.S.Progress(it.GearId);
            int lvl = Mathf.Max(1, prog.EffectLevel);
            if (it.UsesLeft < 0) it.UsesLeft = UsesFor(prog.DurationLevel);
            var g = Catalog.Get(it.GearId);
            if (g != null && g.Battery > 0)
            {
                // battery guns: no uses, just a short wait between shots
                if (Time.time < it.NextUse) return;
                it.NextUse = Time.time + g.Cooldown;
                Weapons.Fire(it, p, g, prog);
                return;
            }
            if (Time.time < it.NextUse)
            {
                HUDManager.Instance?.DisplayTip(g?.Name, $"Recharging: {it.NextUse - Time.time:0.#} s.", false, false, "");
                return;
            }
            it.NextUse = Time.time + Research.CooldownFor(g, prog.CooldownLevel);

            // the Specimen Jar only gets used up when there's something to catch
            EnemyAI jarTarget = null;
            if (it.GearId == "jar" && !Specimens.CanJar(p, lvl, out jarTarget, out var why))
            {
                HUDManager.Instance?.DisplayTip(g?.Name, why, false, false, "");
                it.NextUse = Time.time + 0.5f;
                return;
            }

            // the Relay Beacon's first use only marks the spot, and costs nothing
            if (it.GearId == "relay" && !it.HasMark)
            {
                it.HasMark = true; it.Mark = p.transform.position; it.MarkInside = p.isInsideFactory;
                HUDManager.Instance?.DisplayTip(g?.Name, "Spot marked. Use it again to come back here.", false, false, "");
                return;
            }

            // use up a charge first: an item used up is gone before anything moves the player or drops their items
            var at = p.transform.position; var fwd = p.transform.forward;
            if (it.UsesLeft != int.MaxValue) it.UsesLeft--;
            bool gone = it.UsesLeft <= 0;
            Net.Send(new Request { Type = "spend", Name = it.NetworkObjectId.ToString() }); // the host keeps the real count
            if (gone) p.DespawnHeldObject();
            switch (it.GearId)
            {
                case "recall": Recall(p, lvl); break;
                case "relay": Relay(p, lvl, it.Mark, it.MarkInside); break;
                case "lidar": Lidar.Pulse(p.gameplayCamera.transform.position, lvl); break;
                case "jammer": Net.Send(new Request { Type = "use", GearId = "jammer", Value = lvl, Pos = V(at) }); break;
                case "scare":
                    if (HornClip != null && p.itemAudio != null) p.itemAudio.PlayOneShot(HornClip);
                    Net.Send(new Request { Type = "use", GearId = "scare", Value = lvl, Pos = V(at) });
                    break;
                case "stim": p.StartCoroutine(Stim(p, lvl)); break;
                case "flare": Net.Send(new Request { Type = "use", GearId = "flare", Value = lvl, Pos = V(at + fwd * 0.6f) }); break;
                case "mine": Net.Send(new Request { Type = "use", GearId = "mine", Value = lvl, Pos = V(at + fwd * 1.2f) }); break;
                case "jar": Net.Send(new Request { Type = "use", GearId = "jar", Value = lvl, Pos = V(at), Name = jarTarget.NetworkObjectId.ToString() }); break;
                case "sporebomb": case "slimetrap": case "stasis": case "decoy":
                    Net.Send(new Request { Type = "use", GearId = it.GearId, Value = lvl, Pos = V(at + fwd * (it.GearId == "sporebomb" ? 0f : 1.2f)) }); break;
                case "cloak":
                    Net.Send(new Request { Type = "use", GearId = "cloak", Value = lvl, Pos = V(at), Slot = (int)p.playerClientId });
                    HUDManager.Instance?.DisplayTip(g?.Name, $"Enemies can't see you for {Specimens.CloakSeconds(lvl):0} s.", false, false, "");
                    break;
                case "hook": Specimens.Hook(p, lvl); break;
            }
            if (gone) HUDManager.Instance?.DisplayTip(g?.Name, "Used up.", false, false, "");
            else if (it.UsesLeft != int.MaxValue) HUDManager.Instance?.DisplayTip(g?.Name, $"{it.UsesLeft} use{(it.UsesLeft == 1 ? "" : "s")} left.", false, false, "");
        }

        /// <summary>Back to the spot the Relay Beacon marked. Level 1 drops what you carry; level 2+ keeps it.</summary>
        static void Relay(PlayerControllerB p, int lvl, Vector3 to, bool inside)
        {
            if (lvl < 2) p.DropAllHeldItemsAndSyncNonexact();
            p.isInsideFactory = inside;
            StartOfRound.Instance.SwitchIsInsideFactoryRpc((int)p.playerClientId, inside);
            bool inShip = StartOfRound.Instance.shipInnerRoomBounds != null && StartOfRound.Instance.shipInnerRoomBounds.bounds.Contains(to);
            p.isInElevator = inShip; p.isInHangarShipRoom = inShip;
            p.averageVelocity = 0f; p.velocityLastFrame = Vector3.zero;
            p.TeleportPlayer(to, false, 0f, false, true);
        }

        static float[] V(Vector3 v) => new[] { v.x, v.y, v.z, 0f };

        /// <summary>Back to the ship, the way the ship teleporter does it. Level 1 drops what you carry; level 2+ keeps it.</summary>
        static void Recall(PlayerControllerB p, int lvl)
        {
            var sor = StartOfRound.Instance;
            if (lvl < 2) p.DropAllHeldItemsAndSyncNonexact();
            if (p.isInsideFactory) sor.SwitchIsInsideFactoryRpc((int)p.playerClientId, false);
            var to = sor.playerSpawnPositions != null && sor.playerSpawnPositions.Length > 0 ? sor.playerSpawnPositions[0].position : sor.middleOfShipNode.position;
            p.isInElevator = true; p.isInHangarShipRoom = true; p.isInsideFactory = false;
            p.averageVelocity = 0f; p.velocityLastFrame = Vector3.zero;
            p.TeleportPlayer(to, false, 0f, false, true);
        }

        static IEnumerator Stim(PlayerControllerB p, int lvl)
        {
            p.sprintMeter = 1f;
            float boost = 1f + 0.15f * lvl, t = 6f + 2f * lvl;
            p.movementSpeed *= boost;
            float until = Time.time + t;
            while (Time.time < until && p != null && !p.isPlayerDead) { p.sprintMeter = Mathf.Max(p.sprintMeter, 0.6f); yield return null; }
            if (p != null) p.movementSpeed /= boost;
        }

        // ---------------- host side ----------------
        public static void OnHost(Request r)
        {
            var at = new Vector3(r.Pos[0], r.Pos[1], r.Pos[2]);
            int lvl = Mathf.Max(1, r.Value);
            switch (r.GearId)
            {
                case "smg": case "arc": case "shrink": case "freeze": Weapons.OnHostHit(r); break;
                case "mine": Weapons.PlaceMine(at); break;
                case "jar": case "cloak": case "sporebomb": case "slimetrap": case "stasis": case "decoy": Specimens.OnHost(r); break;
                case "jammer":
                {
                    float range = 12f + 4f * lvl, time = 6f + 3f * lvl;
                    var turrets = Object.FindObjectsOfType<Turret>().Where(t => t.turretActive && Vector3.Distance(t.transform.position, at) < range).ToList();
                    var mines = Object.FindObjectsOfType<Landmine>().Where(m => m.mineActivated && Vector3.Distance(m.transform.position, at) < range).ToList();
                    foreach (var t in turrets) t.ToggleTurretServerRpc(false);
                    foreach (var m in mines) m.ToggleMineServerRpc(false);
                    StartOfRound.Instance.StartCoroutine(Rearm(turrets, mines, time));
                    break;
                }
                case "scare":
                {
                    float range = 10f + 3f * lvl, time = 1.5f + 0.75f * lvl;
                    foreach (var e in Object.FindObjectsOfType<EnemyAI>())
                        if (!e.isEnemyDead && Vector3.Distance(e.transform.position, at) < range) Weapons.StunAll(e, time);
                    RoundManager.Instance.PlayAudibleNoise(at, 30f, 1f, 0, false, 0);
                    break;
                }
                case "flare":
                    Net.NoticeAllRaw(new Reply { Type = "flare", Pos = new[] { at.x, at.y, at.z, 60f + 30f * lvl } });
                    break;
            }
        }

        static IEnumerator Rearm(List<Turret> turrets, List<Landmine> mines, float after)
        {
            yield return new WaitForSeconds(after);
            foreach (var t in turrets) if (t != null) t.ToggleTurretServerRpc(true);
            foreach (var m in mines) if (m != null) m.ToggleMineServerRpc(true);
        }

        /// <summary>Every player's game: a bright red flare burning where it was dropped.</summary>
        public static void Flare(float[] pos)
        {
            var go = new GameObject("CompanyRnD.Flare");
            go.transform.position = new Vector3(pos[0], pos[1] + 0.2f, pos[2]);
            var light = go.AddComponent<Light>();
            light.type = LightType.Point; light.color = new Color(1f, 0.25f, 0.15f); light.range = 18f; light.intensity = 40f;
            var src = StartOfRound.Instance?.localPlayerController?.allHelmetLights?.FirstOrDefault();
            if (src != null)
            {
                // copy the game's own light setup so it actually shows up in its lighting
                Object.Destroy(go);
                go = Object.Instantiate(src.gameObject);
                go.name = "CompanyRnD.Flare";
                go.transform.position = new Vector3(pos[0], pos[1] + 0.2f, pos[2]);
                light = go.GetComponent<Light>();
                light.type = LightType.Point; light.color = new Color(1f, 0.25f, 0.15f); light.range = 18f; light.enabled = true;
                go.SetActive(true);
            }
            Object.Destroy(go, pos[3]);
        }
    }

    [HarmonyPatch(typeof(StartOfRound), "Start")]
    internal static class BorrowLooksPatch
    {
        static void Postfix() => UsableItems.BorrowLooks();
    }
}
