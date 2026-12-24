using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using LethalLib.Modules;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>A piece of usable gear. LMB uses it; it has a number of uses that's kept when the game saves. 0.20.7: at 0 it
    /// stays, and recharges on the ship's charger or reloads from store ammo (Ammo.cs).</summary>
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
            insertedBattery.charge = UsesLeft == 0 ? 0f : left > 0f ? Mathf.Clamp01(1f - left / cooldownLength) : 1f; // 0.20.7: empty shows empty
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
                tips = tips.Concat(new[] { left == int.MaxValue ? "Uses left : unlimited" : left == 0 ? (Ammo.TakesAmmo(GearId) ? $"Empty : load a {Ammo.For(GearId).Name}" : "Empty : ship's charger") : $"Uses left : {left}" }).ToArray();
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
}
