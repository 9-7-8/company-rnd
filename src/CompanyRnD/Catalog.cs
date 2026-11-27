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
                Items = new[] { "Hairdryer" }, Tags = new[] { "air" }, BasePrice = 40, MaxEffect = 5,
                DescribeLevel = l => l >= 5 ? "no fall damage" : $"{Math.Round(100 * (1 - Effects.FeatherfallMult(l)))}% less fall damage" },
            new GearDef {
                Id = "plating", Name = "Plating", Effect = "Less damage taken.",
                Items = new[] { "Metal sheet", "Stop sign", "Yield sign" }, Tags = new[] { "metal" }, BasePrice = 60,
                DescribeLevel = l => $"{Math.Round(100 * (1 - Effects.PlatingMult(l)))}% less damage" },
        };

        public static GearDef Get(string id) => Gear.FirstOrDefault(g => g.Id == id);

        // ---------- tags ----------
        static readonly Dictionary<string, HashSet<string>> explicitTags = new Dictionary<string, HashSet<string>>();
        static readonly Dictionary<string, string[]> guessWords = new Dictionary<string, string[]>
        {
            ["air"] = new[] { "dryer", "fan", "blower", "thruster", "jetpack", "balloon" },
            ["metal"] = new[] { "metal", "steel", "iron", "sheet", "sign", "bolt", "axle", "pipe", "wrench", "girder" },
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
