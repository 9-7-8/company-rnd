using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>0.20.7, the owner's design rule (2026-12-23): "no item made by crd should ever be used up to the point of being
    /// useless-- all items should either be reacharabale, or take ammo you buy from the store". Every limited-use piece of gear
    /// either recharges on the ship's charger, or reloads from an ammo item bought on the STORE (money buys gear). An empty item
    /// stays in your hand; it never disappears. Battery guns already recharge; the hammer, knife and shotgun never run out (the
    /// shotgun takes the game's shells, a store item already).
    /// Recharge: the item has no consumable part (a beacon, a scanner, a horn, a winch, a cloak's emitter, a music box).
    /// Ammo: something is really spent each use (a dose, a flare, a jar, a canister, a charge, a grenade's filling).</summary>
    internal static class Ammo
    {
        internal class Def { public string GearId, Name, Look; public int Price; public Color Tint; }

        /// <summary>Gear that reloads from a bought item: what it takes and what one costs (before the config's PriceMultiplier).
        /// About a quarter to a third of the gear's own list price, so keeping one is always cheaper than buying another.</summary>
        internal static readonly List<Def> Defs = new List<Def>
        {
            new Def { GearId = "stim", Name = "Stim Refill", Look = "TZP-Inhalant", Price = 10, Tint = new Color(0.5f, 1f, 0.45f) },
            new Def { GearId = "flare", Name = "Flare Cartridge", Look = "Ammo", Price = 5, Tint = new Color(1f, 0.35f, 0.25f) },
            new Def { GearId = "jar", Name = "Spare Specimen Jar", Look = "Jar of pickles", Price = 15, Tint = new Color(0.8f, 0.95f, 1f) },
            new Def { GearId = "sporebomb", Name = "Spore Canister", Look = "Ammo", Price = 20, Tint = new Color(0.65f, 0.55f, 0.35f) },
            new Def { GearId = "slimetrap", Name = "Slime Refill", Look = "Ammo", Price = 15, Tint = new Color(0.4f, 0.9f, 0.5f) },
            new Def { GearId = "stasis", Name = "Stasis Charge", Look = "Ammo", Price = 25, Tint = new Color(0.55f, 0.8f, 1f) },
            new Def { GearId = "frag", Name = "Frag Refill", Look = "Ammo", Price = 15, Tint = new Color(0.45f, 0.6f, 0.3f) },
            new Def { GearId = "mine", Name = "Mine Charge", Look = "Ammo", Price = 20, Tint = new Color(1f, 0.5f, 0.15f) },
        };

        /// <summary>Usable gear that charges on the ship's charger instead.</summary>
        internal static readonly HashSet<string> Recharging = new HashSet<string> { "recall", "relay", "lidar", "jammer", "scare", "hook", "cloak", "decoy" };

        public static Def For(string gearId) => Defs.FirstOrDefault(d => d.GearId == gearId);
        public static bool TakesAmmo(string gearId) => For(gearId) != null;
        public static bool Recharges(string gearId) => Recharging.Contains(gearId);

        static bool registered;
        /// <summary>After every other item of the mod, kits included: saves store ship items by their place in the item list.</summary>
        public static void Register()
        {
            if (registered) return;
            registered = true;
            foreach (var d in Defs)
            {
                var m = UsableItems.Make(null, d.Name, d.Look, null, d.Tint, scrap: false, rarity: 0, min: 0, max: 0, weight: 1.02f, ammoFor: d.GearId);
                m.Item.toolTips = new[] { $"Loads the {Catalog.Get(d.GearId)?.Name ?? d.GearId} when it's empty" };
            }
        }

        /// <summary>What one costs on the STORE now.</summary>
        public static int PriceOf(Def d) => Mathf.Max(1, Mathf.RoundToInt(d.Price * Rules.Current.Price));

        /// <summary>The first matching ammo in this player's slots, or -1.</summary>
        public static int SlotWith(PlayerControllerB p, string gearId)
        {
            if (p?.ItemSlots == null) return -1;
            for (int i = 0; i < p.ItemSlots.Length; i++)
                if (p.ItemSlots[i] is AmmoItem a && a.GearId == gearId && !a.deactivated) return i;
            return -1;
        }

        public static string EmptyText(string gearId)
        {
            var d = For(gearId);
            if (d != null) return $"Empty. Carry a {d.Name} (STORE, ${PriceOf(d)}) and use it again to reload.";
            return "Empty. Charge it at the ship's charger.";
        }

        /// <summary>The owner's game, using an empty item: reload it from a carried ammo item, if there is one.</summary>
        public static bool TryReload(PlayerControllerB p, GrabbableObject item, string gearId)
        {
            var d = For(gearId);
            int slot = d != null ? SlotWith(p, gearId) : -1;
            if (slot < 0) { Tips.About(Catalog.Get(gearId)?.Name, EmptyText(gearId)); return false; }
            Net.Send(new Request { Type = "reload", GearId = gearId, NetId = item.NetworkObjectId });
            p.DestroyItemInSlotAndSync(slot);
            Tips.About(Catalog.Get(gearId)?.Name, $"Loaded a {d.Name}.");
            TestLog.Log("AMMO", $"reload gear={gearId} slot={slot}");
            return true;
        }

        /// <summary>Host: a player recharged or reloaded this item. Gear gets its full uses back; a grenade is ready again.</summary>
        public static void OnHost(Request r)
        {
            var sm = NetworkManager.Singleton?.SpawnManager;
            if (sm == null || !sm.SpawnedObjects.TryGetValue(r.NetId, out var no)) return;
            var gi = no.GetComponent<GearItem>();
            if (gi != null)
            {
                if (r.Type == "recharge" ? !Recharges(gi.GearId) : !TakesAmmo(gi.GearId)) return;
                gi.UsesLeft = GearUse.UsesFor(gi.GearId, Store.S.Progress(gi.GearId).DurationLevel);
                Net.NoticeAllRaw(new Reply { Type = "uses", NetId = r.NetId, Slot = gi.UsesLeft });
                return;
            }
            var sg = no.GetComponent<StunGrenadeItem>();
            if (sg != null && r.Type == "reload" && Weapons.IsSpendable(sg)) Net.NoticeAllRaw(new Reply { Type = "rearm", NetId = r.NetId });
        }

        // ---------------- the ship's charger ----------------
        /// <summary>The charging player's game: a gear item that recharges gets its uses back (the host keeps the count). One
        /// that takes ammo says so instead (the charger still sparks: it has a battery bar).</summary>
        [HarmonyPatch(typeof(ItemCharger), nameof(ItemCharger.ChargeItem))]
        internal static class ChargerPatch
        {
            static void Prefix()
            {
                var held = GameNetworkManager.Instance?.localPlayerController?.currentlyHeldObjectServer as GearItem;
                var g = held != null ? Catalog.Get(held.GearId) : null;
                if (g == null || g.Battery > 0) return; // battery guns charge their real battery, as before
                if (Recharges(g.Id)) { Net.Send(new Request { Type = "recharge", GearId = g.Id, NetId = held.NetworkObjectId }); Tips.About(g.Name, "Charged."); }
                else if (TakesAmmo(g.Id)) Tips.About(g.Name, $"This takes a {For(g.Id).Name}, not a charge.");
            }
        }
    }

    /// <summary>An ammo item bought on the STORE: carried in a slot, used up when it loads its gear.</summary>
    internal class AmmoItem : PhysicsProp
    {
        public string GearId;
    }
}
