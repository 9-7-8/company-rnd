using UnityEngine;

namespace CompanyRnD
{
    /// <summary>What each effect on the effects list means for the player, in one short line under it (5eu, 2026-12-07):
    /// what changes for you, at the level you have it, and what to watch for when it ends. Numbers come from the same
    /// formulas the effects use (each gear's DescribeLevel), so they can't drift apart.</summary>
    internal static class EffectText
    {
        static string Level(string gearId, float level)
        {
            var g = Catalog.Get(gearId);
            if (g?.DescribeLevel == null || level <= 0f) return null;
            var s = g.DescribeLevel(level);
            return string.IsNullOrEmpty(s) ? null : s;
        }

        static string With(string text, string level) => level == null ? text : $"{text} ({level})";

        /// <summary>Researched passive upgrades: always on for the whole crew.</summary>
        public static string Passive(GearDef g, float level, bool off)
        {
            string lv = Level(g.Id, level);
            switch (g.Id)
            {
                case "featherfall": return With("Falls hurt you less", lv) + ". Long drops are safer.";
                case "plating": return With("Every hit hurts you less", lv) + ": enemies, traps and falls.";
                case "hushed": return With("Enemies notice your noise from less far", lv) + ". Easier to sneak past.";
                case "lowprofile": return With("Enemies spot you from less far", lv) + ". Easier to slip by.";
                case "headlamp":
                    var key = Plugin.Config2.HeadlampKey.Value.ToUpperInvariant();
                    return off ? $"Your helmet light is off. Turn on : [{key}]"
                               : With("A light on your helmet, hands free", lv) + $". Turn off : [{key}]";
                case "wayfinder": return With("A compass bar at the top of the screen points the way out", lv) + ".";
                case "fogvision": return With("You see further through fog", lv) + ".";
                case "exo": return With("What you carry weighs you down less", lv) + ".";
                case "floatvest": return With("In water you sink and run out of air more slowly", lv) + ".";
                default: return With(g.Effect?.TrimEnd('.') ?? "", lv) + ".";
            }
        }

        /// <summary>Short effects you started: what they do while the timer runs, and what happens when it ends.</summary>
        public static string Short(string id, float level)
        {
            string lv = Level(id == "sporebomb cover" ? "sporebomb" : id, level);
            switch (id)
            {
                case "stim": return With("Full stamina and faster running", lv) + ". Normal speed when it ends.";
                case "jammer": return With("Turrets and mines near where you used it are off", lv) + ". They switch back on when it ends.";
                case "lidar": return With("Glowing dots outline the walls and rooms around you", lv) + ". They're gone when it ends.";
                case "cloak": return "Enemies can't see you. They can again when it ends.";
                case "sporebomb cover": return "You're inside a spore cloud: enemies can't see anyone in it. Step out and they can.";
                default:
                    var g = Catalog.Get(id);
                    return g?.Effect == null ? null : With(g.Effect.TrimEnd('.'), lv) + ".";
            }
        }
    }
}
