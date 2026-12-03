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
            ["SporeBomb"] = Vector3.up, ["SlimeTrap"] = Vector3.up, ["StasisMine"] = Vector3.up, ["GearKit"] = Vector3.up, ["MusicBox"] = Vector3.up,
            ["ArcRifle"] = Vector3.right, ["FreezeRay"] = Vector3.right, ["ShrinkRay"] = Vector3.right, ["FlarePack"] = Vector3.right, ["SampleVial"] = Vector3.right, // on their sides
            ["ScareHorn"] = Vector3.forward, ["ShadeCloak"] = Vector3.forward,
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

        internal static Made Make(string gearId, string name, string look, string model, Color tint, bool scrap, int rarity, int min, int max, float weight, string kitFor = null, Vector3 turn = default)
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
            item.itemSpawnsOnGround = true;  // like vanilla items: without it a newly spawned item does not land where it was put (a caught specimen vanished, 2026-11-27)
            var def = gearId != null ? Catalog.Get(gearId) : null;
            item.toolTips = gearId != null ? new[] { def != null && def.Battery > 0 ? "Fire : [LMB]" : "Use : [LMB]" } : new string[0];
            if (kitFor != null) item.toolTips = new[] { "Use kit : [LMB]" };
            // battery guns use the battery bar for their charge; other gear uses it to show the cooldown (the user, 2026-11-27)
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
        public static GrabbableObject SpawnScrapByName(string itemName, Vector3 at)
        {
            var item = StartOfRound.Instance?.allItemsList?.itemsList?.FirstOrDefault(i => i != null && i.itemName == itemName);
            if (item?.spawnPrefab == null) { Plugin.Log.LogWarning($"No item called {itemName}"); return null; }
            var go = Object.Instantiate(item.spawnPrefab, at + Vector3.up * 0.4f, Quaternion.identity, RoundManager.Instance.spawnedScrapContainer);
            var g = go.GetComponent<GrabbableObject>(); g.fallTime = 0f;
            var no = go.GetComponent<NetworkObject>(); no.Spawn();
            int v = Random.Range(item.minValue, item.maxValue + 1);
            g.SetScrapValue(v);
            // our own message: the game's SyncScrapValuesClientRpc is for a whole moon's scrap, and resets its totals
            Net.NoticeAllRaw(new Reply { Type = "value", NetId = no.NetworkObjectId, Slot = v });
            return g;
        }

        /// <summary>Every player's game: the value of scrap the host just made (which may take a moment to appear here).</summary>
        public static IEnumerator SetValue(ulong id, int value)
        {
            for (float until = Time.time + 10f; Time.time < until; )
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

    /// <summary>A piece of usable gear. LMB uses it; it has a number of uses that's kept when the game saves.</summary>
    internal class GearItem : PhysicsProp
    {
        public string GearId;
        public int UsesLeft = -1; // -1: not set yet (worked out from the research level on first use)
        public float NextUse;     // Time.time when it can be used again (cooldown track)
        internal readonly ExactCharge Exact = new ExactCharge(); // battery guns
        float cooldownLength = 1f;

        /// <summary>Starts the wait before the next use; the battery bar shows it filling back up.</summary>
        public void StartCooldown(float seconds) { NextUse = Time.time + seconds; cooldownLength = Mathf.Max(0.01f, seconds); }

        public override void Update()
        {
            base.Update();
            var g = Catalog.Get(GearId);
            if (g == null || g.Battery > 0 || insertedBattery == null) return; // battery guns keep their real charge
            // the bar shows the cooldown: empty right after a use, full when it's ready again
            float left = NextUse - Time.time;
            insertedBattery.charge = left > 0f ? Mathf.Clamp01(1f - left / cooldownLength) : 1f;
            insertedBattery.empty = false; // never "dead": the game would refuse to use it
        }
        public bool HasMark; public Vector3 Mark; public bool MarkInside; // Relay Beacon: the spot it sends you back to

        public override void ItemActivate(bool used, bool buttonDown = true)
        {
            base.ItemActivate(used, buttonDown);
            if (!buttonDown || playerHeldBy == null || !IsOwner) return;
            GearUse.Use(this);
        }

        /// <summary>The tips at the top right, plus how many uses are left (the user, 2026-11-27: like the shotgun's shells).</summary>
        public override void SetControlTipsForItem()
        {
            var tips = itemProperties?.toolTips ?? new string[0];
            var g = Catalog.Get(GearId);
            if (Plugin.Config2.ShowUsesLeft.Value && g != null && g.Battery <= 0)
            {
                int left = UsesLeft >= 0 ? UsesLeft : GearUse.UsesFor(GearId, Store.S.Progress(GearId).DurationLevel);
#if DEBUG
                if (Store.S.DebugUnlimited) left = int.MaxValue;
#endif
                tips = tips.Concat(new[] { left == int.MaxValue ? "Uses left : unlimited" : $"Uses left : {left}" }).ToArray();
            }
            HUDManager.Instance?.ChangeControlTipMultiple(tips, true, itemProperties);
        }

        /// <summary>Refresh the tips if the local player is holding this.</summary>
        public void RefreshTips()
        {
            var me = StartOfRound.Instance?.localPlayerController;
            if (me != null && playerHeldBy == me && me.currentlyHeldObjectServer == this) SetControlTipsForItem();
        }

        public override int GetItemDataToSave() => UsesLeft;
        public override void LoadItemSaveData(int saveData) { UsesLeft = saveData; }
    }

    internal static class GearUse
    {
        public static AudioClip HornClip, StimClip;

        /// <summary>Every player's game: a quick burst of green sparks around someone who used a Stim Shot.</summary>
        public static void StimBurst(Vector3 at)
        {
            var mat = Lidar.Glow(new Color(0.45f, 1f, 0.4f)); if (mat == null) return;
            var go = new GameObject("CompanyRnD.Stim"); go.transform.position = at;
            var pts = new List<Vector3>(); for (int i = 0; i < 40; i++) pts.Add(Random.onUnitSphere * Random.Range(0.3f, 0.7f));
            var mesh = Lidar.Dots(pts, 0.035f);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            StartOfRound.Instance.StartCoroutine(Expand(go, mesh));
        }

        static IEnumerator Expand(GameObject go, Mesh mesh)
        {
            for (float t = 0f; t < 0.6f && go != null; t += Time.deltaTime) { go.transform.localScale = Vector3.one * (1f + t * 2.5f); yield return null; }
            if (go != null) Object.Destroy(go);
            Object.Destroy(mesh);
        }

        /// <summary>Uses come from the duration track: 1, 3, 5, ... and unlimited once it's permanent.</summary>
        public static int UsesFor(string gearId, int durationLevel)
        {
            float steps = Rules.Steps(gearId, "duration", durationLevel);
            return steps >= Research.Permanent ? int.MaxValue : Rules.Whole(1f + 2f * steps);
        }

        public static void Use(GearItem it)
        {
            var p = it.playerHeldBy;
            var g = Catalog.Get(it.GearId);
            if (!Rules.On(it.GearId))
            {
                HUDManager.Instance?.DisplayTip(g?.Name, "The host has turned this item off.", false, false, "");
                TestLog.Log("USE", $"gear={it.GearId} blocked=turned_off");
                return;
            }
            var prog = Store.S.Progress(it.GearId);
            int raw = Mathf.Max(1, prog.EffectLevel);      // the researched level (what's sent to the host)
            float lvl = Rules.Effect(it.GearId, raw);      // what it gives here
            if (it.UsesLeft < 0) it.UsesLeft = UsesFor(it.GearId, prog.DurationLevel);
#if DEBUG
            TestLog.Log("USE", $"gear={it.GearId} lvl={lvl} uses_before={it.UsesLeft} unlimited={Store.S.DebugUnlimited} at={TestLog.P(p.transform.position)} inside={p.isInsideFactory} cooling={(Time.time < it.NextUse)}");
#endif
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
                TestLog.Log("USE", $"gear={it.GearId} blocked=cooldown seconds_left={it.NextUse - Time.time:0.0}");
                return;
            }
            it.StartCooldown(Research.CooldownFor(g, prog.CooldownLevel));

            // the Specimen Jar only gets used up when there's something to catch
            EnemyAI jarTarget = null;
            if (it.GearId == "jar" && !Specimens.CanJar(p, lvl, out jarTarget, out var why))
            {
                HUDManager.Instance?.DisplayTip(g?.Name, why, false, false, "");
                TestLog.Log("JAR", $"no_catch reason=\"{why}\"");
                it.NextUse = Time.time + 0.5f;
                return;
            }

            // the Relay Beacon's first use only marks the spot, and costs nothing
            if (it.GearId == "relay" && !it.HasMark)
            {
                it.HasMark = true; it.Mark = p.transform.position; it.MarkInside = p.isInsideFactory;
                HUDManager.Instance?.DisplayTip(g?.Name, "Spot marked. Use it again to come back here.", false, false, "");
                TestLog.Log("RELAY", $"marked at={TestLog.P(it.Mark)} inside={it.MarkInside}");
                return;
            }

            // use up a charge first: an item used up is gone before anything moves the player or drops their items
            var at = p.transform.position; var fwd = p.transform.forward;
#if DEBUG
            if (!Store.S.DebugUnlimited)
#endif
            if (it.UsesLeft != int.MaxValue) it.UsesLeft--;
            bool gone = it.UsesLeft <= 0;
            Net.Send(new Request { Type = "spend", Name = it.NetworkObjectId.ToString() }); // the host keeps the real count
            if (gone) p.DespawnHeldObject();
            switch (it.GearId)
            {
                case "recall": Recall(p, lvl); break;
                case "relay": Relay(p, lvl, it.Mark, it.MarkInside); break;
                case "lidar": Lidar.Pulse(p.gameplayCamera.transform.position, lvl); break;
                case "jammer": EffectsHud.Start("jammer", JamSeconds(lvl)); Net.Send(new Request { Type = "use", GearId = "jammer", Value = raw, Pos = V(at) }); break;
                case "scare":
                    if (HornClip != null && p.itemAudio != null) p.itemAudio.PlayOneShot(HornClip);
                    Net.Send(new Request { Type = "use", GearId = "scare", Value = raw, Pos = V(at) });
                    break;
                case "stim":
                    p.StartCoroutine(Stim(p, lvl));
                    // feedback (the user, 2026-11-27): a hiss, a jolt, a wobble, and green sparks everyone sees
                    if (StimClip != null && p.itemAudio != null) p.itemAudio.PlayOneShot(StimClip);
                    HUDManager.Instance?.ShakeCamera(ScreenShakeType.Small);
                    p.drunkness = Mathf.Max(p.drunkness, 0.35f);
                    Net.Send(new Request { Type = "beam", GearId = "stim", Pos = new[] { at.x, at.y + 1.2f, at.z, at.x, at.y, at.z } });
                    break;
                case "flare": Net.Send(new Request { Type = "use", GearId = "flare", Value = raw, Pos = V(at + fwd * 0.6f) }); break;
                case "mine": Net.Send(new Request { Type = "use", GearId = "mine", Value = raw, Pos = V(at + fwd * 1.2f) }); break;
                case "jar": Net.Send(new Request { Type = "use", GearId = "jar", Value = raw, Pos = V(at), Name = jarTarget.NetworkObjectId.ToString() }); break;
                case "sporebomb": case "slimetrap": case "stasis": case "decoy":
                    Net.Send(new Request { Type = "use", GearId = it.GearId, Value = raw, Pos = V(at + fwd * (it.GearId == "sporebomb" ? 0f : 1.2f)) }); break;
                case "cloak":
                    Net.Send(new Request { Type = "use", GearId = "cloak", Value = raw, Pos = V(at), Slot = (int)p.playerClientId });
                    HUDManager.Instance?.DisplayTip(g?.Name, $"Enemies can't see you for {Specimens.CloakSeconds(lvl):0} s.", false, false, "");
                    break;
                case "hook": Specimens.Hook(p, lvl); break;
            }
            TestLog.Log("USE", $"gear={it.GearId} done uses_after={it.UsesLeft} gone={gone} cooldown={Research.CooldownFor(g, prog.CooldownLevel):0.0}");
            if (gone) HUDManager.Instance?.DisplayTip(g?.Name, "Used up.", false, false, "");
            else it.RefreshTips(); // the count at the top right
        }

        /// <summary>Back to the spot the Relay Beacon marked. Level 1 drops what you carry; level 2+ keeps it.</summary>
        static void Relay(PlayerControllerB p, float lvl, Vector3 to, bool inside)
        {
            if (lvl < 2) p.DropAllHeldItemsAndSyncNonexact();
            p.isInsideFactory = inside;
            StartOfRound.Instance.SwitchIsInsideFactoryRpc((int)p.playerClientId, inside);
            bool inShip = StartOfRound.Instance.shipInnerRoomBounds != null && StartOfRound.Instance.shipInnerRoomBounds.bounds.Contains(to);
            p.isInElevator = inShip; p.isInHangarShipRoom = inShip;
            p.averageVelocity = 0f; p.velocityLastFrame = Vector3.zero;
            var was = p.transform.position;
            p.TeleportPlayer(to, false, 0f, false, true);
            TestLog.Log("RELAY", $"teleported from={TestLog.P(was)} to={TestLog.P(to)} inside={inside} kept_items={lvl >= 2}");
        }

        static float JamSeconds(float lvl) => 6f + 3f * lvl;
        static float[] V(Vector3 v) => new[] { v.x, v.y, v.z, 0f };

        /// <summary>Back to the ship, the way the ship teleporter does it. Level 1 drops what you carry; level 2+ keeps it.</summary>
        static void Recall(PlayerControllerB p, float lvl)
        {
            var sor = StartOfRound.Instance;
            if (lvl < 2) p.DropAllHeldItemsAndSyncNonexact();
            if (p.isInsideFactory) sor.SwitchIsInsideFactoryRpc((int)p.playerClientId, false);
            var to = sor.playerSpawnPositions != null && sor.playerSpawnPositions.Length > 0 ? sor.playerSpawnPositions[0].position : sor.middleOfShipNode.position;
            p.isInElevator = true; p.isInHangarShipRoom = true; p.isInsideFactory = false;
            p.averageVelocity = 0f; p.velocityLastFrame = Vector3.zero;
            var was = p.transform.position;
            p.TeleportPlayer(to, false, 0f, false, true);
            TestLog.Log("RECALL", $"teleported from={TestLog.P(was)} to={TestLog.P(to)} kept_items={lvl >= 2}");
        }

        static IEnumerator Stim(PlayerControllerB p, float lvl)
        {
            p.sprintMeter = 1f;
            float boost = 1f + 0.15f * lvl, t = 6f + 2f * lvl;
            TestLog.Log("STIM", $"speed_before={p.movementSpeed:0.00} boost={boost:0.00} seconds={t:0}");
            p.movementSpeed *= boost;
            EffectsHud.Start("stim", t);
            float until = Time.time + t;
            while (Time.time < until && p != null && !p.isPlayerDead) { p.sprintMeter = Mathf.Max(p.sprintMeter, 0.6f); yield return null; }
            if (p != null) p.movementSpeed /= boost;
        }

        // ---------------- host side ----------------
        public static void OnHost(Request r)
        {
            var at = new Vector3(r.Pos[0], r.Pos[1], r.Pos[2]);
            float lvl = Rules.Effect(r.GearId, Mathf.Max(1, r.Value));
            switch (r.GearId)
            {
                case "smg": case "arc": case "shrink": case "freeze": Weapons.OnHostHit(r); break;
                case "mine": Weapons.PlaceMine(at); break;
                case "jar": case "cloak": case "sporebomb": case "slimetrap": case "stasis": case "decoy": Specimens.OnHost(r); break;
                case "jammer":
                {
                    float range = 12f + 4f * lvl, time = JamSeconds(lvl);
                    var turrets = Object.FindObjectsOfType<Turret>().Where(t => t.turretActive && Vector3.Distance(t.transform.position, at) < range).ToList();
                    var mines = Object.FindObjectsOfType<Landmine>().Where(m => m.mineActivated && Vector3.Distance(m.transform.position, at) < range).ToList();
                    TestLog.Log("JAMMER", $"range={range:0} seconds={time:0} turrets={turrets.Count} mines={mines.Count}");
                    foreach (var t in turrets) t.ToggleTurretServerRpc(false);
                    foreach (var m in mines) m.ToggleMineServerRpc(false);
                    Net.NoticeAllRaw(new Reply { Type = "jam", Pos = new[] { at.x, at.y, at.z, range, time } });
                    StartOfRound.Instance.StartCoroutine(Rearm(turrets, mines, time));
                    break;
                }
                case "scare":
                {
                    float range = 10f + 3f * lvl, time = 1.5f + 0.75f * lvl;
                    foreach (var e in Object.FindObjectsOfType<EnemyAI>())
                        if (!e.isEnemyDead && Vector3.Distance(e.transform.position, at) < range) Weapons.StunAll(e, time);
                    RoundManager.Instance.PlayAudibleNoise(at, 30f, 1f, 0, false, 0);
                    TestLog.Log("SCARE", $"range={range:0} stun={time:0.0} enemies_in_range={Object.FindObjectsOfType<EnemyAI>().Count(e => !e.isEnemyDead && Vector3.Distance(e.transform.position, at) < range)}");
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

        /// <summary>Every player's game: the Trap Jammer's feedback. A falling electronic whine, a yellow ring that sweeps
        /// out to its range, and a yellow ring around every turret and mine it shut off, for as long as they're off.</summary>
        public static void Jam(float[] p)
        {
            var at = new Vector3(p[0], p[1], p[2]); float range = p[3], time = p[4];
            var col = new Color(1f, 0.85f, 0.2f);
            var src = new GameObject("CompanyRnD.JamSound"); src.transform.position = at;
            var a = src.AddComponent<AudioSource>(); a.spatialBlend = 1f; a.maxDistance = 25f; a.rolloffMode = AudioRolloffMode.Linear;
            a.clip = JamClip ?? Weapons.ZapClip; a.pitch = 0.7f; if (a.clip != null) a.Play();
            Object.Destroy(src, 3f);
            StartOfRound.Instance.StartCoroutine(Sweep(at, range, col));
            foreach (var t in Object.FindObjectsOfType<Turret>()) if (Vector3.Distance(t.transform.position, at) < range) Marker(t.transform.position, col, time);
            foreach (var m in Object.FindObjectsOfType<Landmine>()) if (Vector3.Distance(m.transform.position, at) < range) Marker(m.transform.position, col, time);
        }
        public static AudioClip JamClip;

        static IEnumerator Sweep(Vector3 at, float range, Color col)
        {
            var mat = Lidar.Glow(col); if (mat == null) yield break;
            var go = new GameObject("CompanyRnD.JamRing"); go.transform.position = at + Vector3.up * 0.3f;
            var pts = new List<Vector3>(); for (int i = 0; i < 64; i++) { float k = i * Mathf.PI * 2f / 64f; pts.Add(new Vector3(Mathf.Cos(k), 0f, Mathf.Sin(k))); }
            go.AddComponent<MeshFilter>().sharedMesh = Lidar.Dots(pts, 0.04f);
            var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            for (float t = 0f; t < 0.6f && go != null; t += Time.deltaTime)
            {
                float r = Mathf.Lerp(0.5f, range, t / 0.6f);
                go.transform.localScale = new Vector3(r, 1f, r);
                yield return null;
            }
            if (go != null) { Object.Destroy(go.GetComponent<MeshFilter>().sharedMesh); Object.Destroy(go); }
        }

        static void Marker(Vector3 at, Color col, float seconds)
        {
            var mat = Lidar.Glow(col); if (mat == null) return;
            var go = new GameObject("CompanyRnD.Jammed"); go.transform.position = at + Vector3.up * 0.1f;
            var pts = new List<Vector3>(); for (int i = 0; i < 16; i++) { float k = i * Mathf.PI * 2f / 16f; pts.Add(new Vector3(Mathf.Cos(k) * 0.6f, 0f, Mathf.Sin(k) * 0.6f)); }
            var mesh = Lidar.Dots(pts, 0.04f);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Object.Destroy(go, seconds); Object.Destroy(mesh, seconds + 0.1f);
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

    /// <summary>The game adds 4 cm when a player drops an item (GetItemFloorPosition), but not when one falls after it spawns
    /// (FallToGround). Our resting heights expect it both times: without it, a spawned Flare Pack was buried (2026-11-29).</summary>
    [HarmonyPatch(typeof(GrabbableObject), "FallToGround")]
    internal static class SpawnedHeightPatch
    {
        static void Postfix(GrabbableObject __instance, bool justSpawned)
        {
            // when it has just spawned, the game only waits here, then calls this again
            if (justSpawned || __instance.itemProperties == null || !UsableItems.rests.Contains(__instance.itemProperties)) return;
            // the game's own ray (and the same layers): with no floor under it, the item stays where it is
            if (!Physics.Raycast(__instance.transform.position, Vector3.down, 80f, 268437760)) return;
            var parent = __instance.transform.parent;
            __instance.targetFloorPosition += parent != null ? parent.InverseTransformVector(Vector3.up * 0.04f) : Vector3.up * 0.04f;
        }
    }
}
