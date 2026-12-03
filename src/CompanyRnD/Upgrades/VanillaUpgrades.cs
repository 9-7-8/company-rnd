using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using LethalLib.Modules;
using Unity.Netcode;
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
    internal static class VanillaUpgrades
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

        // ---------------- lock picking is faster ----------------
        [HarmonyPatch(typeof(DoorLock), "Update")]
        internal static class LockPickPatch
        {
            static void Postfix(DoorLock __instance)
            {
                if (!__instance.isPickingLock || __instance.lockPickTimeLeft <= 0f) return;
                float share = TimeShare("v_lockpicker");
                if (share < 1f) { __instance.lockPickTimeLeft -= Time.deltaTime * (1f / share - 1f); TestLog.Log("UPGRADE", $"lockpick speed={1f / share:0.00}x time_left={__instance.lockPickTimeLeft:0.0}", 2f, "lock"); }
            }
        }

        // ---------------- the radar booster's flash recharges faster ----------------
        [HarmonyPatch(typeof(RadarBoosterItem), "Update")]
        internal static class RadarFlashPatch
        {
            static void Postfix(RadarBoosterItem __instance)
            {
                if (__instance.flashCooldown <= 0f || IdFor(__instance) == null) return;
                float share = TimeShare("v_radar");
                if (share < 1f)
                {
                    __instance.flashCooldown = Mathf.Max(0f, __instance.flashCooldown - Time.deltaTime * (1f / share - 1f));
                    TestLog.Log("UPGRADE", $"radar flash_cooldown={__instance.flashCooldown:0.0} speed={1f / share:0.00}x", 2f, "radar");
                }
            }
        }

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

        // ---------------- the knife can deal damage again sooner (vanilla: 0.43 s between hits) ----------------
        [HarmonyPatch(typeof(KnifeItem), "HitKnife")]
        internal static class KnifePatch
        {
            static void Postfix(KnifeItem __instance)
            {
                var id = IdFor(__instance); if (id == null) return;
                // a hit that dealt damage just stamped the time: move the stamp back so the next hit comes sooner
                if (Mathf.Abs(__instance.timeAtLastDamageDealt - Time.realtimeSinceStartup) < 0.001f)
                    __instance.timeAtLastDamageDealt -= 0.43f * (1f - TimeShare(id));
                TestLog.Log("UPGRADE", $"knife next_hit_after={0.43f * TimeShare(id):0.000}s");
            }
        }

        // ---------------- shovel swings and shotgun reloads are faster ----------------
        /// <summary>Called from the patched coroutines in place of "new WaitForSeconds(t)".</summary>
        public static WaitForSeconds Wait(float seconds, object stateMachine, string id)
        {
            var owner = OwnerOf(stateMachine);
            if (owner == null || IdFor(owner) != id) return new WaitForSeconds(seconds); // a "(stock)" copy stays vanilla
            // the zap gun gets faster with its effect level (the user, 2026-11-27); the rest with their cooldown level
            float scaled = id == "v_zap" ? seconds / Strength(id) : seconds * TimeShare(id);
            TestLog.Log("UPGRADE", $"wait id={id} vanilla={seconds:0.00}s now={scaled:0.000}s", 5f, "wait" + id + seconds);
            return new WaitForSeconds(scaled);
        }
        static readonly Dictionary<Type, FieldInfo> thisFields = new Dictionary<Type, FieldInfo>();
        static GrabbableObject OwnerOf(object sm)
        {
            if (sm == null) return null;
            var t = sm.GetType();
            if (!thisFields.TryGetValue(t, out var f)) thisFields[t] = f = t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).FirstOrDefault(x => x.Name.Contains("4__this"));
            return f?.GetValue(sm) as GrabbableObject;
        }

        static IEnumerable<CodeInstruction> FasterWaits(IEnumerable<CodeInstruction> code, string id)
        {
            var ctor = AccessTools.Constructor(typeof(WaitForSeconds), new[] { typeof(float) });
            var wait = AccessTools.Method(typeof(VanillaUpgrades), nameof(Wait));
            foreach (var ci in code)
            {
                if (ci.opcode == OpCodes.Newobj && Equals(ci.operand, ctor))
                {
                    var first = new CodeInstruction(OpCodes.Ldarg_0);
                    ci.MoveLabelsTo(first); ci.MoveBlocksTo(first); // jumps to the old instruction land on the new code
                    yield return first;
                    yield return new CodeInstruction(OpCodes.Ldstr, id);
                    yield return new CodeInstruction(OpCodes.Call, wait);
                }
                else yield return ci;
            }
        }

        // ---------------- the shotgun holds more shells (the user, 2026-11-27: "lasts longer" on the shotgun) ----------------
        /// <summary>Shells a shotgun holds: 2, plus one per duration level.</summary>
        public static int MaxShells() => Shells(Store.S.Progress("v_shotgun").DurationLevel);
        public static int Shells(int durationLevel) => 2 + Rules.Whole(Rules.Steps("v_shotgun", "duration", durationLevel));

        /// <summary>The game hard-codes 2 shells in the reload check and the two clamps; swap each 2 for MaxShells().</summary>
        static IEnumerable<CodeInstruction> MoreShells(IEnumerable<CodeInstruction> code)
        {
            var list = code.ToList();
            var clamp = AccessTools.Method(typeof(Mathf), nameof(Mathf.Clamp), new[] { typeof(int), typeof(int), typeof(int) });
            var shells = AccessTools.Field(typeof(ShotgunItem), nameof(ShotgunItem.shellsLoaded));
            var max = AccessTools.Method(typeof(VanillaUpgrades), nameof(MaxShells));
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].opcode != OpCodes.Ldc_I4_2) continue;
                bool clampMax = i + 1 < list.Count && list[i + 1].Calls(clamp);
                bool compare = i > 0 && list[i - 1].LoadsField(shells) && i + 1 < list.Count && (list[i + 1].opcode == OpCodes.Blt || list[i + 1].opcode == OpCodes.Blt_S);
                if (!clampMax && !compare) continue;
                var call = new CodeInstruction(OpCodes.Call, max);
                list[i].MoveLabelsTo(call); list[i].MoveBlocksTo(call);
                list[i] = call;
            }
            return list;
        }

        [HarmonyPatch(typeof(ShotgunItem), "ShootGun")]
        internal static class ShellsShoot { static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> c) => MoreDamage(MoreShells(c)); }

        /// <summary>A player's shotgun hits harder: +1 per effect level above 1 (a nutcracker's gun, held by no player, stays vanilla).</summary>
        public static bool HitHarder(IHittable target, int force, Vector3 dir, GameNetcodeStuff.PlayerControllerB by, bool sfx, int hitId)
        {
            if (by != null) { int more = Rules.Whole(EffectLevel("v_shotgun")) - 1; TestLog.Log("SHOTGUN", $"hit force={force}->{force + more}"); force += more; }
            return target.Hit(force, dir, by, sfx, hitId);
        }

        static IEnumerable<CodeInstruction> MoreDamage(IEnumerable<CodeInstruction> code)
        {
            var hit = AccessTools.Method(typeof(IHittable), nameof(IHittable.Hit));
            var mine = AccessTools.Method(typeof(VanillaUpgrades), nameof(HitHarder));
            foreach (var ci in code)
            {
                if ((ci.opcode == OpCodes.Callvirt || ci.opcode == OpCodes.Call) && Equals(ci.operand, hit))
                {
                    var call = new CodeInstruction(OpCodes.Call, mine);
                    ci.MoveLabelsTo(call); ci.MoveBlocksTo(call);
                    yield return call;
                }
                else yield return ci;
            }
        }
        [HarmonyPatch(typeof(ShotgunItem), "ItemInteractLeftRight")]
        internal static class ShellsReloadCheck { static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> c) => MoreShells(c); }
        [HarmonyPatch(typeof(ShotgunItem), "ReloadGunEffectsClientRpc")]
        internal static class ShellsReloadRpc { static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> c) => MoreShells(c); }
        [HarmonyPatch]
        internal static class ShellsReloadAnim
        {
            static MethodBase TargetMethod() => AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(ShotgunItem), "reloadGunAnimation"));
            static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> c) => MoreShells(c);
        }

        [HarmonyPatch]
        internal static class ZapScanPatch
        {
            static MethodBase TargetMethod() => AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(PatcherTool), "ScanGun"));
            static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> code) => FasterWaits(code, "v_zap");
        }

        [HarmonyPatch]
        internal static class ZapLockOnPatch
        {
            static MethodBase TargetMethod() => AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(PatcherTool), "beginShockGame"));
            static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> code) => FasterWaits(code, "v_zap");
        }

        [HarmonyPatch]
        internal static class ShovelSwingPatch
        {
            static MethodBase TargetMethod() => AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Shovel), "reelUpShovel"));
            static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> code) => FasterWaits(code, "v_shovel");
        }

        [HarmonyPatch]
        internal static class ShotgunReloadPatch
        {
            static MethodBase TargetMethod() => AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(ShotgunItem), "reloadGunAnimation"));
            static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> code) => FasterWaits(code, "v_shotgun");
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
