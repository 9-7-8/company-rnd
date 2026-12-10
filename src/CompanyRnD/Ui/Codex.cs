using System.Collections.Generic;
using System.Linq;

namespace CompanyRnD
{
    /// <summary>Where research scrap turns up (worked out from the game's own spawn lists, so modded moons and scrap
    /// are included) and a short codex entry for each piece of gear (TECH-TREE I2). Claude's draft lore.</summary>
    internal static class Codex
    {
        static Dictionary<string, List<(string moon, float pct)>> where;
        static int levelsSeen = -1;
        /// <summary>Work the list out again (what counts as research scrap changed).</summary>
        public static void Reset() { where = null; levelsSeen = -1; }

        /// <summary>Moons an item spawns on, with its chance among that moon's scrap, best first.</summary>
        public static List<(string moon, float pct)> Where(string item)
        {
            Build();
            return where != null && where.TryGetValue(Catalog.Norm(item), out var l) ? l : new List<(string, float)>();
        }

        /// <summary>Research inputs found on one moon (exact item names and tag matches), best first.</summary>
        public static List<(string item, float pct)> OnMoon(SelectableLevel lvl)
        {
            var list = new List<(string, float)>();
            if (lvl?.spawnableScrap == null) return list;
            float total = lvl.spawnableScrap.Where(s => s?.spawnableItem != null).Sum(s => (float)s.rarity);
            if (total <= 0) return list;
            foreach (var s in lvl.spawnableScrap)
            {
                if (s?.spawnableItem == null || s.rarity <= 0) continue;
                if (!Catalog.GearFedBy(s.spawnableItem.itemName).Any()) continue;
                list.Add((s.spawnableItem.itemName, 100f * s.rarity / total));
            }
            return list.OrderByDescending(x => x.Item2).ToList();
        }

        static void Build()
        {
            var levels = StartOfRound.Instance?.levels;
            if (levels == null) return;
            if (where != null && levelsSeen == levels.Length) return;
            levelsSeen = levels.Length;
            where = new Dictionary<string, List<(string, float)>>();
            foreach (var lvl in levels)
                foreach (var (item, pct) in OnMoon(lvl))
                {
                    var k = Catalog.Norm(item);
                    if (!where.TryGetValue(k, out var l)) where[k] = l = new List<(string, float)>();
                    l.Add((MoonName(lvl), pct));
                }
            foreach (var l in where.Values) l.Sort((a, b) => b.Item2.CompareTo(a.Item2));
        }

        public static string MoonName(SelectableLevel l) => string.IsNullOrEmpty(l.PlanetName) ? l.name : l.PlanetName;

        public static string WhereLine(string item, int max = 3)
        {
            if (item == TrapItems.TurretName) return "a turret on a moon: switch it off, then hold the interact key";
            if (item == TrapItems.MineName) return "a landmine on a moon: switch it off, then hold the interact key";
            var w = Where(item);
            if (w.Count == 0) return "not found on any moon's scrap list";
            return string.Join(", ", w.Take(max).Select(x => $"{x.moon} {x.pct:0.#}%")) + (w.Count > max ? $" (+{w.Count - max} more)" : "");
        }

        // ---------------- lore ----------------
        public static readonly Dictionary<string, string> Lore = new Dictionary<string, string>
        {
            ["robot"] = "Company research units, model MANUL. Discarded in bulk after the Restructuring. They curl up when they power down, which the Company insists is a safety feature.",
            ["featherfall"] = "Soft-landing servos salvaged from hair dryers and burnt-out jetpacks. Not rated for catwalks. Rated for catwalks now.",
            ["plating"] = "Road signs, hammered thin and stitched into the suit lining. The Company reminds you that traffic laws still apply.",
            ["hushed"] = "Suit soles packed with whoopie-cushion rubber and toilet paper. Smells faintly of a party nobody enjoyed.",
            ["lowprofile"] = "A woven mask-mesh over the visor that breaks up your outline. Comedy and tragedy, in equal parts.",
            ["headlamp"] = "A lamp bulb grafted onto the helmet. Hands-free, always on, and impossible to turn off. Bring spare eyelids.",
            ["wayfinder"] = "A steering wheel's gyro, sewn into the visor. It points home. It does not judge you for needing it.",
            ["fogvision"] = "Ground magnifying lenses that sharpen the visor through fog. Side effects: seeing what's in the fog.",
            ["safemine"] = "A pressure plate re-tuned to the weight and gait of things with too many legs. Employees are advised not to grow extra legs.",
            ["safeturret"] = "A friend-or-foe chip from a walkie-talkie, wired into the turret's targeting. It knows your suit. It does not know your intentions.",
            ["safespike"] = "A bathroom scale bolted to the ceiling. Anything lighter than a Thumper is waved through. Do not bring a Thumper.",
            ["safebertha"] = "Big Bertha, re-wired to a Company headcount. She knows who's on payroll. She's still very loud about it.",
            ["safeseamine"] = "An old seamine with its contact horns swapped for monster-sensitive ones. It has waited a long time for the right visitor.",
            ["safebanana"] = "Company-issue grip soles, plus a peel treatment that only works on things with claws. Slipping is now a monster's problem.",
            ["safegullible"] = "A pamphlet on media literacy, stapled to every employee's helmet. The writing on the wall is just writing now.",
            ["safecorrosion"] = "A suit coating that tastes terrible to the old man. His puddles go hungry, and so do their other visitors.",
            ["floatvest"] = "Inflatable lining harvested from rubber ducks. It squeaks under pressure. So will you.",
            ["recall"] = "One shard of a broken ship teleporter, cradled in a phone handset. Press, pray, arrive. The first models forgot to bring your luggage.",
            ["relay"] = "Two shards of teleporter core in a radio housing, tuned to each other. One stays where you leave it. The other brings you back.",
            ["lidar"] = "A camera rebuilt around a laser pointer. It paints the walls with light for a few seconds, which is longer than most employees need.",
            ["jammer"] = "A remote with every button hard-wired to 'off'. Turrets and mines forget their purpose for a while.",
            ["scare"] = "An air horn, overclocked. Everything nearby flinches, including you.",
            ["stim"] = "Industrial-grade stimulant in a small green bottle. Do not read the label. There is no label.",
            ["flare"] = "A phone battery wired to burn red for a very long time. Everyone will know where you are. Everything will too.",
            ["mine"] = "A landmine with a carrying handle. The Company reminds you which end goes down.",
            ["hammer"] = "A shovel that went to the gym. Doors are now a suggestion.",
            ["frag"] = "A stun grenade with the flash swapped for something less forgiving.",
            ["shotgun"] = "Confiscated from a Nutcracker, inspected, approved and resold to you at a modest markup.",
            ["smg"] = "A turret, gently convinced to work for you. It still thinks everything is an intruder.",
            ["arc"] = "An apparatus in a gun-shaped housing. Point away from face.",
            ["shrink"] = "The apparatus, focused through a lens. Things come out smaller. The Company is not liable for what comes out of the jar later.",
            ["freeze"] = "The apparatus, run through chemical coolant. Chill it, freeze it, then hit it hard: frozen things break easily.",
            ["exo"] = "Hoarding bug leg joints, braced along your spine. It wants to carry everything home. So do you.",
            ["jar"] = "A pickle jar, emptied and blessed by R&D. It holds anything small enough and anything too tired to argue.",
            ["sporebomb"] = "A spore lizard's defensive puff, bottled. Breathe through your mouth.",
            ["slimetrap"] = "A thimble of hygrodere, spread thin. Enemies wade; you don't.",
            ["hook"] = "A snare flea's silk, wound on a spool. It wants to go up. Let it.",
            ["cloak"] = "Bracken hide, cured and hooded. While you wear it, things forget you were ever there.",
            ["stasis"] = "A coil-head's spring, wound tight and pointed upward. Don't look away from it either.",
            ["decoy"] = "A jester's music box, tuned to stop just before the last note.",
        };

        public static string For(string id) => Lore.TryGetValue(id, out var s) ? s : "";

        /// <summary>The specimen collection (TECH-TREE S7): which creatures you've researched, and samples taken.</summary>
        public static string Collection()
        {
            var sb = new System.Text.StringBuilder("COMPANY R&D: SPECIMEN COLLECTION\n\n");
            int have = 0;
            var kinds = Specimens.Kinds.Where(k => Rules.ItemOn(k.Item)).ToList();
            foreach (var k in kinds)
            {
                bool got = Store.S.SeenItems.Any(x => Catalog.Norm(x) == Catalog.Norm(k.Item));
                if (got) have++;
                sb.AppendLine($"[{(got ? "x" : " ")}] {(got || Plugin.Config2.Spoilers.Value ? k.Name : "???")}{(k.Big ? " (tissue sample)" : "")}");
            }
            sb.AppendLine($"\n{have}/{kinds.Count} researched." + (have == kinds.Count ? " A complete collection. The Company is mildly impressed." : ""));
            return sb.ToString();
        }
    }
}
