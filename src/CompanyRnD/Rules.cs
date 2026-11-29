using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using HarmonyLib;
using Newtonsoft.Json;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>The per-item settings in force. Only what differs from the defaults is listed, so it's small to send.</summary>
    internal class RuleSet
    {
        public float Price = 1f;                                   // [Balance] PriceMultiplier
        public float GlobalPrice = 1f;                             // [Balance] GlobalPriceMultiplier: its number...
        public bool GlobalPerPlayer = true;                        // ...and whether that's times the number of players
        public float Curve = 2f;                                   // the shared cost curve ([Balance] CostCurveBase)
        public HashSet<string> OffGear = new HashSet<string>();    // gear ids (v_... = that vanilla item's upgrades)
        public HashSet<string> GlobalGear = new HashSet<string>(); // passive gear the whole crew gets when one player turns it on
        public HashSet<string> OffItems = new HashSet<string>();   // scrap and specimens, by item name
        public Dictionary<string, Dictionary<string, float>> Gain = new Dictionary<string, Dictionary<string, float>>(); // id -> track -> multiplier
        public Dictionary<string, Dictionary<string, float>> Cost = new Dictionary<string, Dictionary<string, float>>(); // id -> track -> own cost curve
    }

    /// <summary>Per-item config for modpack makers: turn any item (or any vanilla item's upgrades) off, and set how much
    /// scrap each upgrade path costs and how much each level gives.
    /// - The HOST's settings apply to everyone: gear works in every player's game, so they're sent to each client.
    /// - Nothing here changes what gets registered. Items are saved by their place in the game's item list and network
    ///   prefabs have to match, so a disabled item still exists; it just can't be found, researched, bought or used.
    /// - Saves keep the plain researched levels. Gains are applied when a level is read, so changing a setting never
    ///   damages a save, and turning an item back on brings its progress back.</summary>
    internal static class Rules
    {
        class TrackCfg { public ConfigEntry<float> Gain, Cost; }
        static readonly Dictionary<string, ConfigEntry<bool>> gearOn = new Dictionary<string, ConfigEntry<bool>>();
        static readonly Dictionary<string, ConfigEntry<GearScope>> scope = new Dictionary<string, ConfigEntry<GearScope>>(); // passive gear only
        static readonly Dictionary<string, ConfigEntry<bool>> itemOn = new Dictionary<string, ConfigEntry<bool>>();
        static readonly Dictionary<string, Dictionary<string, TrackCfg>> tracks = new Dictionary<string, Dictionary<string, TrackCfg>>();

        /// <summary>The rules in force: this game's own config for a host, the host's for a client.</summary>
        public static RuleSet Current { get; private set; } = new RuleSet();

        // ---------------- reading the rules ----------------
        public static bool On(string gearId) => gearId != null && !Current.OffGear.Contains(gearId);
        /// <summary>Does one player's effect from this count for the whole crew?</summary>
        public static bool IsGlobal(string gearId) => gearId != null && Current.GlobalGear.Contains(gearId);
        public static bool ItemOn(string itemName) => !Current.OffItems.Contains(itemName);

        public static float Gain(string id, string track) =>
            id != null && Current.Gain.TryGetValue(id, out var t) && t.TryGetValue(track, out var v) ? v : 1f;

        /// <summary>The cost curve for one upgrade path: its own if it has one, else the shared one.</summary>
        public static float Curve(string id, string track) =>
            id != null && Current.Cost.TryGetValue(id, out var t) && t.TryGetValue(track, out var v) ? v : Current.Curve;

        /// <summary>The effect level gear really works at: level 1 is always the base, each level above it adds its gain.
        /// Never above the gear's cap. A disabled item counts as level 1 (vanilla gear: not upgraded).</summary>
        public static float Effect(string id, int level)
        {
            if (!On(id)) return 1f;
            float v = Snap(1f + (Mathf.Max(1, level) - 1) * Gain(id, "effect"));
            int cap = Catalog.Get(id)?.MaxEffect ?? 0;
            return cap > 0 ? Mathf.Min(cap, v) : v;
        }

        /// <summary>The same for duration, cooldown and yield, which start from 0.</summary>
        public static float Steps(string id, string track, int level) => On(id) ? Snap(level * Gain(id, track)) : 0f;

        /// <summary>For things that only come whole (damage, shells, quotas, items): rounded down.</summary>
        public static int Whole(float v) => Mathf.FloorToInt(Mathf.Min(v, 1e6f) + 0.001f);

        // 1 + 40 * 0.1 has to be 5, not 4.9999: some gear changes at whole levels
        static float Snap(float v) => Mathf.Round(v * 1000f) / 1000f;

        // ---------------- the config ----------------
        const string ItemSection = "Scrap and specimens";
        public static string SectionFor(GearDef g) => g.Vanilla != null ? "Vanilla - " + g.Vanilla : "Gear - " + g.Name;

        /// <summary>The upgrade paths that can actually be researched, so they get settings (one-level gear has no effect path).</summary>
        public static IEnumerable<string> ConfigTracks(GearDef g) =>
            Catalog.AllTracks(g).Where(t => t != "repair" && !(t == "effect" && g.MaxEffect == 1));

        /// <summary>Scrap and specimens this mod adds.</summary>
        static IEnumerable<string> OwnItems => new[] { BrokenRobotItem.ItemName, UsableItems.CoreName, UsableItems.ThrusterName }.Concat(Specimens.Kinds.Select(k => k.Item)).Concat(TrapItems.Names);

        public static ConfigFile File { get; private set; }

        public static void Bind(ConfigFile c)
        {
            File = c;
            bool saveEach = c.SaveOnConfigSet;
            c.SaveOnConfigSet = false; // a few hundred settings: write the file once, not once per setting
            var range = new AcceptableValueRange<float>(0f, 100f);
            var passive = Kits.Passive.ToList();
            foreach (var g in Catalog.Gear)
            {
                var section = SectionFor(g);
                gearOn[g.Id] = c.Bind(section, "Enabled", true,
                    g.Id == "robot" ? "Broken robots can be repaired into new research robots. The host's setting applies to everyone."
                    : g.Vanilla != null ? $"The {g.Vanilla} can be upgraded. If off, it works exactly like vanilla, even if it was upgraded before (the research is kept). The host's setting applies to everyone."
                    : "If off, it can't be researched, bought, made or used (research is kept in case you turn it back on). Breaching Hammers, grenades, mines and shotguns you already have keep working. The host's setting applies to everyone.");
                // carried gear, weapons and vanilla upgrades already work for whoever holds them
                if (passive.Contains(g))
                    scope[g.Id] = c.Bind(section, "Scope", GearScope.Individual,
                        "Individual: it only works for the player who turned it on (more like vanilla). Global: when one player turns it on, everyone in the crew gets it for as long as it lasts (more like Lategame Upgrades). Global costs more (see GlobalPriceMultiplier in [Balance]). You can change this at any time without losing effects. The host's setting applies to everyone.");
                var mine = tracks[g.Id] = new Dictionary<string, TrackCfg>();
                foreach (var t in ConfigTracks(g))
                {
                    var name = char.ToUpperInvariant(t[0]) + t.Substring(1);
                    mine[t] = new TrackCfg
                    {
                        Gain = c.Bind(section, name + "Gain", 1f, new ConfigDescription(GainText(g, t), range)),
                        Cost = c.Bind(section, name + "CostCurve", 0f, new ConfigDescription(
                            $"How fast the {t} path gets more expensive: step n costs this^(n-1) pieces of scrap (1 = always 1; 2 = 1, 2, 4, 8...; 3 = 1, 3, 9, 27...). 0 = use CostCurveBase from [Balance].", range)),
                    };
                }
            }
            foreach (var name in OwnItems)
                itemOn[name] = c.Bind(ItemSection, name, true, Specimens.Kinds.Any(k => k.Item == name)
                    ? "If off, the Specimen Jar can't collect this. The host's setting applies to everyone."
                    : TrapItems.Names.Contains(name) ? "If off, these can't be packed up. Any you already have can still be researched. The host's setting applies to everyone."
                    : name == BrokenRobotItem.ItemName ? "If off, broken robots don't spawn on moons. If on (and robot repair is on too), every moon has at least one. Any you already have can still be researched. The host's setting applies to everyone."
                    : "If off, this scrap doesn't spawn on moons. Any you already have can still be researched. The host's setting applies to everyone.");
            c.Save();
            c.SaveOnConfigSet = saveEach;
            c.SettingChanged += (_, __) => LocalChanged();
            Use(FromConfig());
            WarnAboutDeadEnds();
            Plugin.Log.LogInfo($"Item settings: {gearOn.Count + itemOn.Count} on/off, {tracks.Values.Sum(t => t.Count)} upgrade paths; " +
                $"off here: {(Current.OffGear.Count + Current.OffItems.Count == 0 ? "nothing" : string.Join(", ", Current.OffGear.Concat(Current.OffItems)))}");
        }

        static string GainText(GearDef g, string track)
        {
            string what;
            switch (track)
            {
                case "effect":
                    var one = g.DescribeLevel?.Invoke(1f); var two = g.DescribeLevel?.Invoke(2f);
                    what = "how much stronger each effect level makes it" + (one != null && one != two ? $" (normally level 1: {one}; level 2: {two})" : "");
                    if (g.MaxEffect > 1) what += $". It still tops out at what level {g.MaxEffect} normally gives";
                    break;
                case "duration":
                    what = g.Id == "v_shotgun" ? "how many more shells each level adds (normally +1)"
                        : g.Vanilla != null ? "how much longer each level makes it last (normally +50%)"
                        : g.Look != null ? "how many more uses each level adds (normally +2; unlimited after 11 normal levels' worth)"
                        : "how much longer each level makes it last once you turn it on (normally +1 quota; permanent after 11 normal levels' worth)";
                    break;
                case "yield": what = "how many more you get at a time per level (normally +1)"; break;
                default:
                    what = g.Battery > 0 ? "how much less battery a shot uses per level (normally 25% less)"
                        : g.Vanilla != null ? "how much faster each level makes it (normally 20% less time)"
                        : "how much shorter each level makes the wait between uses (normally 30% shorter, never under 1 s)";
                    break;
            }
            return $"Multiplies {what}. 1 = normal, 2 = each level counts as two, 0.5 = each counts as half, 0 = turns this upgrade path off. Things that only come whole (damage, shells, quotas, uses, items) round down.";
        }

        /// <summary>Reads "n", "2", "0.5n" or "0.5 * n": a number (1 if left out), and whether it's times the number of players.</summary>
        internal static bool ReadMultiplier(string text, out float number, out bool perPlayer)
        {
            var t = (text ?? "").ToLowerInvariant().Replace(" ", "").Replace("*", "");
            perPlayer = t.EndsWith("n") || t.StartsWith("n");
            if (perPlayer) t = t.EndsWith("n") ? t.Substring(0, t.Length - 1) : t.Substring(1);
            number = 1f;
            if (t == "" && perPlayer) return true;
            if (float.TryParse(t, System.Globalization.NumberStyles.AllowDecimalPoint, System.Globalization.CultureInfo.InvariantCulture, out number)
                && number >= 0f && number <= 1000f) return true;
            number = 1f; perPlayer = true; // can't be read: n
            return false;
        }

        /// <summary>What a Global upgrade's price is multiplied by now.</summary>
        public static float GlobalPriceNow => Current.GlobalPrice * (Current.GlobalPerPlayer ? Mathf.Max(1, Store.S.PricePlayers) : 1);

        static RuleSet FromConfig()
        {
            var r = new RuleSet { Curve = Plugin.Config2.CostCurveBase.Value, Price = Plugin.Config2.PriceMultiplier.Value };
            if (!ReadMultiplier(Plugin.Config2.GlobalPriceMultiplier.Value, out r.GlobalPrice, out r.GlobalPerPlayer))
                Plugin.Log.LogWarning($"GlobalPriceMultiplier \"{Plugin.Config2.GlobalPriceMultiplier.Value}\" can't be read (use n, a number, or a number times n, like 0.5n). Using n.");
            foreach (var kv in gearOn) if (!kv.Value.Value) r.OffGear.Add(kv.Key);
            foreach (var kv in scope) if (kv.Value.Value == GearScope.Global) r.GlobalGear.Add(kv.Key);
            foreach (var kv in itemOn) if (!kv.Value.Value) r.OffItems.Add(kv.Key);
            foreach (var gear in tracks)
                foreach (var t in gear.Value)
                {
                    if (t.Value.Gain.Value != 1f) Put(r.Gain, gear.Key, t.Key, t.Value.Gain.Value);
                    if (t.Value.Cost.Value > 0f) Put(r.Cost, gear.Key, t.Key, t.Value.Cost.Value);
                }
            return r;
        }

        static void Put(Dictionary<string, Dictionary<string, float>> into, string id, string track, float v)
        {
            if (!into.TryGetValue(id, out var d)) into[id] = d = new Dictionary<string, float>();
            d[track] = v;
        }

        /// <summary>Gear left on whose only ingredients were turned off can never be researched: say so in the log.</summary>
        static void WarnAboutDeadEnds()
        {
            var specimens = new HashSet<string>(Specimens.Kinds.Select(k => k.Item));
            bool Findable(string item) => ItemOn(item) && (!specimens.Contains(item) || On("jar"));
            foreach (var g in Catalog.Active)
                if (g.Tags.Length == 0 && g.Items.Length > 0 && !g.Items.Any(Findable))
                    Plugin.Log.LogWarning($"{g.Name} is on, but everything it's researched from is turned off ({string.Join(", ", g.Items)}).");
        }

        // ---------------- host and clients ----------------
        /// <summary>A game is starting: the host uses its own config; a client plays by the defaults until the host's arrive.</summary>
        public static void StartSession() => Use(Net.IsHost ? FromConfig() : new RuleSet());

        /// <summary>A setting was changed while the game runs (by a config mod). A client's own settings don't count in a lobby.</summary>
        static void LocalChanged()
        {
            if (!Net.IsHost && Net.InSession) return;
            Use(FromConfig());
            Net.BroadcastRules();
        }

        public static void Use(RuleSet r)
        {
            Current = r ?? new RuleSet();
            ScrapMatch.Reset();
            Codex.Reset(); // which scrap is worth listing depends on what's on
            ApplyScrap();
        }

        public static string ToJson() => JsonConvert.SerializeObject(Current);
        public static void FromJson(string json) => Use(JsonConvert.DeserializeObject<RuleSet>(json));

        // ---------------- scrap that's turned off doesn't spawn ----------------
        static readonly Dictionary<SpawnableItemWithRarity, int> normalRarity = new Dictionary<SpawnableItemWithRarity, int>();

        /// <summary>Sets our scrap's chance to 0 on every moon while it's off, and puts it back when it's on again.</summary>
        public static void ApplyScrap()
        {
            var levels = (StartOfRound.Instance?.levels ?? new SelectableLevel[0]).Append(RoundManager.Instance?.currentLevel);
            var own = new HashSet<string>(OwnItems);
            foreach (var s in levels.Where(l => l?.spawnableScrap != null).SelectMany(l => l.spawnableScrap))
            {
                var name = s?.spawnableItem?.itemName;
                if (name == null || !own.Contains(name)) continue;
                if (!ItemOn(name))
                {
                    if (s.rarity != 0) { normalRarity[s] = s.rarity; s.rarity = 0; }
                }
                else if (normalRarity.TryGetValue(s, out var was)) { s.rarity = was; normalRarity.Remove(s); }
            }
        }

        // again right before scrap is placed, in case another mod rebuilt a moon's list since
        [HarmonyPatch(typeof(RoundManager), nameof(RoundManager.SpawnScrapInLevel))]
        internal static class ScrapPatch
        {
            static void Prefix() => ApplyScrap();
        }
    }
}
