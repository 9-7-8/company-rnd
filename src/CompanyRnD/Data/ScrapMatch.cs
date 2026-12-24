using System;
using System.Collections.Generic;
using System.Linq;

namespace CompanyRnD
{
    /// <summary>Every piece of scrap can be researched (the user, 2026-11-28). Catalog's own rules come first: exact
    /// names, then tags. If none of that gear is a project that can always be continued, the scrap also counts as the
    /// vanilla scrap it's closest to. Players' bodies don't count as scrap.
    /// The host checks what a client picked, so this has to give the same answer on every PC: it uses only names and two
    /// item properties that mods rarely change, and settles ties with a fixed number made from the names.</summary>
    internal static class ScrapMatch
    {
        // ---------------- the game's items ----------------
        static readonly Dictionary<string, Item> scrap = new Dictionary<string, Item>(); // by Catalog.Norm(name)
        static readonly Dictionary<string, List<GearDef>> extra = new Dictionary<string, List<GearDef>>();
        static StartOfRound builtFor;
        static int builtCount = -1;

        /// <summary>Forget the matches (settings changed, so different gear may be on).</summary>
        public static void Reset() { extra.Clear(); Spread.Reset(); }

        static void Refresh()
        {
            var sor = StartOfRound.Instance;
            var list = sor?.allItemsList?.itemsList;
            int count = list?.Count ?? 0;
            if (sor == builtFor && count == builtCount) return;
            builtFor = sor; builtCount = count;
            scrap.Clear(); extra.Clear(); Spread.Reset();
            if (list == null) return;
            foreach (var i in list)
            {
                if (i == null || !i.isScrap || string.IsNullOrEmpty(i.itemName) || IsBody(i)) continue;
                var key = Catalog.Norm(i.itemName);
                if (!scrap.ContainsKey(key)) scrap[key] = i;
            }
        }

        static bool IsBody(Item i) => i.itemName == "Body" || (i.spawnPrefab != null && i.spawnPrefab.GetComponent<RagdollGrabbableObject>() != null);

        public static bool IsScrap(string itemName) { Refresh(); return scrap.ContainsKey(Catalog.Norm(itemName)); }

        /// <summary>Every kind of scrap in this game, modded scrap included.</summary>
        public static List<string> All() { Refresh(); return scrap.Values.Select(i => i.itemName).ToList(); }

        // ---------------- projects that never run out ----------------
        /// <summary>Gear that needs nothing else unlocked first and has a track with no limit, so its research never runs out.</summary>
        public static bool OpenEnded(GearDef g)
        {
            if (!Rules.On(g.Id)) return false;
            if (g.Id == "robot") return true;
            if (g.Requires != null) return false;
            if (g.Vanilla != null) return g.VTracks.Any(t => Catalog.Has(g, t));
            return (g.MaxEffect == 0 && Catalog.Has(g, "effect")) || (g.Battery > 0 && Catalog.Has(g, "cooldown")); // 0.20.3: the price track stops at its floor
        }

        /// <summary>Gear this scrap feeds only because of its closest match (empty if it doesn't need one).</summary>
        public static List<GearDef> Extra(string itemName)
        {
            Refresh();
            var key = Catalog.Norm(itemName);
            if (extra.TryGetValue(key, out var found)) return found;
            found = new List<GearDef>();
            if (scrap.TryGetValue(key, out var item))
            {
                var direct = Catalog.DirectlyFedBy(itemName).ToList();
                if (!direct.Any(OpenEnded))
                {
                    var match = Closest(itemName, item.isConductiveMetal, item.twoHanded);
                    var more = match != null ? Catalog.Active.Where(g => Catalog.Lists(g, match)) : Catalog.Active.Where(g => g.Id != "robot" && OpenEnded(g)).Take(1);
                    found = more.Where(g => !direct.Contains(g)).ToList();
                }
            }
            return extra[key] = found;
        }

        // ---------------- the closest vanilla scrap ----------------
        struct Known { public string Name; public bool Metal, TwoHanded; }
        static Known K(string name, bool metal = false, bool twoHanded = false) => new Known { Name = name, Metal = metal, TwoHanded = twoHanded };

        /// <summary>The game's own scrap (v81, from its item data): name, conductive metal?, two-handed?</summary>
        static readonly Known[] vanilla =
        {
            K("Airhorn"), K("Apparatus", true, true), K("Bell", true), K("Big bolt", true), K("Bone"), K("Bottles", false, true),
            K("Brush"), K("Candy"), K("Cash register", true, true), K("Chemical jug", false, true), K("Clock"),
            K("Clown horn", true), K("Comedy"), K("Control pad", true, true), K("Cookie pan", true), K("Dust pan"), K("Ear"),
            K("Easter egg"), K("Egg", false, true), K("Egg beater", true), K("Fancy lamp", true, true), K("Flask"), K("Foot"),
            K("Garbage lid", true, true), K("Gift"), K("Gold bar", true), K("Golden cup"), K("Hairdryer"), K("Hand"),
            K("Heart", false, true), K("Hive", true, true), K("Homemade flashbang"), K("Jar of pickles"), K("Kitchen knife", true),
            K("Knee"), K("Large axle", true, true), K("Laser pointer"), K("Magic 7 ball"), K("Magnifying glass"),
            K("Metal sheet", true), K("Mug"), K("Old phone"), K("Painting", false, true), K("Perfume bottle"), K("Pill bottle"),
            K("Plastic cup"), K("Plastic fish"), K("Red soda", true), K("Remote"), K("Ribcage", false, true), K("Ring", true),
            K("Rubber Ducky"), K("Shotgun"), K("Soccer ball", false, true), K("Steering wheel"), K("Stop sign", true),
            K("Tea kettle", true), K("Teeth"), K("Toilet paper", false, true), K("Tongue"), K("Toothpaste"), K("Toy cube"),
            K("Toy robot", true), K("Toy train"), K("Tragedy"), K("V-type engine", true, true), K("Whoopie cushion"),
            K("Yield sign", true), K("Zed Dog", true),
        };

        /// <summary>Rare finds: ordinary scrap never counts as one of these (the Apparatus leads to the strongest weapons).</summary>
        static readonly HashSet<string> special = new HashSet<string> { "Apparatus", "Shotgun", "Kitchen knife" };

        /// <summary>A fixed number from two names (FNV-1a), the same on every PC. It spreads names unlike any vanilla scrap
        /// over the tied ones, so they don't all become the first in the alphabet.</summary>
        static uint Mix(string a, string b)
        {
            uint h = 2166136261;
            foreach (char c in Catalog.Norm(a) + "|" + Catalog.Norm(b)) h = unchecked((h ^ c) * 16777619);
            return h;
        }

        public static IEnumerable<string> VanillaNames => vanilla.Select(v => v.Name);

        /// <summary>The vanilla scrap most like this one that can always be researched. A shared word in the name counts most,
        /// then similar spelling, then whether it's conductive metal and whether it's two-handed.</summary>
        public static string Closest(string itemName, bool metal, bool twoHanded)
        {
            var words = Words(itemName);
            var grams = Trigrams(itemName);
            return vanilla
                .Where(v => !special.Contains(v.Name) && Catalog.Active.Any(g => Catalog.Lists(g, v.Name) && OpenEnded(g)))
                .Select(v => (v.Name, score: 3000 * Overlap(words, Words(v.Name)) / 1000 + Overlap(grams, Trigrams(v.Name))
                    + (v.Metal == metal ? 300 : 0) + (v.TwoHanded == twoHanded ? 200 : 0)))
                .OrderByDescending(x => x.score).ThenBy(x => Mix(itemName, x.Name)).ThenBy(x => x.Name, StringComparer.Ordinal)
                .Select(x => x.Name).FirstOrDefault();
        }

        /// <summary>How much two sets share, from 0 to 1000 (whole numbers, so every PC gets the same result).</summary>
        static int Overlap(HashSet<string> a, HashSet<string> b) =>
            a.Count + b.Count == 0 ? 0 : 2000 * a.Count(b.Contains) / (a.Count + b.Count);

        static HashSet<string> Trigrams(string s)
        {
            var n = Catalog.Norm(s);
            var set = new HashSet<string>();
            for (int i = 0; i + 3 <= n.Length; i++) set.Add(n.Substring(i, 3));
            return set;
        }

        // ---------------- words in names ----------------
        static readonly HashSet<string> filler = new HashSet<string> { "a", "an", "and", "of", "the", "old", "big", "large", "small", "fancy", "type", "v" };

        /// <summary>The words in a name, in lower case and without a plural s. "GoldenGoblet" counts as two words.</summary>
        static HashSet<string> Words(string name)
        {
            var spaced = new System.Text.StringBuilder();
            char last = ' ';
            foreach (char c in name ?? "")
            {
                if (char.IsUpper(c) && char.IsLower(last)) spaced.Append(' ');
                spaced.Append(char.IsLetterOrDigit(c) ? char.ToLowerInvariant(c) : ' ');
                last = c;
            }
            return new HashSet<string>(spaced.ToString().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(w => w.Length > 3 && w.EndsWith("s", StringComparison.Ordinal) && !w.EndsWith("ss", StringComparison.Ordinal) ? w.Substring(0, w.Length - 1) : w)
                .Where(w => !filler.Contains(w)));
        }

        /// <summary>Tags that link scrap to vanilla gear. They match whole words (a "bear" isn't an "ear"), and only on scrap.</summary>
        static readonly Dictionary<string, string[]> wordTags = new Dictionary<string, string[]>
        {
            ["soft"] = new[] { "suku", "teddy" },
            ["digging"] = new[] { "shovel", "spade", "rake", "broom", "dustpan", "trowel", "pickaxe", "hoe", "bucket" },
            ["blade"] = new[] { "knife", "blade", "sword", "dagger", "scissor", "axe", "saw", "razor", "cleaver", "fork", "tooth", "teeth", "fang", "claw" },
            ["lighting"] = new[] { "lamp", "lantern", "bulb", "candle", "torch", "lighter", "neon", "flashlight" },
            ["speech"] = new[] { "phone", "telephone", "radio", "microphone", "walkie", "antenna", "intercom", "ear", "tongue" },
            ["music"] = new[] { "guitar", "piano", "violin", "trumpet", "record", "vinyl", "cassette", "drum", "bell", "speaker", "flute", "music", "boombox" },
            ["engine"] = new[] { "engine", "motor", "turbine", "fuel", "gasoline", "rocket", "propeller", "fan", "train", "car" },
            ["climbing"] = new[] { "ladder", "rope", "stair", "chair", "stool", "axle", "pole", "hook", "chain" },
            ["lock"] = new[] { "key", "lock", "padlock", "safe", "puzzle", "cube", "gift", "present", "chest", "wallet" },
            ["medicine"] = new[] { "pill", "medicine", "syringe", "drug", "inhaler", "perfume", "candy", "soda", "coffee", "chocolate", "cigarette", "heart" },
            ["signal"] = new[] { "radar", "clock", "watch", "computer", "monitor", "television", "tv", "camera", "satellite", "keyboard", "laptop" },
            ["paint"] = new[] { "paint", "painting", "brush", "crayon", "marker", "pencil", "pen", "ink", "poster", "picture", "toothpaste" },
            ["garden"] = new[] { "plant", "flower", "seed", "pot", "vase", "mug", "cup", "bottle", "kettle", "teapot", "goblet", "jar" },
            ["thrown"] = new[] { "ball", "flashbang", "baseball", "basketball", "football", "frisbee", "dart", "rock", "stone" },
            ["precious"] = new[] { "gold", "golden", "silver", "diamond", "ruby", "emerald", "crystal", "gem", "ring", "necklace", "crown", "coin", "trophy", "jewel" },
            ["gun"] = new[] { "gun", "shotgun", "pistol", "revolver", "rifle", "musket", "bullet", "ammo", "shell", "cannon" },
        };

        public static IEnumerable<string> WordTags(string itemName)
        {
            if (!IsScrap(itemName)) return Enumerable.Empty<string>();
            var words = Words(itemName);
            return wordTags.Where(kv => kv.Value.Any(words.Contains)).Select(kv => kv.Key);
        }
    }
}
