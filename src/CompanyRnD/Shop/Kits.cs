using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Passive gear isn't something you carry, so a bought one came as a kit: pick it up and use it (LMB) to turn
    /// the effect on for yourself. Since 2026-12-05 researched passive upgrades are permanent for the whole crew and kits
    /// are no longer sold or made; the kit items stay registered (saves store items by their place in the item list), and
    /// a kit left over in an old save just says the crew already has it.</summary>
    internal static class Kits
    {
        public static string NameFor(GearDef g) => g.Name + " kit";
        public static IEnumerable<GearDef> Passive => Catalog.Gear.Where(Catalog.IsPassive);

        static bool registered;
        /// <summary>After everything else the mod adds, weapons included: saves store items by their place in the list.</summary>
        public static void Register()
        {
            if (registered) return;
            registered = true;
            foreach (var g in Passive)
                UsableItems.Make(null, NameFor(g), "Gift", "GearKit", Color.white, scrap: false, rarity: 0, min: 0, max: 0, weight: 1.02f, kitFor: g.Id,
                    turn: new Vector3(-87f, 180f, 12f)).Hold = "Jar of pickles"; // a Gift is held in both hands, away from you
        }

        /// <summary>Host: turn the kit's effect on, then have the player's game remove the kit.</summary>
        public static bool OnHost(Request r, ulong sender)
        {
            if (string.IsNullOrEmpty(r.Player) || !ulong.TryParse(r.Name, out var id)
                || !NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(id, out var no)) return false;
            var kit = no.GetComponent<KitItem>();
            var g = kit != null ? Catalog.Get(kit.GearId) : null;
            if (g == null || kit.Used || !Rules.On(g.Id) || !Research.WouldImprove(r.Player, g)) return false;
            kit.Used = true; // the kit takes a moment to disappear: it can't be used twice
            Research.GiveEffect(r.Player, g, Store.S.Progress(g.Id));
            Net.ReplyTo(sender, new Reply { Type = "consume", Slot = r.Slot, Item = kit.itemProperties.itemName, NetId = id });
            TestLog.Log("KIT", $"used gear={g.Id}");
            return true;
        }
    }

    internal class KitItem : PhysicsProp
    {
        public string GearId;
        public bool Used; // host only

        public override void ItemActivate(bool used, bool buttonDown = true)
        {
            base.ItemActivate(used, buttonDown);
            if (!buttonDown || playerHeldBy == null || !IsOwner) return;
            var g = Catalog.Get(GearId);
            if (g == null) return;
            var key = Effects.PlayerKey(playerHeldBy);
            string no = !Rules.On(GearId) ? "The host has turned this item off."
                : Effects.ResearchedLevel(GearId) > 0 ? "Researched upgrades are permanent for the whole crew now. You don't need the kit."
                : !Research.WouldImprove(key, g) ? "You already have this, and it's at least as good. Keep the kit for later." : null;
            if (no != null) { HUDManager.Instance?.DisplayTip(g.Name, no, false, false, ""); return; }
            Net.Send(new Request { Type = "usekit", Name = NetworkObjectId.ToString(), Player = key, Slot = playerHeldBy.currentItemSlot });
        }
    }
}
