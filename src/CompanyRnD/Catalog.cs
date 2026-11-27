using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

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
        public Func<int, string> DescribeLevel;  // text for an effect level
        public string Look;                      // usable gear: the vanilla item whose model it borrows (null = passive effect)
        public UnityEngine.Color Tint = UnityEngine.Color.white;
        public string Requires;                  // another gear that has to be unlocked before this one can be researched
        public float Cooldown = 10f;             // usable gear: seconds between uses at cooldown level 0
        public string Model;                     // usable gear: our own prop model (Props/<Model>), used instead of the borrowed look when present
    }

    internal static class Catalog
    {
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
                Items = new[] { "Whoopie cushion", "Toilet paper" }, Tags = new[] { "soft" }, BasePrice = 50, MaxEffect = 5,
                DescribeLevel = l => $"heard {Math.Round(100 * (1 - GearEffects.HushedMult(l)))}% less far" },
            new GearDef {
                Id = "lowprofile", Name = "Low Profile", Effect = "Enemies see you from less far away.",
                Items = new[] { "Comedy", "Tragedy" }, Tags = new[] { "disguise" }, BasePrice = 70, MaxEffect = 5,
                DescribeLevel = l => $"seen {Math.Round(100 * (1 - GearEffects.LowProfileMult(l)))}% less far" },
            new GearDef {
                Id = "headlamp", Name = "Headlamp", Effect = "A hands-free light that's always on.",
                Items = new[] { "Fancy lamp" }, Tags = new[] { "light" }, BasePrice = 35, MaxEffect = 4,
                DescribeLevel = l => $"{14 + 5 * l} m beam" },
            new GearDef {
                Id = "wayfinder", Name = "Wayfinder", Effect = "A compass bar at the top of the screen pointing to the exits.",
                Items = new[] { "Steering wheel" }, Tags = new[] { "navigation" }, BasePrice = 45, MaxEffect = 3,
                DescribeLevel = l => l <= 1 ? "main entrance" : l == 2 ? "main entrance and fire exits" : "all exits, with distances" },
            new GearDef {
                Id = "fogvision", Name = "Fog Vision", Effect = "See further in fog.",
                Items = new[] { "Magnifying glass" }, Tags = new[] { "optics" }, BasePrice = 40, MaxEffect = 4,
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
                DescribeLevel = l => $"{12 + 4 * l} m, {6 + 3 * l} s" },
            new GearDef {
                Id = "scare", Name = "Scare Horn", Effect = "A blast that stuns nearby enemies for a moment.",
                Items = new[] { "Airhorn", "Clown horn" }, Tags = new[] { "noisy" }, BasePrice = 45, Look = "Airhorn", Tint = new UnityEngine.Color(1f, 0.35f, 0.3f),
                DescribeLevel = l => $"{10 + 3 * l} m, {1.5f + 0.75f * l:0.#} s stun" },
            new GearDef {
                Id = "stim", Name = "Stim Shot", Effect = "Full stamina and a burst of speed.",
                Items = new[] { "Flask", "Chemical jug" }, Tags = new[] { "chemical" }, BasePrice = 30, Look = "Flask", Model = "StimShot", Tint = new UnityEngine.Color(0.5f, 1f, 0.45f),
                DescribeLevel = l => $"+{15 * l}% speed for {6 + 2 * l} s" },
            new GearDef {
                Id = "flare", Name = "Flare Pack", Effect = "Drops a bright flare that burns for a while.",
                Items = new[] { "Old phone" }, Tags = new[] { "light" }, BasePrice = 20, Look = "Old phone", Tint = new UnityEngine.Color(1f, 0.45f, 0.35f),
                DescribeLevel = l => $"burns {60 + 30 * l} s" },
            new GearDef {
                Id = "floatvest", Name = "Float Vest", Effect = "Sink more slowly and hold your breath longer.",
                Items = new[] { "Rubber Ducky", "Plastic fish" }, Tags = new[] { "floaty" }, BasePrice = 35, MaxEffect = 4,
                DescribeLevel = l => $"sink and lose air {Math.Round(100 * (1 - GearEffects.FloatMult(l)))}% slower" },
        };

        public static GearDef Get(string id) => Gear.FirstOrDefault(g => g.Id == id);

        // ---------- tags ----------
        static readonly Dictionary<string, HashSet<string>> explicitTags = new Dictionary<string, HashSet<string>>();
        static readonly Dictionary<string, string[]> guessWords = new Dictionary<string, string[]>
        {
            ["air"] = new[] { "dryer", "fan", "blower", "thruster", "jetpack", "balloon" },
            ["metal"] = new[] { "metal", "steel", "iron", "sheet", "sign", "bolt", "axle", "pipe", "wrench", "girder" },
            ["soft"] = new[] { "cushion", "pillow", "plush", "paper", "towel", "sock", "blanket" },
            ["disguise"] = new[] { "mask", "costume", "wig", "comedy", "tragedy", "disguise" },
            ["light"] = new[] { "lamp", "lantern", "bulb", "flashlight", "candle", "torch" },
            ["navigation"] = new[] { "compass", "map", "wheel", "globe", "sextant" },
            ["optics"] = new[] { "magnif", "lens", "binocular", "telescope", "spyglass", "glasses" },
            ["floaty"] = new[] { "duck", "float", "buoy", "raft", "inflat", "pool" },
            ["electronic"] = new[] { "remote", "radio", "phone", "circuit", "chip", "battery", "console", "controller" },
            ["noisy"] = new[] { "horn", "bell", "whistle", "siren", "drum", "speaker", "cymbal" },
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

        /// <summary>Tags for an item: mod files and config first; name guesses only if those give none.</summary>
        public static HashSet<string> TagsFor(string itemName)
        {
            ParseConfigTags();
            if (explicitTags.TryGetValue(Norm(itemName), out var set)) return set;
            var n = Norm(itemName);
            return new HashSet<string>(guessWords.Where(kv => kv.Value.Any(w => n.Contains(w))).Select(kv => kv.Key));
        }

        public static bool Feeds(GearDef g, string itemName)
        {
            var n = Norm(itemName);
            return g.Items.Any(i => Norm(i) == n) || TagsFor(itemName).Overlaps(g.Tags);
        }

        public static IEnumerable<GearDef> GearFedBy(string itemName) => Gear.Where(g => Feeds(g, itemName));
    }
}
