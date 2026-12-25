using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>
    /// Weapons research (her words: "research every single weapon in the game and unlock them to be able to purchase
    /// infinite amounts of them through the company R&amp;D mod. So base game, that means I think just the shotgun, the shells,
    /// and the knife", and the Friends Pack's weapon mods when installed). Each weapon is a research project; once researched,
    /// CRD STORE sells it with no limit.
    ///
    /// Prices (her answer: "Use the shovel and the price of the buyable shotgun, calculate the credits per damage for
    /// weapons. Then, use that to price out the rest of the weapons based on their damage and attack speed"):
    /// a weapon's worth is its damage per second (damage per hit / seconds per attack). The shovel (1 damage every 0.78 s,
    /// $30) and Buyable Shotgun Plus's shotgun (5 damage every 0.35 s, $666) give two points; the price is the curve through
    /// both, price = a x dps^k (the credits per damage rise with how fast it does it; a straight line can't pass through
    /// both). Things used up (shells, grenades) cost the shells' credits per damage ($20 for 5) times their damage.
    /// Claude's reading, recorded in HISTORY 5he.
    /// </summary>
    internal static class WeaponResearch
    {
        internal class Weapon
        {
            public string Id, Name, Effect;
            public string[] ItemNames;         // the in-game item names it can have (the first one found is used)
            public float Damage, Seconds;      // per hit, and seconds between hits (0 = used up: priced per use)
            public string[] Items = new string[0], Tags = new string[0];
            public string Requires, From;      // From: the mod it comes from (null = the game)
        }

        internal const float ShovelDamage = 1f, ShovelSeconds = 0.78f, ShotgunDamage = 5f, ShotgunSeconds = 0.35f;
        internal static int ShovelPrice = 30, ShotgunPrice = 666, ShellPrice = 20;

        /// <summary>The game's weapons, and the Friends Pack's weapon mods' (only once their items exist).</summary>
        internal static readonly List<Weapon> All = new List<Weapon>
        {
            new Weapon { Id = "knife", Name = "Company Knife", ItemNames = new[] { "Kitchen knife" }, Damage = 1f, Seconds = 0.43f,
                Effect = "The game's kitchen knife (the one the Butler drops): quick stabs.", Items = new[] { "Kitchen knife", "Cookie pan" }, Tags = new[] { "blade" } },
            new Weapon { Id = "shells", Name = "Shotgun Shells", ItemNames = new[] { "Ammo", "Shotgun shell" }, Damage = ShotgunDamage, Seconds = 0f, Requires = "shotgun",
                Effect = "Shells for the shotgun, one per purchase.", Items = new[] { "Ammo" }, Tags = new[] { "explosive" } },
            // WiseWeapons (DuskWise; no DLL of its own, so it's found by its items)
            new Weapon { Id = "crowbar", Name = "Crowbar", ItemNames = new[] { "Crowbar" }, Damage = 1f, Seconds = 0.78f, From = "WiseWeapons",
                Effect = "WiseWeapons' crowbar: hits like a shovel.", Tags = new[] { "metal" } },
            new Weapon { Id = "metalpipe", Name = "Metal Pipe", ItemNames = new[] { "Metal Pipe" }, Damage = 1f, Seconds = 0.78f, From = "WiseWeapons",
                Effect = "WiseWeapons' metal pipe: hits like a shovel.", Tags = new[] { "metal" } },
            new Weapon { Id = "woodenaxe", Name = "Wooden Axe", ItemNames = new[] { "Wooden Axe" }, Damage = 1f, Seconds = 0.78f, From = "WiseWeapons",
                Effect = "WiseWeapons' wooden axe: hits like a shovel.", Tags = new[] { "metal" } },
            new Weapon { Id = "handgrenade", Name = "Hand Grenade", ItemNames = new[] { "Hand grenade" }, Damage = 6f, Seconds = 0f, From = "WiseWeapons",
                Effect = "WiseWeapons' hand grenade: 6 damage to every enemy within 3 m.", Tags = new[] { "explosive" } },
            // SCPWeapons (ProjectSCP)
            new Weapon { Id = "chefsknife", Name = "Chef's Knife", ItemNames = new[] { "Chef's Knife", "Chefs Knife", "Frozen Knife" }, Damage = 1f, Seconds = 0.43f, From = "SCPWeapons",
                Effect = "SCPWeapons' chef's knife: stabs like the kitchen knife, and charges up to freeze everything nearby.", Tags = new[] { "blade" } },
            new Weapon { Id = "katana", Name = "Invincible Katana", ItemNames = new[] { "Invincible Katana" }, Damage = 0.1f, Seconds = 0.78f, From = "SCPWeapons",
                Effect = "SCPWeapons' katana: rarely hurts (1 hit in 10), but blocks most hits on you.", Tags = new[] { "blade" } },
            // SCPequipment (ProjectSCP; setting [Other mods] SCPequipmentJailbird): 3 damage and a 4.5 s stun on a
            // charged hit (its swing takes 0.35 + 0.15 + 0.13 + 0.3 s), then 1 damage a hit until it's recharged.
            new Weapon { Id = "jailbird", Name = "Jailbird", ItemNames = new[] { "Jailbird" }, Damage = 3f, Seconds = 0.93f, From = "SCPequipment",
                Effect = "SCPequipment's Jailbird: a charged hit does 3 damage and stuns for 4.5 s; recharge it after each hit.", Tags = new[] { "metal" } },
        };

        /// <summary>The curve through the two calibration points: price = a x dps^k.</summary>
        internal static void Curve(out float a, out float k)
        {
            float d1 = ShovelDamage / ShovelSeconds, d2 = ShotgunDamage / ShotgunSeconds;
            k = Mathf.Log((float)ShotgunPrice / ShovelPrice) / Mathf.Log(d2 / d1);
            a = ShovelPrice / Mathf.Pow(d1, k);
        }

        /// <summary>What one costs in CRD STORE before Company R&amp;D's own price multiplier, at least $5.</summary>
        internal static int PriceOf(float damage, float seconds)
        {
            if (seconds <= 0f) return Mathf.Max(5, Mathf.RoundToInt(damage * ShellPrice / ShotgunDamage));
            Curve(out var a, out var k);
            return Mathf.Max(5, Mathf.RoundToInt(a * Mathf.Pow(damage / seconds, k)));
        }

        /// <summary>Buyable Shotgun Plus's own prices, if its settings file is there (else its defaults, $666 and $20).</summary>
        internal static void ReadCalibration()
        {
            try
            {
                var file = Path.Combine(BepInEx.Paths.ConfigPath, "Entity378.BuyableShotgunPlus.cfg");
                if (!File.Exists(file)) return;
                foreach (var line in File.ReadAllLines(file))
                {
                    var parts = line.Split('=');
                    if (parts.Length != 2 || !int.TryParse(parts[1].Trim(), out int v) || v <= 0) continue;
                    if (parts[0].Trim() == "ShotgunPrice") ShotgunPrice = v;
                    else if (parts[0].Trim() == "ShotgunShellPrice") ShellPrice = v;
                }
            }
            catch (Exception e) { Plugin.Log.LogWarning($"Couldn't read Buyable Shotgun Plus's prices, so weapons use $666 and $20: {e.Message}"); }
        }

        /// <summary>One of the game's weapons, for the catalog (the shotgun has its own entry there).</summary>
        internal static GearDef VanillaDef(string id) => Def(All.First(w => w.Id == id), null);

        static GearDef Def(Weapon w, string item) => new GearDef
        {
            Id = w.Id,
            Name = w.Name,
            Effect = w.Effect,
            Items = w.Items,
            Tags = w.Tags,
            Requires = w.Requires,
            BasePrice = PriceOf(w.Damage, w.Seconds),
            MaxEffect = 1,
            SpawnItem = item ?? w.ItemNames[0],
            DescribeLevel = l => w.Seconds > 0f ? $"{w.Damage:0.#} damage every {w.Seconds:0.##} s" : $"{w.Damage:0.#} damage, used up",
        };

        static bool added;

        /// <summary>Once the game's item list is complete: the weapon mods' weapons whose items are there, and the right item
        /// name for each of the game's own.</summary>
        internal static void AddModded()
        {
            if (added || StartOfRound.Instance?.allItemsList?.itemsList == null) return;
            added = true;
            ReadCalibration();
            var shotgun = Catalog.Get("shotgun");
            if (shotgun != null) shotgun.BasePrice = PriceOf(ShotgunDamage, ShotgunSeconds);
            foreach (var w in All) { var g = Catalog.Get(w.Id); if (g != null) g.BasePrice = PriceOf(w.Damage, w.Seconds); }
            var names = new HashSet<string>(StartOfRound.Instance.allItemsList.itemsList.Where(i => i != null).Select(i => i.itemName));
            foreach (var w in All)
            {
                var item = w.ItemNames.FirstOrDefault(names.Contains);
                var have = Catalog.Get(w.Id);
                if (w.From == null)
                {
                    if (have != null && item != null) have.SpawnItem = item;
                    else if (have != null) Plugin.Log.LogWarning($"{w.Name}: the game has no item called {string.Join(" or ", w.ItemNames)}, so it can't be made or bought");
                    continue;
                }
                if (item == null || have != null) continue;
                Catalog.Gear.Add(Def(w, item));
                OtherMods.Foreign.Add(w.Id);
                Plugin.Log.LogInfo($"{w.From} is installed: added {w.Name} to the research (${PriceOf(w.Damage, w.Seconds)} each once researched)");
            }
            OtherMods.AddModded(names);
            ScrapMatch.Reset();
        }

        /// <summary>Low priority, so it runs after other mods have added their weapons to the game's item list in their
        /// own Start postfixes.</summary>
        [HarmonyPatch(typeof(StartOfRound), "Start")]
        internal static class AddPatch
        {
            [HarmonyPriority(Priority.Low)]
            static void Postfix() { AddModded(); OtherMods.TakeOffGameStore(); }
        }
    }
}
