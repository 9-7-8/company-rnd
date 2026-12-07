using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using HarmonyLib;
using LethalLib.Modules;
using UnityEngine;
using NetworkPrefabs = LethalLib.Modules.NetworkPrefabs;
using Object = UnityEngine.Object;

namespace CompanyRnD
{
    /// <summary>Upgrade paths for every piece of vanilla gear (the user, 2026-11-27). Researching a vanilla item upgrades
    /// every copy of it the crew has or buys ("upgrades replace vanilla"). Tracks:
    ///   effect   = stronger (shovel hits, light range, jetpack thrust, walkie range, stun time)
    ///   duration = lasts longer (battery, fuel, paint, how long a ladder stays up)
    ///   cooldown = faster (shovel swing, shotgun reload, lock picking)
    /// Config Upgrades/BuyStockVersion (default off) also sells an un-upgraded "(stock)" copy of each in the store.</summary>
    internal static partial class VanillaUpgrades
    {
        // Everything below goes through Rules, so an item whose upgrades are turned off counts as not upgraded.
        public static float EffectLevel(string id) => Rules.Effect(id, Store.S.Progress(id).EffectLevel);
        /// <summary>Strength multiplier: +25% per effect level above 1.</summary>
        public static float Strength(string id) => 1f + 0.25f * (EffectLevel(id) - 1);
        /// <summary>How much longer things last: +50% per duration level.</summary>
        public static float Lasts(string id) => 1f + 0.5f * Rules.Steps(id, "duration", Store.S.Progress(id).DurationLevel);
        public static float Lasts(GearDef g, int lvl) => 1f + 0.5f * Rules.Steps(g.Id, "duration", lvl);
        /// <summary>Time taken, as a share of vanilla: 20% less per cooldown level.</summary>
        public static float TimeShare(string id) => Mathf.Pow(0.8f, Rules.Steps(id, "cooldown", Store.S.Progress(id).CooldownLevel));
        public static float TimeShare(GearDef g, int lvl) => Mathf.Pow(0.8f, Rules.Steps(g.Id, "cooldown", lvl));

        static GearDef Def(string itemName) => Catalog.Gear.FirstOrDefault(g => g.Vanilla == itemName);
        static string IdFor(GrabbableObject o) => o?.itemProperties != null ? Def(o.itemProperties.itemName)?.Id : null;

        // ---------------- applied every couple of seconds in every player's game ----------------
        static readonly Dictionary<Item, float> batteryBase = new Dictionary<Item, float>();
        static readonly Dictionary<int, (float range, float intensity)> lightBase = new Dictionary<int, (float, float)>();
        static readonly Dictionary<int, float> numberBase = new Dictionary<int, float>();
        static List<ExtensionLadderItem> ladders = new List<ExtensionLadderItem>();
        static float nextRefresh;

        public static void Tick()
        {
            if (StartOfRound.Instance == null) return;
            if (Time.time >= nextRefresh) { nextRefresh = Time.time + 2f; Refresh(); }
            // ladders stay up longer: their timer counts up, so let it run slower
            foreach (var l in ladders)
            {
                if (l == null || !l.ladderActivated) continue;
                var id = IdFor(l); if (id == null) continue;
                float k = Lasts(id);
                if (k > 1f) l.ladderTimer -= Time.deltaTime * (1f - 1f / k);
            }
            SlowDrain();
        }

        static void Refresh()
        {
            // batteries last longer: the item's battery time is shared by every copy
            // (AllTracks, not Has: one that has just been turned off has to be put back to normal)
            foreach (var g in Catalog.Gear.Where(x => x.Vanilla != null && Catalog.AllTracks(x).Contains("duration")))
            {
                var item = StartOfRound.Instance.allItemsList?.itemsList?.FirstOrDefault(i => i != null && i.itemName == g.Vanilla);
                if (item == null || !item.requiresBattery) continue;
                if (!batteryBase.TryGetValue(item, out var b)) batteryBase[item] = b = item.batteryUsage;
                item.batteryUsage = b * Lasts(g.Id);
                TestLog.Log("UPGRADE", $"battery item=\"{item.itemName}\" seconds={item.batteryUsage:0} base={b:0}", 60f, "bat" + item.itemName);
            }
            foreach (var s in Object.FindObjectsOfType<Shovel>())
                if (s.itemProperties?.itemName == "Shovel") { s.shovelHitForce = Rules.Whole(EffectLevel(IdFor(s) ?? "v_shovel")); TestLog.Log("UPGRADE", $"shovel force={s.shovelHitForce} swing_time_share={TimeShare("v_shovel"):0.00}", 60f, "shovel"); }
            foreach (var k in Object.FindObjectsOfType<KnifeItem>())
            {
                var id = IdFor(k); if (id == null) continue;
                int key = k.GetInstanceID();
                if (!numberBase.TryGetValue(key, out var b)) numberBase[key] = b = k.knifeHitForce;
                k.knifeHitForce = Mathf.RoundToInt(b) + Rules.Whole(EffectLevel(id)) - 1;
                TestLog.Log("UPGRADE", $"knife force={k.knifeHitForce} base={b:0}", 60f, "knife");
            }
            foreach (var f in Object.FindObjectsOfType<FlashlightItem>())
            {
                var id = IdFor(f); if (id == null || f.flashlightBulb == null) continue;
                int key = f.GetInstanceID();
                if (!lightBase.TryGetValue(key, out var b)) lightBase[key] = b = (f.flashlightBulb.range, f.initialIntensity);
                float k = Strength(id);
                f.flashlightBulb.range = b.range * k;
                f.initialIntensity = b.intensity * k;
                TestLog.Log("UPGRADE", $"light item=\"{f.itemProperties.itemName}\" range={f.flashlightBulb.range:0.0} intensity={f.initialIntensity:0}", 60f, "light" + key);
                if (f.flashlightBulb.enabled && f.flashlightBulb.intensity > 0f) f.flashlightBulb.intensity = f.initialIntensity;
            }
            foreach (var j in Object.FindObjectsOfType<JetpackItem>())
            {
                var id = IdFor(j); if (id == null) continue;
                int key = j.GetInstanceID();
                if (!numberBase.TryGetValue(key, out var b)) numberBase[key] = b = j.jetpackAcceleration;
                j.jetpackAcceleration = b * Strength(id);
                TestLog.Log("UPGRADE", $"jetpack acceleration={j.jetpackAcceleration:0.0} base={b:0.0}", 60f, "jet");
            }
            foreach (var w in Object.FindObjectsOfType<WalkieTalkie>())
            {
                var id = IdFor(w); if (id == null) continue;
                int key = w.GetInstanceID();
                if (!numberBase.TryGetValue(key, out var b)) numberBase[key] = b = w.recordingRange;
                w.recordingRange = b * Strength(id);
                TestLog.Log("UPGRADE", $"walkie range={w.recordingRange:0.0} base={b:0.0}", 60f, "walkie");
            }
            ladders = Object.FindObjectsOfType<ExtensionLadderItem>().ToList();
        }

        // TZP, spray paint and weed killer: the held one empties more slowly
        static GrabbableObject drainItem; static float drainLast;
        static void SlowDrain()
        {
            var held = StartOfRound.Instance.localPlayerController?.currentlyHeldObjectServer;
            if (held != drainItem) { drainItem = held; drainLast = Amount(held); return; }
            var id = IdFor(held);
            float now = Amount(held);
            if (id != null && now >= 0f && now < drainLast)
            {
                float k = Lasts(id);
                if (k > 1f) { now = drainLast - (drainLast - now) / k; SetAmount(held, now); }
            }
            drainLast = now;
        }
        static float Amount(GrabbableObject o) => o is TetraChemicalItem t ? t.fuel : o is SprayPaintItem s ? s.sprayCanTank : -1f;
        static void SetAmount(GrabbableObject o, float v) { if (o is TetraChemicalItem t) t.fuel = v; else if (o is SprayPaintItem s) s.sprayCanTank = v; }

        // ---------------- a stun grenade stuns longer ----------------
        // (the user, 2026-11-27: Stun Grenade+ is folded into this upgrade path)
        public static float StunRadius(float lvl) => 12f + 2f * (lvl - 1);
        public static float StunSeconds(float lvl) => 5f + 1.5f * (lvl - 1);

        public static void OnStunGrenade(StunGrenadeItem g, Vector3 at)
        {
            if (g.itemProperties?.itemName != "Stun grenade") return;
            float lvl = EffectLevel("v_stun");
            if (lvl <= 1) return;
            // every player's game runs this, like the vanilla flash, so enemies whichever game runs them are stunned
            TestLog.Log("STUNGRENADE", $"upgraded lvl={lvl} radius={StunRadius(lvl):0} seconds={StunSeconds(lvl):0.0}");
            foreach (var e in Object.FindObjectsOfType<EnemyAI>())
                if (!e.isEnemyDead && Vector3.Distance(e.transform.position, at) < StunRadius(lvl)) Weapons.StunHere(e, StunSeconds(lvl));
        }

        // ---------------- config: also sell un-upgraded "(stock)" copies ----------------
        static bool stockMade;
        /// <summary>The (stock) copies and their prices: sold in CRD STORE, not the game's own store.</summary>
        public static readonly List<(string name, int price)> Stock = new List<(string, int)>();
        public static void MakeStockCopies(List<GameObject> prefabs)
        {
            if (stockMade || !Plugin.Config2.BuyStockVersion.Value) return;
            stockMade = true;
            foreach (var g in Catalog.Gear.Where(x => x.Vanilla != null))
            {
                var src = prefabs.FirstOrDefault(p => p.GetComponent<GrabbableObject>()?.itemProperties?.itemName == g.Vanilla);
                if (src == null) continue;
                var orig = src.GetComponent<GrabbableObject>().itemProperties;
                if (orig.creditsWorth <= 0) continue; // not sold in the store
                var go = NetworkPrefabs.CloneNetworkPrefab(src, "CompanyRnD_stock_" + g.Id);
                ParentSync.Off(go); // as the game's own items (5gj); the copy keeps theirs, this makes sure
                go.AddComponent<Findable>();
                var item = Object.Instantiate(orig);
                item.name = "CompanyRnD_stock_" + g.Id + "Item";
                item.itemName = g.Vanilla + " (stock)"; item.spawnPrefab = go;
                go.GetComponent<GrabbableObject>().itemProperties = item;
                foreach (var sn in go.GetComponentsInChildren<ScanNodeProperties>(true)) sn.headerText = item.itemName;
                Items.RegisterItem(item);
                Stock.Add((item.itemName, orig.creditsWorth));
            }
        }
    }
}
