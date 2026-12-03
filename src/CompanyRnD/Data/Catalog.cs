using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>One piece of researchable gear.</summary>
    internal class GearDef
    {
        public string Id, Name, Effect;
        public string[] Items = new string[0];   // exact item names that feed it
        public string[] Tags = new string[0];    // any item with one of these tags feeds it
        public int BasePrice;
        public int MaxEffect = 0;                // 0 = no cap
        public Func<float, string> DescribeLevel;  // text for an effect level (a fraction if the config changes how much levels give)
        public string Look;                      // usable gear: the vanilla item whose model it borrows (null = passive effect)
        public UnityEngine.Color Tint = UnityEngine.Color.white;
        public float Battery;                    // battery guns: share of a full charge one shot uses (0 = not a battery gun)
        public string SpawnItem;                 // gear that is a ready-made item (vanilla or a copy): its item name
        public string SpawnExtra; public int SpawnExtraCount; // and something that comes with it (shells)
        public string Vanilla;                   // an upgrade path for this vanilla item (by item name): no unlock, upgrades every copy
        public string[] VTracks;                 // which tracks that vanilla item has
        public string Requires;                  // another gear that has to be unlocked before this one can be researched
        public float Cooldown = 10f;             // usable gear: seconds between uses at cooldown level 0
        public string Model;
        public string Hold;                      // held like this vanilla item instead of Look
        public UnityEngine.Vector3 ModelTurn;    // how our own model is turned in the item, in degrees ("crd turn x y z" finds it)
        public string ModelFrom;
        public string ModelPart;                 // a second prop that sits on the model as a separate moving part (the grapple's claw)                 // "Turret": copy the map turret's gun (no legs) as the model; Look still sets how it's held                     // usable gear: our own prop model (Props/<Model>), used instead of the borrowed look when present
    }

    internal static class Catalog
    {
        /// <summary>Upgrades for a vanilla item: researched from the item itself, from its own scrap, or from any scrap with its tag.</summary>
        static GearDef V(string id, string item, string tag, string[] scrap, string[] tracks, string effect, Func<float, string> describe) => new GearDef
        {
            Id = id, Name = item + " upgrades", Vanilla = item, VTracks = tracks, Items = new[] { item }.Concat(scrap).ToArray(), Tags = new[] { tag }, Effect = effect, BasePrice = 0,
            MaxEffect = 0, DescribeLevel = describe ?? (l => effect),
        };

        /// <summary>Gear that's turned on (Rules). Gear itself always lists everything.</summary>
        public static IEnumerable<GearDef> Active => Gear.Where(g => Rules.On(g.Id));

        /// <summary>Which research tracks a piece of gear can have (TECH-TREE "Gear tracks"), whatever the config says.</summary>
        public static string[] AllTracks(GearDef g)
        {
            if (g.Id == "robot") return new[] { "repair" };
            if (g.Vanilla != null) return g.VTracks;
            if (g.Battery > 0) return new[] { "effect", "cooldown" };          // damage, battery per shot
            if (g.SpawnItem != null) return new[] { "effect", "yield" };
            if (g.Look != null) return new[] { "effect", "duration", "yield", "cooldown" };
            return new[] { "effect", "duration" };
        }
        /// <summary>Does it have this track, and is it on? (The config can turn gear, or one of its tracks, off.)</summary>
        public static bool Has(GearDef g, string track) => System.Array.IndexOf(AllTracks(g), track) >= 0 && Rules.On(g.Id) && Rules.Gain(g.Id, track) > 0f;

        /// <summary>One line on what a piece of gear does at its current levels.</summary>
        public static string Summary(GearDef g, GearProgress p)
        {
            var d = g.DescribeLevel != null ? g.DescribeLevel(Rules.Effect(g.Id, p.EffectLevel)) : g.Effect;
            if (g.Vanilla != null)
            {
                var parts = new List<string>();
                if (Has(g, "effect")) parts.Add(d);
                if (Has(g, "duration")) parts.Add(g.Id == "v_shotgun" ? $"holds {VanillaUpgrades.Shells(p.DurationLevel)} shells" : $"lasts {VanillaUpgrades.Lasts(g, p.DurationLevel):0.#}x as long");
                if (Has(g, "cooldown")) parts.Add($"{Math.Round(100 * (1 - VanillaUpgrades.TimeShare(g, p.CooldownLevel)))}% faster");
                return string.Join(", ", parts);
            }
            if (g.Battery > 0) return $"{d}, {Weapons.Shots(g, p.CooldownLevel)} shots per charge";
            if (g.SpawnItem != null) return Research.AtATime(g, p) > 1 ? $"{d}, {Research.AtATime(g, p)} at a time" : d;
            if (g.Look != null) return $"{d}, {Research.UsesName(g.Id, p.DurationLevel)}, {Research.AtATime(g, p)} at a time, {Research.CooldownFor(g, p.CooldownLevel):0.#} s recharge";
            return $"{d}, lasts {Research.DurationName(g, p.DurationLevel)}" + (Rules.IsGlobal(g.Id) ? ", works for the whole crew" : "");
        }

        // Version 1 gear: two passive effects bought at the bench, applied to the buyer.
        public static readonly List<GearDef> Gear = new List<GearDef>
        {
            // not gear: repairing a broken robot found as scrap gives you another research robot
            new GearDef {
                Id = "robot", Name = "Robot repair", Effect = "Repairs it into a new research robot, in its colour.",
                Items = new[] { BrokenRobotItem.ItemName }, BasePrice = 0, DescribeLevel = l => "" },
            new GearDef {
                Id = "featherfall", Name = "Featherfall", Effect = "Less fall damage.",
                Items = new[] { "Hairdryer", UsableItems.ThrusterName }, Tags = new[] { "air" }, BasePrice = 40, MaxEffect = 5,
                DescribeLevel = l => l >= 5 ? "no fall damage" : $"{Math.Round(100 * (1 - Effects.FeatherfallMult(l)))}% less fall damage" },
            new GearDef {
                Id = "plating", Name = "Plating", Effect = "Less damage taken.",
                Items = new[] { "Metal sheet", "Stop sign", "Yield sign" }, Tags = new[] { "metal" }, BasePrice = 60,
                DescribeLevel = l => $"{Math.Round(100 * (1 - Effects.PlatingMult(l)))}% less damage" },
            new GearDef {
                Id = "hushed", Name = "Hushed Steps", Effect = "Enemies hear you from less far away.",
                Items = new[] { "Whoopie cushion", "Toilet paper", "Earth Leviathan tissue sample", "Forest Keeper tissue sample", "Old Bird tissue sample", "Eyeless dog tissue sample" }, Tags = new[] { "soft" }, BasePrice = 50, MaxEffect = 0,
                DescribeLevel = l => $"heard {Math.Round(100 * (1 - GearEffects.HushedMult(l)))}% less far" },
            new GearDef {
                Id = "lowprofile", Name = "Low Profile", Effect = "Enemies see you from less far away.",
                Items = new[] { "Comedy", "Tragedy", "Earth Leviathan tissue sample", "Forest Keeper tissue sample", "Old Bird tissue sample", "Eyeless dog tissue sample" }, Tags = new[] { "disguise" }, BasePrice = 70, MaxEffect = 0,
                DescribeLevel = l => $"seen {Math.Round(100 * (1 - GearEffects.LowProfileMult(l)))}% less far" },
            new GearDef {
                Id = "headlamp", Name = "Headlamp", Effect = "A hands-free light that's always on.",
                Items = new[] { "Fancy lamp" }, Tags = new[] { "light" }, BasePrice = 35, MaxEffect = 0,
                DescribeLevel = l => $"{14 + 5 * l:0.#} m beam" },
            new GearDef {
                Id = "wayfinder", Name = "Wayfinder", Effect = "A compass bar at the top of the screen pointing to the exits.",
                Items = new[] { "Steering wheel" }, Tags = new[] { "navigation" }, BasePrice = 45, MaxEffect = 3,
                DescribeLevel = l => l < 2 ? "main entrance" : l < 3 ? "main entrance and fire exits" : "all exits, with distances" },
            new GearDef {
                Id = "fogvision", Name = "Fog Vision", Effect = "See further in fog.",
                Items = new[] { "Magnifying glass" }, Tags = new[] { "optics" }, BasePrice = 40, MaxEffect = 0,
                DescribeLevel = l => $"fog {GearEffects.FogMult(l):0.#}x thinner" },
            // ---- usable gear (carried, LMB to use); borrowed vanilla models, recoloured, until real ones exist ----
            new GearDef {
                Id = "recall", Name = "Recall Beacon", Effect = "Teleports you back to the ship.",
                Items = new[] { UsableItems.CoreName }, BasePrice = 70, MaxEffect = 2, Look = "Remote", Model = "RecallBeacon", Tint = new UnityEngine.Color(0.4f, 0.9f, 1f),
                DescribeLevel = l => l >= 2 ? "keeps what you carry" : "you drop what you carry" },
            new GearDef {
                Id = "relay", Name = "Relay Beacon", Effect = "Use once to mark a spot; use again to teleport back to it.",
                Items = new[] { UsableItems.CoreName }, Requires = "recall", BasePrice = 90, MaxEffect = 2, Cooldown = 20f,
                Look = "Remote", Model = "RelayBeacon", Tint = new UnityEngine.Color(0.6f, 0.5f, 1f),
                DescribeLevel = l => l >= 2 ? "keeps what you carry" : "you drop what you carry" },
            new GearDef {
                Id = "lidar", Name = "LIDAR Pulse", Effect = "Briefly outlines the walls and rooms around you with glowing dots.",
                Items = new[] { "Laser pointer" }, Tags = new[] { "optics" }, BasePrice = 40, Cooldown = 15f,
                Look = "Laser pointer", Model = "LidarDevice", Tint = new UnityEngine.Color(0.4f, 1f, 0.9f),
                DescribeLevel = l => $"{Lidar.Range(l):0} m, shows {Lidar.Seconds(l):0} s" },
            new GearDef {
                Id = "jammer", Name = "Trap Jammer", Effect = "Shuts off nearby turrets and mines for a while.",
                Items = new[] { "Remote" }, Tags = new[] { "electronic" }, BasePrice = 60, Look = "Laser pointer", Model = "TrapJammer", Tint = new UnityEngine.Color(1f, 0.85f, 0.2f),
                DescribeLevel = l => $"{12 + 4 * l:0.#} m, {6 + 3 * l:0.#} s" },
            new GearDef {
                Id = "scare", Name = "Scare Horn", Effect = "A blast that stuns nearby enemies for a moment.",
                Items = new[] { "Airhorn", "Clown horn" }, Tags = new[] { "noisy" }, BasePrice = 45, Look = "Airhorn", Model = "ScareHorn", ModelTurn = new UnityEngine.Vector3(3f, -99f, -90f), Tint = UnityEngine.Color.white,
                DescribeLevel = l => $"{10 + 3 * l:0.#} m, {1.5f + 0.75f * l:0.#} s stun" },
            new GearDef {
                Id = "stim", Name = "Stim Shot", Effect = "Full stamina and a burst of speed.",
                Items = new[] { "Flask", "Chemical jug" }, Tags = new[] { "chemical" }, BasePrice = 30, Look = "TZP-Inhalant", Model = "StimShot", Tint = new UnityEngine.Color(0.5f, 1f, 0.45f),
                DescribeLevel = l => $"+{15 * l:0.#}% speed for {6 + 2 * l:0.#} s" },
            new GearDef {
                Id = "flare", Name = "Flare Pack", Effect = "Drops a bright flare that burns for a while.",
                Items = new[] { "Old phone" }, Tags = new[] { "light" }, BasePrice = 20, Look = "Old phone", Model = "FlarePack", Tint = UnityEngine.Color.white,
                DescribeLevel = l => $"burns {60 + 30 * l:0} s" },
            // ---- upgrade paths for vanilla gear (the user, 2026-11-27): research the item itself, or scrap like it (2026-11-28) ----
            V("v_shovel", "Shovel", "digging", new[] { "Dust pan", "Garbage lid", "Stop sign", "Yield sign" }, new[] { "effect", "cooldown" }, "Hits harder; swings come round faster.", l => $"hits {Rules.Whole(l)}x as hard"),
            V("v_knife", "Kitchen knife", "blade", new[] { "Teeth", "Egg beater", "Cookie pan", "Bone" }, new[] { "effect", "cooldown" }, "Hits harder; stabs come faster.", l => $"+{Rules.Whole(l) - 1} damage a hit"),
            V("v_flashlight", "Flashlight", "lighting", new[] { "Fancy lamp" }, new[] { "effect", "duration" }, "Brighter and further; the battery lasts longer.", l => $"{100 + 25 * (l - 1):0.#}% light"),
            V("v_proflashlight", "Pro-flashlight", "lighting", new[] { "Laser pointer", "Magnifying glass" }, new[] { "effect", "duration" }, "Brighter and further; the battery lasts longer.", l => $"{100 + 25 * (l - 1):0.#}% light"),
            V("v_walkie", "Walkie-talkie", "speech", new[] { "Old phone", "Ear", "Tongue" }, new[] { "effect", "duration" }, "Picks up voices from further away; the battery lasts longer.", l => $"{100 + 25 * (l - 1):0.#}% pickup range"),
            V("v_boombox", "Boombox", "music", new[] { "Bell", "Airhorn", "Clown horn", "Cash register", "Zed Dog" }, new[] { "duration" }, "The battery lasts longer.", null),
            V("v_jetpack", "Jetpack", "engine", new[] { "V-type engine", "Hairdryer", "Toy train", UsableItems.ThrusterName }, new[] { "effect", "duration" }, "More thrust; the fuel lasts longer.", l => $"{100 + 25 * (l - 1):0.#}% thrust"),
            V("v_ladder", "Extension ladder", "climbing", new[] { "Large axle", "Metal sheet", "Knee", "Foot" }, new[] { "duration" }, "Stays up longer.", null),
            V("v_lockpicker", "Lockpicker", "lock", new[] { "Toy cube", "Gift", "Hand", "Big bolt" }, new[] { "cooldown" }, "Picks locks faster.", null),
            V("v_tzp", "TZP-Inhalant", "medicine", new[] { "Pill bottle", "Perfume bottle", "Candy", "Red soda", "Heart" }, new[] { "duration" }, "Each can lasts longer.", null),
            V("v_radar", "Radar-booster", "signal", new[] { "Clock", "Control pad", "Remote", "Magic 7 ball", "Steering wheel" }, new[] { "cooldown" }, "Its flash recharges faster.", null),
            V("v_spray", "Spray paint", "paint", new[] { "Painting", "Brush", "Toothpaste" }, new[] { "duration" }, "Each can holds more paint.", null),
            V("v_weed", "Weed killer", "garden", new[] { "Bottles", "Chemical jug", "Mug", "Plastic cup", "Tea kettle" }, new[] { "duration" }, "Each bottle holds more.", null),
            V("v_stun", "Stun grenade", "thrown", new[] { "Homemade flashbang", "Soccer ball", "Easter egg", "Egg" }, new[] { "effect" }, "Stuns every enemy around it, further away and for longer.",
                l => l <= 1 ? "vanilla stun" : $"stuns everything within {VanillaUpgrades.StunRadius(l):0} m for {VanillaUpgrades.StunSeconds(l):0.#} s"),
            V("v_zap", "Zap gun", "precious", new[] { "Hive", "Gold bar", "Golden cup", "Ring", "Toy robot" }, new[] { "effect", "duration" }, "Locks on and stuns faster; the battery lasts longer.", l => $"locks on {100 + 25 * (l - 1):0.#}% as fast"),
            V("v_shotgun", "Shotgun", "gun", new[] { "Homemade flashbang", "Ribcage" }, new[] { "effect", "duration", "cooldown" }, "More damage a shot; holds more shells; reloads faster.", l => $"+{Rules.Whole(l) - 1} damage a shot"),
            // ---- weapons ----
            new GearDef {
                Id = "hammer", Name = Weapons.HammerName, Effect = "A slower, heavier shovel that also breaks locked doors open.",
                Items = new[] { "Large axle", "Big bolt" }, Tags = new[] { "metal" }, BasePrice = 80, MaxEffect = 1, SpawnItem = Weapons.HammerName,
                DescribeLevel = l => "hits twice as hard as a shovel, breaks locks" },
            new GearDef {
                Id = "mine", Name = Weapons.MineName, Effect = "Pull the pin and throw it like a stun grenade; it arms as a landmine where it lands. Enemies set it off too.",
                Items = new[] { "Easter egg", TrapItems.MineName }, Tags = new[] { "explosive" }, BasePrice = 50, MaxEffect = 1, SpawnItem = Weapons.MineName,
                DescribeLevel = l => "a thrown landmine anyone or anything can trigger" },
            new GearDef {
                Id = "frag", Name = Weapons.FragName, Effect = "A grenade that explodes instead of flashing.",
                Items = new[] { "Easter egg" }, Tags = new[] { "explosive" }, Requires = "mine", BasePrice = 40, MaxEffect = 0, SpawnItem = Weapons.FragName,
                DescribeLevel = l => $"kills within {2 + 0.5f * l:0.#} m, hurts within {5 + l:0.#} m" },
            new GearDef {
                Id = "shotgun", Name = "Company Shotgun", Effect = "A shotgun from the Company, with shells.",
                Items = new[] { "Shotgun", "Ammo" }, BasePrice = 250, MaxEffect = 1, SpawnItem = "Shotgun", SpawnExtra = "Ammo", SpawnExtraCount = 2,
                DescribeLevel = l => "a shotgun and two shells" },
            new GearDef {
                Id = "smg", Name = "Turret SMG", Effect = "A reprogrammed turret. Low damage, but enemies flinch back. Runs on a battery.",
                Items = new[] { "Shotgun", TrapItems.TurretName }, Tags = new[] { "electronic" }, BasePrice = 150, MaxEffect = 1, Battery = 0.04f, Cooldown = 0.15f, ModelFrom = "Turret",
                Look = "Pro-flashlight", Tint = UnityEngine.Color.white,
                DescribeLevel = l => "1 damage a shot, enemies flinch" },
            new GearDef {
                Id = "arc", Name = "Arc Rifle", Effect = "An electric shot that damages and stuns. Kills small enemies.",
                Items = new[] { "Apparatus" }, BasePrice = 200, MaxEffect = 0, Battery = 0.12f, Cooldown = 0.8f,
                Look = "Pro-flashlight", Model = "ArcRifle", ModelTurn = new UnityEngine.Vector3(-87f, -90f, 12f), Tint = UnityEngine.Color.white,
                DescribeLevel = l => $"{Rules.Whole(1 + l)} damage, stuns {1.5f + 0.5f * l:0.#} s" },
            new GearDef {
                Id = "shrink", Name = "Shrink Ray", Effect = "Shrinks an enemy to half size: slower, and easy to catch in a Specimen Jar.",
                Items = new[] { "Apparatus", "Magnifying glass" }, Tags = new[] { "optics" }, Requires = "arc", BasePrice = 220, MaxEffect = 0, Battery = 0.2f, Cooldown = 1f,
                Look = "Pro-flashlight", Model = "ShrinkRay", ModelTurn = new UnityEngine.Vector3(-87f, -90f, 12f), Tint = UnityEngine.Color.white,
                DescribeLevel = l => $"half size for {15 + 10 * l:0} s" },
            new GearDef {
                Id = "freeze", Name = "Freeze Ray", Effect = "Each hit chills an enemy and slows it more; enough hits freeze it solid, and a frozen enemy takes double damage.",
                Items = new[] { "Apparatus", "Chemical jug" }, Tags = new[] { "chemical" }, Requires = "arc", BasePrice = 220, MaxEffect = 0, Battery = 0.15f, Cooldown = 0.8f,
                Look = "Pro-flashlight", Model = "FreezeRay", ModelTurn = new UnityEngine.Vector3(87f, 90f, -12f), Tint = new UnityEngine.Color(0.55f, 0.8f, 1f),
                DescribeLevel = l => $"{FreezeRay.HitsToFreeze(l)} hits freeze it for {FreezeRay.FrozenSeconds(l):0} s, double damage while frozen" },
            new GearDef {
                Id = "exo", Name = "Hoarding Exoskeleton", Effect = "What you carry feels lighter.",
                Items = new[] { Specimens.ItemOf("hoarder") }, BasePrice = 70, MaxEffect = 0,
                DescribeLevel = l => $"carried weight feels {Mathf.RoundToInt(100 * (1 - Exoskeleton.Mult(l)))}% lighter" },
            // ---- specimens ----
            new GearDef {
                Id = "jar", Name = "Specimen Jar", Effect = "Catch a small creature (dead, stunned or shrunk), or take a tissue sample from a living big one.",
                Items = new[] { "Jar of pickles" }, BasePrice = 60, MaxEffect = 0, Cooldown = 2f, Look = "Jar of pickles", Model = "SpecimenJar",
                DescribeLevel = l => $"reach {Specimens.Reach(l):0.#} m" + (l >= 3 ? ", catches small creatures even awake" : "") },
            new GearDef {
                Id = "sporebomb", Name = "Spore Bomb", Effect = "Bursts into a spore cloud. Enemies can't see anyone inside it.",
                Items = new[] { Specimens.ItemOf("spore") }, BasePrice = 70, MaxEffect = 0, Cooldown = 20f, Look = "Easter egg", Model = "SporeBomb", ModelTurn = new UnityEngine.Vector3(-47f, 94f, 82f), Tint = UnityEngine.Color.white,
                DescribeLevel = l => $"{Specimens.CloudRadius(l):0} m cloud for {Specimens.CloudSeconds(l):0} s" },
            new GearDef {
                Id = "slimetrap", Name = "Slime Trap", Effect = "Leaves a sticky puddle that slows enemies down.",
                Items = new[] { Specimens.ItemOf("blob") }, BasePrice = 60, MaxEffect = 0, Cooldown = 10f, Look = "Jar of pickles", Model = "SlimeTrap", ModelTurn = new UnityEngine.Vector3(-87f, 180f, 12f), Tint = UnityEngine.Color.white,
                DescribeLevel = l => $"lasts {Specimens.SlimeSeconds(l):0} s" },
            new GearDef {
                Id = "hook", Name = "Ceiling Hook", Effect = "A short grapple: pulls you up to the ledge or ceiling you're looking at.",
                Items = new[] { Specimens.ItemOf("flea") }, BasePrice = 80, MaxEffect = 0, Cooldown = 5f, Look = "Spray paint", Model = "GrappleHook", ModelPart = "GrappleClaw",
                DescribeLevel = l => $"reach {Specimens.HookReach(l):0} m" },
            new GearDef {
                Id = "cloak", Name = "Shade Cloak", Effect = "Enemies can't see you for a short time.",
                Items = new[] { Specimens.ItemOf("bracken") }, BasePrice = 120, MaxEffect = 0, Cooldown = 30f, Look = "Tragedy", Model = "ShadeCloak", Tint = new UnityEngine.Color(0.3f, 0.3f, 0.38f),
                DescribeLevel = l => $"unseen for {Specimens.CloakSeconds(l):0.#} s" },
            new GearDef {
                Id = "stasis", Name = "Stasis Mine", Effect = "Freezes the first enemy that steps on it.",
                Items = new[] { Specimens.ItemOf("coil") }, BasePrice = 90, MaxEffect = 0, Cooldown = 5f, Look = "Stun grenade", Model = "StasisMine", Hold = "Easter egg", ModelTurn = new UnityEngine.Vector3(36f, -145f, -123f), Tint = UnityEngine.Color.white,
                DescribeLevel = l => $"frozen for {Specimens.StasisSeconds(l):0} s" },
            new GearDef {
                Id = "decoy", Name = "Music Box Decoy", Effect = "Plays a tune that draws enemies to it.",
                Items = new[] { Specimens.ItemOf("jester") }, BasePrice = 90, MaxEffect = 0, Cooldown = 20f, Look = "Toy robot", Model = "MusicBox", Hold = "Easter egg", ModelTurn = new UnityEngine.Vector3(47f, -86f, -82f), Tint = UnityEngine.Color.white,
                DescribeLevel = l => $"plays for {Specimens.DecoySeconds(l):0} s" },
            new GearDef {
                Id = "floatvest", Name = "Float Vest", Effect = "Sink more slowly and hold your breath longer.",
                Items = new[] { "Rubber Ducky", "Plastic fish" }, Tags = new[] { "floaty" }, BasePrice = 35, MaxEffect = 0,
                DescribeLevel = l => $"sink and lose air {Math.Round(100 * (1 - GearEffects.FloatMult(l)))}% slower" },
        };

        public static GearDef Get(string id) => Gear.FirstOrDefault(g => g.Id == id);

        // ---------- tags ----------
        static readonly Dictionary<string, HashSet<string>> explicitTags = new Dictionary<string, HashSet<string>>();
        static readonly Dictionary<string, string[]> guessWords = new Dictionary<string, string[]>
        {
            ["air"] = new[] { "dryer", "fan", "blower", "thruster", "jetpack", "balloon" },
            ["metal"] = new[] { "metal", "steel", "iron", "sheet", "sign", "bolt", "axle", "pipe", "wrench", "girder" },
            ["soft"] = new[] { "cushion", "pillow", "plush", "fumo", "nesoberi", "paper", "towel", "sock", "blanket" },
            ["disguise"] = new[] { "mask", "costume", "wig", "comedy", "tragedy", "disguise" },
            ["light"] = new[] { "lamp", "lantern", "bulb", "flashlight", "candle", "torch" },
            ["navigation"] = new[] { "compass", "map", "wheel", "globe", "sextant" },
            ["optics"] = new[] { "magnif", "lens", "binocular", "telescope", "spyglass", "glasses" },
            ["floaty"] = new[] { "duck", "float", "buoy", "raft", "inflat", "pool" },
            ["electronic"] = new[] { "remote", "radio", "phone", "circuit", "chip", "battery", "console", "controller" },
            ["noisy"] = new[] { "horn", "bell", "whistle", "siren", "drum", "speaker", "cymbal" },
            ["explosive"] = new[] { "egg", "grenade", "bomb", "dynamite", "nuke", "mine", "explosive", "tnt", "firework" },
            ["chemical"] = new[] { "flask", "chemical", "jug", "vial", "potion", "beaker", "bottle" },
        };

        public static string Norm(string s) => new string((s ?? "").ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray());

        static void AddTag(string item, string tag)
        {
            var k = Norm(item);
            if (!explicitTags.TryGetValue(k, out var set)) explicitTags[k] = set = new HashSet<string>();
            set.Add(tag.Trim().ToLowerInvariant());
        }

        /// <summary>Other mods can ship a CompanyRnD.json anywhere in their plugin folder:
        /// { "items": { "Golden Spoon": ["metal"], "Leaf Blower": ["air", "noisy"] } }</summary>
        public static void LoadExternalTagFiles(string pluginRoot)
        {
            try
            {
                foreach (var f in Directory.GetFiles(pluginRoot, "CompanyRnD.json", SearchOption.AllDirectories))
                {
                    var data = JsonConvert.DeserializeObject<ExternalTags>(File.ReadAllText(f));
                    foreach (var kv in data?.items ?? new Dictionary<string, string[]>())
                        foreach (var t in kv.Value) AddTag(kv.Key, t);
                    Plugin.Log.LogInfo($"Loaded research tags from {f}");
                }
            }
            catch (Exception e) { Plugin.Log.LogWarning($"Couldn't read CompanyRnD.json files: {e.Message}"); }
        }

        /// <summary>Tags this mod gives popular scrap mods' items (Resources/scrap_patches.json). By Norm(item name).</summary>
        static Dictionary<string, HashSet<string>> patches;
        public static Dictionary<string, HashSet<string>> Patches => patches ?? (patches = LoadPatches());

        static Dictionary<string, HashSet<string>> LoadPatches()
        {
            var all = new Dictionary<string, HashSet<string>>();
            try
            {
                using (var stream = typeof(Catalog).Assembly.GetManifestResourceStream("CompanyRnD.scrap_patches.json"))
                using (var reader = new StreamReader(stream))
                    foreach (var mod in JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, string>>>(reader.ReadToEnd()))
                        foreach (var item in mod.Value)
                            all[Norm(item.Key)] = new HashSet<string>(item.Value.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
            }
            catch (Exception e) { Plugin.Log.LogWarning($"Couldn't read the scrap mod patches: {e.Message}"); }
            return all;
        }

        #pragma warning disable CS0649
        class ExternalTags { public Dictionary<string, string[]> items; }
#pragma warning restore CS0649

        static bool configParsed;
        static void ParseConfigTags()
        {
            if (configParsed) return; configParsed = true;
            foreach (var pair in (Plugin.Config2.ExtraTags.Value ?? "").Split(';'))
            {
                var p = pair.Split('=');
                if (p.Length != 2) continue;
                foreach (var t in p[1].Split(',')) if (t.Trim() != "") AddTag(p[0], t);
            }
        }

        /// <summary>Tags for an item: other mods' files and the config first, then our patches for popular scrap mods, and
        /// guesses from its name only if those give none.</summary>
        public static HashSet<string> TagsFor(string itemName)
        {
            ParseConfigTags();
            if (explicitTags.TryGetValue(Norm(itemName), out var set)) return set;
            if (Patches.TryGetValue(Norm(itemName), out var patch)) return patch;
            var n = Norm(itemName);
            return new HashSet<string>(guessWords.Where(kv => kv.Value.Any(w => n.Contains(w))).Select(kv => kv.Key).Concat(ScrapMatch.WordTags(itemName)));
        }

        /// <summary>Is this item on the gear's own list (by exact name)?</summary>
        public static bool Lists(GearDef g, string itemName)
        {
            var n = Norm(itemName);
            return g.Items.Any(i => Norm(i) == n);
        }

        /// <summary>Gear this item feeds by name or tag, before any closest match (ScrapMatch).</summary>
        public static IEnumerable<GearDef> DirectlyFedBy(string itemName)
        {
            var tags = TagsFor(itemName);
            return Active.Where(g => Lists(g, itemName) || tags.Overlaps(g.Tags));
        }

        public static bool Feeds(GearDef g, string itemName) =>
            Lists(g, itemName) || TagsFor(itemName).Overlaps(g.Tags) || ScrapMatch.Extra(itemName).Contains(g);

        public static IEnumerable<GearDef> GearFedBy(string itemName) => DirectlyFedBy(itemName).Concat(ScrapMatch.Extra(itemName));
    }
}
