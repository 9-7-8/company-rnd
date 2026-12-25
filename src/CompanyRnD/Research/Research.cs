using System;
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
        /// due at the next deadline finished right after the quota screen, in orbit (research done days early,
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

        /// <summary>Is what this gear needs first unlocked? Needed gear that's turned off is skipped (what IT needs counts instead).
        /// A vanilla item's upgrades have no unlock: there it counts once any step of them is researched (the Elite
        /// Flashlight needs the Pro-flashlight upgrade).</summary>
        static bool RequirementMet(GearDef g)
        {
            var need = g.Requires;
            while (need != null && !Rules.On(need)) need = Catalog.Get(need)?.Requires;
            if (need == null) return true;
            var p = Store.S.Progress(need);
            if (Catalog.Get(need)?.Vanilla == null) return p.Unlocked;
            return p.EffectLevel > 1 || p.DurationLevel > 0 || p.CooldownLevel > 0 || p.YieldLevel > 0;
        }

        /// <summary>Can this project be researched right now? The one place that decides: the bench and the host both ask it.
        /// Caps compare what the gear really does (after the config's gains), so every cap can be reached at any gain.</summary>
        public static bool CanResearch(GearDef g, string track)
        {
            if (g == null || !Rules.On(g.Id)) return false;
            if (g.Id == "robot") return track == TrackId.Repair;
            var p = Store.S.Progress(g.Id);
            if (track == TrackId.Unlock) return g.Vanilla == null && !p.Unlocked && RequirementMet(g);
            if ((g.Vanilla == null && !p.Unlocked) || !Catalog.Has(g, track)) return false;
            switch (track)
            {
                case TrackId.Effect: return g.MaxEffect == 0 || Rules.Effect(g.Id, p.EffectLevel) < g.MaxEffect;
                // gear that takes store ammo stops at 21 uses a refill (GearUse.MaxAmmoSteps), never unlimited
                case TrackId.Duration: return g.Vanilla != null || Rules.Steps(g.Id, TrackId.Duration, p.DurationLevel) < (Ammo.TakesAmmo(g.Id) ? GearUse.MaxAmmoSteps : Permanent);
                case TrackId.Cooldown: return g.Vanilla != null || g.Battery > 0 || CooldownFor(g, p.CooldownLevel) > 1f;
                default: return PriceShare(g.Id, p.YieldLevel) > PriceFloor + 0.0001f; // price: until it reaches its floor
            }
        }

        public const int Permanent = 11; // duration steps after which gear lasts for good (or never runs out of uses)

        /// <summary>(The owner: "Instead of one purchase getting more armors, the price of one armor should
        /// just drop instead"): the "yield" track no longer gives more items per purchase; one purchase is always one item, and
        /// each level makes that item cheaper. A level is worth what it was before, per item: level n used to give 1 + n items
        /// for the price of one (default gain), so the price of one is now 1 / (1 + n) of the list price (50%, 33%, ...), which
        /// is how saves researched before keep what they paid for. Never under <see cref="PriceFloor"/>.</summary>
        public static float PriceShare(string gearId, int level) => Mathf.Max(PriceFloor, 1f / (1f + Rules.Steps(gearId, TrackId.Yield, level)));
        /// <summary>A third of the list price: what two levels give at the default gain, so a save researched up to level 2 pays
        /// exactly what each item used to cost it. Lower and the money side of "money buys gear" stops mattering: the
        /// cheapest gear would cost a few credits. Saves past level 2 (they paid a quarter or less per item) stop at a third.</summary>
        public const float PriceFloor = 1f / 3f;

        /// <summary>Seconds between uses of a usable item: 30% shorter per level, never under 1 s (TECH-TREE L3).</summary>
        public static float CooldownFor(GearDef g, int level) => Mathf.Max(1f, (g?.Cooldown ?? 10f) * Mathf.Pow(0.7f, Rules.Steps(g?.Id, TrackId.Cooldown, level)));

        /// <summary>Duration in words; usable gear counts uses instead.</summary>
        public static string DurationName(GearDef g, int level) =>
            g != null && g.Look != null && g.Battery <= 0 ? UsesName(g.Id, level) : QuotasName(Quotas(g?.Id, level));
        public static string UsesName(string gearId, int level) { int u = GearUse.UsesFor(gearId, level); return u == int.MaxValue ? "unlimited uses" : u == 1 ? "1 use" : $"{u} uses"; }

        /// <summary>How many quotas bought gear lasts: 0 = one moon, Permanent or more = for good.</summary>
        static int Quotas(string gearId, int level) => Rules.Whole(Rules.Steps(gearId, TrackId.Duration, level));
        static string QuotasName(int quotas) =>
            quotas <= 0 ? "one moon" : quotas == 1 ? "one quota" : quotas < Permanent ? $"{quotas} quotas" : "permanent";

        /// <summary>What one costs now: the list price, made cheaper by the price research.</summary>
        public static int Price(GearDef g, GearProgress p) => PriceAt(g, p, p.YieldLevel);
        static int PriceAt(GearDef g, GearProgress p, int priceLevel) =>
            Mathf.RoundToInt(ListPrice(g, p) * (Catalog.Has(g, TrackId.Yield) ? PriceShare(g.Id, priceLevel) : 1f));
        /// <summary>The price before the price research (longer-lasting gear costs more; the config's PriceMultiplier).</summary>
        public static float ListPrice(GearDef g, GearProgress p) =>
            g.BasePrice * (1 + 0.5f * Rules.Steps(g.Id, TrackId.Duration, p.DurationLevel)) * Rules.Current.Price;

        /// <summary>How many a production run makes: one per player in the lobby (TECH-TREE P1). The price research
        /// doesn't add to it (robots make gear for free, so a cheaper price changes nothing there).</summary>
        public static int Yield() => Mathf.Max(1, StartOfRound.Instance != null ? StartOfRound.Instance.connectedPlayersAmount + 1 : 1);
        public static int Yield(string gearId) => Yield();

        /// <summary>What researching this track changes, in plain words, now -> after (labels like
        /// "effect" didn't say what they meant). Also how many copies of the item it takes.</summary>
        public static string Explain(GearDef g, string track)
        {
            if (track == TrackId.Repair) return "Turns the broken robot into a new research robot";
            if (track == TrackId.Unlock) return Catalog.IsPassive(g) ? g.Effect + " Permanent for the whole crew once researched." : g.Effect;
            var p = Store.S.Progress(g.Id);
            int level, have;
            string label, unit = "";
            Func<int, string> at;
            switch (track)
            {
                case TrackId.Effect:
                    level = p.EffectLevel; have = p.EffectCopies; label = "";
                    string At(int l) => g.DescribeLevel != null ? g.DescribeLevel(Rules.Effect(g.Id, l)) : "";
                    if (g.Vanilla != null && (At(level) == "" || At(level) == g.Effect)) { label = g.Effect + " "; at = l => $"level {l}"; }
                    else at = At;
                    break;
                case TrackId.Duration:
                    level = p.DurationLevel; have = p.DurationCopies;
                    if (g.Id == "v_shotgun") { label = "Shells it holds: "; at = l => VanillaUpgrades.Shells(l).ToString(); }
                    else if (g.Vanilla != null) { label = "Battery, fuel or contents last (times as long): "; at = l => $"{VanillaUpgrades.Lasts(g, l):0.##}x"; }
                    else if (g.Look != null) { label = Ammo.TakesAmmo(g.Id) ? "Uses per refill: " : "Uses per charge: "; at = l => UsesName(g.Id, l); }
                    else { label = "How long it lasts: "; at = l => DurationName(g, l); }
                    break;
                case TrackId.Yield:
                    level = p.YieldLevel; have = p.YieldCopies;
                    // "Armor: 60 -> 45 credits", one item per purchase
                    label = $"{g.Name} price: "; unit = " credits"; at = l => PriceAt(g, p, l).ToString();
                    break;
                case TrackId.Cooldown:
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
            string text = steps == 1 ? $"{label}{now} -> {at(level + 1)}{unit}"
                : steps < 50 ? $"{label}{now} -> {at(level + steps)}{unit} after {steps} steps"
                : $"{label}{now}{unit} (a very small step)";
            int need = CopiesNeeded(g.Id, track, track == TrackId.Effect ? level : level + 1);
            return need > 1 ? $"{text} ({have}/{need} copies so far)" : text;
        }

        public static string TrackName(string t) => t == TrackId.Unlock ? "unlock" : t == TrackId.Effect ? "improve effect" : t == TrackId.Repair ? "repair"
            : t == TrackId.Yield ? "lower price" : t == TrackId.Cooldown ? "improve cooldown" : "improve duration";
    }
}
