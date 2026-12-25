using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace CompanyRnD
{
    // Shotgun: more shells and harder hits. See VanillaUpgrades.cs.
    internal static partial class VanillaUpgrades
    {
        // ---------------- the shotgun holds more shells (the user: "lasts longer" on the shotgun) ----------------
        /// <summary>Shells a shotgun holds: 2, plus one per duration level.</summary>
        public static int MaxShells() => Shells(Store.S.Progress("v_shotgun").DurationLevel);
        public static int Shells(int durationLevel) => 2 + Rules.Whole(Rules.Steps("v_shotgun", TrackId.Duration, durationLevel));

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

        // Firing: the shell clamp (MoreShells) and the hit on whatever is shot (MoreDamage).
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

        // The three places the game checks or clamps the shell count when reloading: the key press, the reload seen by
        // everyone, and the reload animation.
        [HarmonyPatch(typeof(ShotgunItem), "ItemInteractLeftRight")]
        internal static class ShellsReloadCheck { static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> c) => MoreShells(c); }
        // The reload as every player's game plays it.
        [HarmonyPatch(typeof(ShotgunItem), "ReloadGunEffectsClientRpc")]
        internal static class ShellsReloadRpc { static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> c) => MoreShells(c); }
        // The reload animation coroutine.
        [HarmonyPatch]
        internal static class ShellsReloadAnim
        {
            static MethodBase TargetMethod() => AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(ShotgunItem), "reloadGunAnimation"));
            static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> c) => MoreShells(c);
        }
    }
}
