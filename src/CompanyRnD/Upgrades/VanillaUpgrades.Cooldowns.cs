using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace CompanyRnD
{
    // Cooldown tracks: lock picking, radar flash, knife, and the shortened waits in the shovel, zap gun and shotgun coroutines. See VanillaUpgrades.cs.
    internal static partial class VanillaUpgrades
    {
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
            // the zap gun gets faster with its effect level; the rest with their cooldown level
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

        // The four below: each of these game coroutines waits a fixed time; FasterWaits swaps those waits for researched ones.
        [HarmonyPatch]
        internal static class ZapScanPatch
        {
            static MethodBase TargetMethod() => AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(PatcherTool), "ScanGun"));
            static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> code) => FasterWaits(code, "v_zap");
        }

        // The Zap Gun's lock-on wait.
        [HarmonyPatch]
        internal static class ZapLockOnPatch
        {
            static MethodBase TargetMethod() => AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(PatcherTool), "beginShockGame"));
            static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> code) => FasterWaits(code, "v_zap");
        }

        // The shovel's wind-up before a swing.
        [HarmonyPatch]
        internal static class ShovelSwingPatch
        {
            static MethodBase TargetMethod() => AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(Shovel), "reelUpShovel"));
            static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> code) => FasterWaits(code, "v_shovel");
        }

        // The shotgun's reload animation.
        [HarmonyPatch]
        internal static class ShotgunReloadPatch
        {
            static MethodBase TargetMethod() => AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(ShotgunItem), "reloadGunAnimation"));
            static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> code) => FasterWaits(code, "v_shotgun");
        }
    }
}
