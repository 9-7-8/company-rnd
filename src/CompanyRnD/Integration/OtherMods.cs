using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Company R&amp;D support for other creators' mods in the pack (her answer: "All five,
    /// but make sure they can be controlled through a config so anyone can turn them off later"). Each one has its own on/off
    /// setting in [Other mods], on by default; it only does anything when that mod is installed. The host's setting applies
    /// to everyone (it rides in the rule set as turned-off gear).
    /// - SCPequipment's Jailbird: a weapon research project (WeaponResearch.All).
    /// - Reserved Item Slots: a Utility belt project per slot (ReservedSlots.cs).
    /// - Elite Flashlight: a CRD STORE item that needs the Pro-flashlight upgrade first; while it's on, the game's store
    ///   stops selling it (LethalLib's own RemoveShopItem).</summary>
    internal static class OtherMods
    {
        internal class Link
        {
            public string Key, GearId, Mod, Description;
            public ConfigEntry<bool> On;
        }

        internal const string Section = "Other mods";
        internal const string EliteId = "eliteflashlight", EliteItem = "Elite-flashlight";

        internal static readonly List<Link> Links = new List<Link>
        {
            new Link { Key = "SCPequipmentJailbird", GearId = "jailbird", Mod = "SCPequipment",
                Description = "SCPequipment's Jailbird is a weapon research project; once researched, CRD STORE sells it. If off, it can't be researched or bought through Company R&D (the game's store still sells it). The host's setting applies to everyone." },
            new Link { Key = "EliteFlashlight", GearId = EliteId, Mod = "Elite Flashlight",
                Description = "The Elite-flashlight is researched (after the Pro-flashlight upgrade) and then sold in CRD STORE, and the game's store stops selling it. If off, the game's store sells it as normal. A change counts from the next lobby. The host's setting applies to everyone." },
            new Link { Key = "SafeModdedTraps", Mod = "Surfaced, Bozoros, PSCP106",
                Description = "Other mods' traps get a Safe research project each, like Safe Landmines: Surfaced's Big Bertha and Old Seamine, Bozoros's banana peels and gullible writing, and SCP-106's corrosion traps (each only when its mod is installed). Once researched, that trap leaves players alone and works on monsters. If off, those traps stay as their mod made them. The host's setting applies to everyone." },
            new Link { Key = "ReservedItemSlots", Mod = "Reserved Item Slots",
                Description = "Each reserved item slot (flashlight, walkie, weapon...) is a Utility belt research project for the whole crew, and the terminal's RESERVED page no longer sells them. If off, Reserved Item Slot Core's own settings decide (free from the start, or bought in the terminal). A change counts from the next lobby. The host's setting applies to everyone." },
        };

        /// <summary>Projects that aren't Company R&amp;D's own: added through the API, or for another mod here. They have no
        /// per-item settings of their own (they come after the settings file is read).</summary>
        internal static readonly HashSet<string> Foreign = new HashSet<string>();

        internal static void Bind(ConfigFile c)
        {
            foreach (var l in Links) l.On = c.Bind(Section, l.Key, true, l.Description);
        }

        /// <summary>The gear ids turned off in [Other mods], for the rule set.</summary>
        internal static IEnumerable<string> OffGear => Links.Where(l => l.On != null && !l.On.Value)
            .SelectMany(l => l.GearId != null ? new[] { l.GearId } : l.Key == "ReservedItemSlots" ? ReservedSlots.Ids : l.Key == "SafeModdedTraps" ? SafeTraps.ModdedIds : Enumerable.Empty<string>()).ToList();

        /// <summary>Once the game's item list is complete (with the weapons): the Elite-flashlight project, if that mod's item exists.</summary>
        internal static void AddModded(HashSet<string> names)
        {
            if (names.Contains(EliteItem) && Catalog.Get(EliteId) == null)
            {
                var item = StartOfRound.Instance.allItemsList.itemsList.First(i => i != null && i.itemName == EliteItem);
                Foreign.Add(EliteId);
                Catalog.Gear.Add(new GearDef
                {
                    Id = EliteId,
                    Name = "Elite Flashlight",
                    SpawnItem = EliteItem,
                    BasePrice = Mathf.Max(5, item.creditsWorth),
                    MaxEffect = 1,
                    Requires = "v_proflashlight",
                    Tags = new[] { "lighting" },
                    Effect = "Elite Flashlight's flashlight: brighter and longer-lasting than the Pro-flashlight.",
                });
                Plugin.Log.LogInfo($"Elite Flashlight is installed: added the Elite Flashlight to the research (${item.creditsWorth} each once researched, after the Pro-flashlight upgrade)");
            }
            ReservedSlots.AddModded();
            SafeTraps.Modded.Add(harmony);
            Rules.LocalChanged(); // projects added now can be in the host's turned-off list
            TakeOffGameStore();
        }

        static readonly HarmonyLib.Harmony harmony = new HarmonyLib.Harmony(Plugin.Guid + ".othermods");

        static Terminal removedOn;   // the terminal it was taken off (a new lobby has a new one)

        /// <summary>While the Elite Flashlight project is on, the game's store doesn't sell the Elite-flashlight. LethalLib
        /// registered it, so LethalLib takes it off (its RemoveShopItem drops the BUY and INFO words; the store page skips
        /// items it marks removed). LethalLib puts it back each time a lobby's terminal starts, so this runs at every lobby start
        /// (and again when the host's rules arrive); a change to the setting counts from the next lobby.</summary>
        internal static void TakeOffGameStore()
        {
            var term = UnityEngine.Object.FindObjectOfType<Terminal>();
            if (term == null || term == removedOn || Catalog.Get(EliteId) == null || !Rules.On(EliteId) || StartOfRound.Instance == null) return;
            try
            {
                var items = LethalLib().GetType("LethalLib.Modules.Items");
                var remove = items?.GetMethod("RemoveShopItem", new[] { typeof(Item) });
                var item = StartOfRound.Instance.allItemsList.itemsList.FirstOrDefault(i => i != null && i.itemName == EliteItem);
                if (remove == null || item == null) { Plugin.Log.LogWarning("Couldn't take the Elite-flashlight off the game's store: LethalLib's RemoveShopItem wasn't found"); removedOn = term; return; }
                remove.Invoke(null, new object[] { item });
                removedOn = term;
                Plugin.Log.LogInfo("Elite-flashlight taken off the game's store: research it with Company R&D instead");
            }
            catch (Exception e) { removedOn = term; Plugin.Log.LogWarning($"Couldn't take the Elite-flashlight off the game's store: {e.GetBaseException().Message}"); }
        }

        static System.Reflection.Assembly LethalLib() =>
            AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.GetName().Name == "LethalLib");
    }
}
