using System;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>Host-side rules: research timing, completion, buying, firing.</summary>
    internal static partial class Research
    {
        public const string CompanyScene = "CompanyBuilding";

        public static int QuotaIndex => TimeOfDay.Instance != null ? TimeOfDay.Instance.timesFulfilledQuota : 0;
        /// <summary>Is today the deadline (100% buying) day? The game's day count isn't updated when a new quota starts: it
        /// stays at 0 until the next day ends, while the time left already reads several days. Without the time check, things
        /// due at the next deadline finished right after the quota screen, in orbit (2026-12-04: research done days early,
        /// with nobody at the robot to see it).</summary>
        public static bool IsDeadlineDay => TimeOfDay.Instance != null && TimeOfDay.Instance.daysUntilDeadline <= 0
            && TimeOfDay.Instance.timeUntilDeadline < TimeOfDay.Instance.totalTime;
        public static bool AtCompany => StartOfRound.Instance?.currentLevel != null && StartOfRound.Instance.currentLevel.sceneName == CompanyScene;

        /// <summary>The quota whose deadline (100% buying) day ends something that starts now and lasts n quotas.
        /// Started on a deadline day, it runs to the next deadline; started mid-quota, to this quota's deadline.</summary>
        public static int FinishQuotaFor(int quotas) => QuotaIndex + quotas - 1 + (IsDeadlineDay ? 1 : 0);

        public static bool QuotaReached(int finishQuota) =>
            QuotaIndex > finishQuota || (QuotaIndex == finishQuota && IsDeadlineDay);

        /// <summary>Pieces of scrap one step of an upgrade path takes (its own cost curve, or the shared one).</summary>
        public static int CopiesNeeded(string gearId, string track, int step) =>
            Mathf.Max(1, Mathf.RoundToInt(Mathf.Min(1e6f, Mathf.Pow(Mathf.Max(1f, Rules.Curve(gearId, track)), step - 1))));

        /// <summary>Is what this gear needs first unlocked? Needed gear that's turned off is skipped (what IT needs counts instead).</summary>
        static bool RequirementMet(GearDef g)
        {
            var need = g.Requires;
            while (need != null && !Rules.On(need)) need = Catalog.Get(need)?.Requires;
            return need == null || Store.S.Progress(need).Unlocked;
        }

        /// <summary>Can this project be researched right now? The one place that decides: the bench and the host both ask it.
        /// Caps compare what the gear really does (after the config's gains), so every cap can be reached at any gain.</summary>
        public static bool CanResearch(GearDef g, string track)
        {
            if (g == null || !Rules.On(g.Id)) return false;
            if (g.Id == "robot") return track == "repair";
            var p = Store.S.Progress(g.Id);
            if (track == "unlock") return g.Vanilla == null && !p.Unlocked && RequirementMet(g);
            if ((g.Vanilla == null && !p.Unlocked) || !Catalog.Has(g, track)) return false;
            switch (track)
            {
                case "effect": return g.MaxEffect == 0 || Rules.Effect(g.Id, p.EffectLevel) < g.MaxEffect;
                case "duration": return g.Vanilla != null || Rules.Steps(g.Id, "duration", p.DurationLevel) < Permanent;
                case "cooldown": return g.Vanilla != null || g.Battery > 0 || CooldownFor(g, p.CooldownLevel) > 1f;
                default: return true; // yield: no cap, each step just costs more
            }
        }

        public const int Permanent = 11; // duration steps after which gear lasts for good (or never runs out of uses)

        /// <summary>How many come at a time when ordering usable gear (or ready-made items).</summary>
        public static int AtATime(GearDef g, GearProgress p) => 1 + ExtraYield(g.Id, p.YieldLevel);
        static int ExtraYield(string gearId, int level) => Rules.Whole(Rules.Steps(gearId, "yield", level));

        /// <summary>Seconds between uses of a usable item: 30% shorter per level, never under 1 s (TECH-TREE L3).</summary>
        public static float CooldownFor(GearDef g, int level) => Mathf.Max(1f, (g?.Cooldown ?? 10f) * Mathf.Pow(0.7f, Rules.Steps(g?.Id, "cooldown", level)));

        /// <summary>Duration in words; usable gear counts uses instead.</summary>
        public static string DurationName(GearDef g, int level) =>
            g != null && g.Look != null && g.Battery <= 0 ? UsesName(g.Id, level) : QuotasName(Quotas(g?.Id, level));
        public static string UsesName(string gearId, int level) { int u = GearUse.UsesFor(gearId, level); return u == int.MaxValue ? "unlimited uses" : u == 1 ? "1 use" : $"{u} uses"; }

        /// <summary>How many quotas bought gear lasts: 0 = one moon, Permanent or more = for good.</summary>
        static int Quotas(string gearId, int level) => Rules.Whole(Rules.Steps(gearId, "duration", level));
        static string QuotasName(int quotas) =>
            quotas <= 0 ? "one moon" : quotas == 1 ? "one quota" : quotas < Permanent ? $"{quotas} quotas" : "permanent";

        public static int Price(GearDef g, GearProgress p) =>
            Mathf.RoundToInt(g.BasePrice * (1 + 0.5f * Rules.Steps(g.Id, "duration", p.DurationLevel)) * Rules.Current.Price
                * (Rules.IsGlobal(g.Id) ? Rules.GlobalPriceNow : 1f));

        /// <summary>Host, when the ship lands or goes into orbit: count the players, for the price of Global upgrades.</summary>
        public static void CountPlayers()
        {
            if (!Net.IsHost || StartOfRound.Instance == null) return;
            int n = StartOfRound.Instance.connectedPlayersAmount + 1;
            TestLog.Log("SHOP", $"players_counted={n} before={Store.S.PricePlayers}");
            if (n == Store.S.PricePlayers) return;
            Store.S.PricePlayers = n;
            Store.Save(); Net.BroadcastState();
        }

        /// <summary>How many a production run makes: one per player in the lobby (TECH-TREE P1).</summary>
        public static int Yield() => Mathf.Max(1, StartOfRound.Instance != null ? StartOfRound.Instance.connectedPlayersAmount + 1 : 1);
        public static int Yield(string gearId) { var g = Catalog.Get(gearId); return Yield() + (g != null && Catalog.Has(g, "yield") ? ExtraYield(gearId, Store.S.Progress(gearId).YieldLevel) : 0); }

        /// <summary>What researching this track changes, in plain words, now -> after (the user, 2026-11-27: labels like
        /// "effect" didn't say what they meant). Also how many copies of the item it takes.</summary>
        public static string Explain(GearDef g, string track)
        {
            if (track == "repair") return "Turns the broken robot into a new research robot";
            if (track == "unlock") return g.Effect;
            var p = Store.S.Progress(g.Id);
            int level, have;
            string label;
            Func<int, string> at;
            switch (track)
            {
                case "effect":
                    level = p.EffectLevel; have = p.EffectCopies; label = "";
                    string At(int l) => g.DescribeLevel != null ? g.DescribeLevel(Rules.Effect(g.Id, l)) : "";
                    if (g.Vanilla != null && (At(level) == "" || At(level) == g.Effect)) { label = g.Effect + " "; at = l => $"level {l}"; }
                    else at = At;
                    break;
                case "duration":
                    level = p.DurationLevel; have = p.DurationCopies;
                    if (g.Id == "v_shotgun") { label = "Shells it holds: "; at = l => VanillaUpgrades.Shells(l).ToString(); }
                    else if (g.Vanilla != null) { label = "Battery, fuel or contents last (times as long): "; at = l => $"{VanillaUpgrades.Lasts(g, l):0.##}x"; }
                    else if (g.Look != null) { label = "Uses per item: "; at = l => UsesName(g.Id, l); }
                    else { label = "How long it lasts once bought: "; at = l => DurationName(g, l); }
                    break;
                case "yield":
                    level = p.YieldLevel; have = p.YieldCopies;
                    label = "How many you get per purchase or production run: "; at = l => (1 + ExtraYield(g.Id, l)).ToString();
                    break;
                case "cooldown":
                    level = p.CooldownLevel; have = p.CooldownCopies;
                    if (g.Battery > 0) { label = "Shots per battery charge: "; at = l => Weapons.Shots(g, l).ToString(); }
                    else if (g.Vanilla != null) { label = "How much faster it swings, reloads or works: "; at = l => $"{100 * (1 - VanillaUpgrades.TimeShare(g, l)):0.#}%"; }
                    else { label = "Wait between uses: "; at = l => $"{CooldownFor(g, l):0.##} s"; }
                    break;
                default: return "";
            }
            string now = at(level);
            // with a small gain, a step can change nothing you'd notice yet: say how many it takes
            int steps = 1;
            while (steps < 50 && at(level + steps) == now) steps++;
            string text = steps == 1 ? $"{label}{now} -> {at(level + 1)}"
                : steps < 50 ? $"{label}{now} -> {at(level + steps)} after {steps} steps"
                : $"{label}{now} (a very small step)";
            int need = CopiesNeeded(g.Id, track, track == "effect" ? level : level + 1);
            return need > 1 ? $"{text} ({have}/{need} copies so far)" : text;
        }

        public static string TrackName(string t) => t == "unlock" ? "unlock" : t == "effect" ? "improve effect" : t == "repair" ? "repair"
            : t == "yield" ? "improve yield" : t == "cooldown" ? "improve cooldown" : "improve duration";
    }
}
