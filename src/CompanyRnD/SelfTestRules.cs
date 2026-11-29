using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using BepInEx.Configuration;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>The self-test's checks of the per-item config. They change the real config entries while the game runs (so
    /// the whole way from a setting to what it does is covered), then put the settings and the research back.</summary>
    internal static partial class SelfTest
    {
        static readonly List<Action> undo = new List<Action>();

        static void Set<T>(string section, string key, T value)
        {
            if (!Rules.File.TryGetEntry<T>(section, key, out var e)) throw new Exception($"no setting [{section}] {key}");
            var was = e.Value;
            undo.Add(() => e.Value = was);
            e.Value = value;
        }
        static void SetFor<T>(string id, string key, T value) => Set(Rules.SectionFor(Catalog.Get(id)), key, value);

        static void UndoSettings()
        {
            for (int i = undo.Count - 1; i >= 0; i--) undo[i]();
            undo.Clear();
        }

        /// <summary>A check that changes settings: they're put back whatever happens.</summary>
        static void CheckWith(string name, Func<string> test)
        {
            Check(name, () => { try { return test(); } finally { UndoSettings(); } });
        }

        static string Want(string what, float got, float want) => Mathf.Abs(got - want) < 0.001f ? null : $"{what} is {got}, expected {want}";
        static string Same(string what, string got, string want) => got == want ? null : $"{what} says \"{got}\", expected \"{want}\"";
        static string First(params string[] problems) => problems.FirstOrDefault(p => p != null);

        static IEnumerator RulesFlow()
        {
            var snapshot = Store.ToJson();
            var S = Store.S;
            string basis = Rules.ToJson();

            Check("config: every item and upgrade path has its settings", () =>
            {
                foreach (var g in Catalog.Gear)
                {
                    var sec = Rules.SectionFor(g);
                    if (!Rules.File.TryGetEntry<bool>(sec, "Enabled", out _)) return $"[{sec}] has no Enabled";
                    if (Rules.File.TryGetEntry<GearScope>(sec, "Scope", out _) != Kits.Passive.Contains(g)) return $"[{sec}] {(Kits.Passive.Contains(g) ? "has no Scope" : "shouldn't have a Scope")}";
                    foreach (var t in Rules.ConfigTracks(g))
                    {
                        var n = char.ToUpperInvariant(t[0]) + t.Substring(1);
                        if (!Rules.File.TryGetEntry<float>(sec, n + "Gain", out _) || !Rules.File.TryGetEntry<float>(sec, n + "CostCurve", out _)) return $"[{sec}] is missing {n} settings";
                    }
                }
                int dupes = Catalog.Gear.GroupBy(Rules.SectionFor).Count(x => x.Count() > 1);
                return dupes == 0 ? null : $"{dupes} items share a section";
            });

            Check("config: the defaults change nothing", () => First(
                Want("items off", Rules.Current.OffGear.Count + Rules.Current.OffItems.Count, 0),
                Want("changed gains and costs", Rules.Current.Gain.Count + Rules.Current.Cost.Count, 0),
                Want("plating level 3", Rules.Effect("plating", 3), 3),
                Want("recall level 5 (caps at 2)", Rules.Effect("recall", 5), 2),
                Want("copies for step 4", Research.CopiesNeeded("plating", "effect", 4), 8),
                Want("lidar uses at duration 2", GearUse.UsesFor("lidar", 2), 5),
                Want("lidar uses at duration 11", GearUse.UsesFor("lidar", 11), int.MaxValue),
                Want("lidar wait at cooldown 1", Research.CooldownFor(Catalog.Get("lidar"), 1), 10.5f),
                Want("shotgun shells at duration 2", VanillaUpgrades.Shells(2), 4),
                Want("flashlight lasts at duration 2", VanillaUpgrades.Lasts(Catalog.Get("v_flashlight"), 2), 2)));

            CheckWith("config: gear that's off can't be researched, bought, made or felt", () =>
            {
                var g = Catalog.Get("plating");
                var p = S.Progress("plating"); p.Unlocked = true;
                var list = S.EffectsOf(MyKey);
                list.Add(new ActiveEffect { GearId = "plating", Level = 2, Permanent = true });
                if (Effects.LevelOf(P, "plating") != 2f) return "the effect wasn't there to begin with";
                if (!Catalog.GearFedBy("Metal sheet").Contains(g)) return "metal sheets didn't feed it to begin with";
                SetFor("plating", "Enabled", false);
                var term = UnityEngine.Object.FindObjectOfType<Terminal>();
                int credits = term.groupCredits = 5000;
                int ordered = Delivery.Orders.Count;
                Research.Handle(new Request { Type = "buy", GearId = "plating", Value = 1, Slot = Research.Price(g, p) }, Me);
                Research.Handle(new Request { Type = "make", Robot = 0, GearId = "plating" }, Me);
                bool making = S.Robots[0].Making != null;
                Research.Handle(new Request { Type = "start", Robot = 0, GearId = "plating", Track = "effect", Item = "Metal sheet", Value = 1 }, Me);
                bool researching = S.Robots[0].Current != null;
                S.Robots[0].Making = null; S.Robots[0].Current = null;
                var problem = First(
                    Want("credits after trying to buy", term.groupCredits, credits),
                    Want("orders after trying to buy", Delivery.Orders.Count, ordered),
                    making ? "a robot started making it" : null,
                    researching ? "a robot started researching it" : null,
                    Want("its effect", Effects.LevelOf(P, "plating"), 0),
                    Catalog.GearFedBy("Metal sheet").Contains(g) ? "metal sheets still feed it" : null);
                if (problem != null) return problem;
                SetFor("plating", "Enabled", true);
                return First(Want("its effect once it's back on", Effects.LevelOf(P, "plating"), 2), p.Unlocked ? null : "the research was lost");
            });

            CheckWith("config: gear that's off can't be used", () =>
            {
                var it = SpawnGear("lidar");
                if (it == null) return "the LIDAR didn't spawn";
                try
                {
                    SetFor("lidar", "Enabled", false);
                    it.NextUse = 0f; GearUse.Use(it);
                    if (it.NextUse > 0f) return "it still worked";
                    SetFor("lidar", "Enabled", true);
                    GearUse.Use(it);
                    return it.NextUse > 0f ? null : "it didn't work once it was back on";
                }
                finally { Drop(it); }
            });

            CheckWith("config: needing gear that's off doesn't block what comes after it", () =>
            {
                S.Progress("arc").Unlocked = false; S.Progress("shrink").Unlocked = false;
                if (Research.CanResearch(Catalog.Get("shrink"), "unlock")) return "the Shrink Ray didn't need the Arc Rifle to begin with";
                SetFor("arc", "Enabled", false);
                return Research.CanResearch(Catalog.Get("shrink"), "unlock") ? null : "the Shrink Ray can't be unlocked";
            });

            CheckWith("config: gains change what each level gives", () =>
            {
                SetFor("plating", "EffectGain", 2f);
                SetFor("lidar", "DurationGain", 0.5f);
                SetFor("lidar", "CooldownGain", 2f);
                SetFor("lidar", "YieldGain", 3f);
                SetFor("v_shotgun", "DurationGain", 2f);
                return First(
                    Want("plating level 1 at gain 2", Rules.Effect("plating", 1), 1),
                    Want("plating level 3 at gain 2", Rules.Effect("plating", 3), 5),
                    Want("hushed level 3 (untouched)", Rules.Effect("hushed", 3), 3),
                    Want("lidar uses at duration 1, gain 0.5", GearUse.UsesFor("lidar", 1), 2),
                    Want("lidar wait at cooldown 1, gain 2", Research.CooldownFor(Catalog.Get("lidar"), 1), 7.35f),
                    Want("lidars at a time at yield 1, gain 3", Research.AtATime(Catalog.Get("lidar"), new GearProgress { YieldLevel = 1 }), 4),
                    Want("shotgun shells at duration 2, gain 2", VanillaUpgrades.Shells(2), 6));
            });

            CheckWith("config: caps can be reached at any gain", () =>
            {
                var g = Catalog.Get("recall"); var p = S.Progress("recall"); p.Unlocked = true;
                SetFor("recall", "EffectGain", 0.5f);
                p.EffectLevel = 2; if (!Research.CanResearch(g, "effect")) return "recall stopped at 1.5 of 2";
                p.EffectLevel = 3; if (Research.CanResearch(g, "effect") || Rules.Effect("recall", 3) != 2f) return $"recall level 3 gives {Rules.Effect("recall", 3)}, still improvable={Research.CanResearch(g, "effect")}";
                var f = Catalog.Get("featherfall"); var fp = S.Progress("featherfall"); fp.Unlocked = true;
                SetFor("featherfall", "EffectGain", 0.1f);
                fp.EffectLevel = 41; // 40 tenths above 1: exactly 5
                return First(Want("featherfall level 41 at gain 0.1", Rules.Effect("featherfall", 41), 5),
                    Want("fall damage there", Effects.FeatherfallMult(Rules.Effect("featherfall", 41)), 0),
                    Research.CanResearch(f, "effect") ? "featherfall can still be improved" : null);
            });

            CheckWith("config: a gain of 0 turns one upgrade path off", () =>
            {
                var g = Catalog.Get("plating"); S.Progress("plating").Unlocked = true;
                SetFor("plating", "EffectGain", 0f);
                return First(Research.CanResearch(g, "effect") ? "the effect path is still there" : null,
                    Research.CanResearch(g, "duration") ? null : "the duration path went too",
                    Want("plating level 4 at gain 0", Rules.Effect("plating", 4), 1));
            });

            CheckWith("config: each upgrade path can have its own cost", () =>
            {
                SetFor("plating", "EffectCostCurve", 3f);
                SetFor("hushed", "EffectCostCurve", 100f);
                var first = First(
                    Want("plating effect step 3 at curve 3", Research.CopiesNeeded("plating", "effect", 3), 9),
                    Want("plating duration step 3 (shared curve)", Research.CopiesNeeded("plating", "duration", 3), 4),
                    Want("a huge step (capped, not wrapped round)", Research.CopiesNeeded("hushed", "effect", 30), 1000000));
                if (first != null) return first;
                Set("Balance", "CostCurveBase", 1f);
                if (Research.CopiesNeeded("plating", "duration", 5) != 1) return "the shared curve isn't used";
                // and for real: at curve 3, level 2 -> 3 takes three pieces
                var p = S.Progress("plating"); p.Unlocked = true; p.EffectLevel = 2; p.EffectCopies = 0;
                for (int i = 1; i <= 3; i++)
                {
                    Research.Handle(new Request { Type = "start", Robot = 0, GearId = "plating", Track = "effect", Item = "Metal sheet", Value = 1 }, Me);
                    if (S.Robots[0].Current == null) return $"piece {i} wasn't accepted";
                    Finish(0);
                    if (p.EffectLevel != (i < 3 ? 2 : 3)) return $"level {p.EffectLevel} after {i} piece(s)";
                }
                return null;
            });

            CheckWith("config: vanilla upgrades can be turned off", () =>
            {
                var p = S.Progress("v_shovel"); p.EffectLevel = 4; p.CooldownLevel = 2;
                if (VanillaUpgrades.EffectLevel("v_shovel") != 4f) return "the shovel wasn't upgraded to begin with";
                SetFor("v_shovel", "Enabled", false);
                return First(Want("shovel strength", VanillaUpgrades.EffectLevel("v_shovel"), 1), Want("shovel swing time", VanillaUpgrades.TimeShare("v_shovel"), 1),
                    Catalog.GearFedBy("Shovel").Any(g => g.Id == "v_shovel") ? "a shovel can still be researched" : null);
            });

            // batteries are changed on the shared item every 2 s: one that's turned off has to go back to normal
            var torch = StartOfRound.Instance.allItemsList.itemsList.First(i => i != null && i.itemName == "Flashlight");
            float normal = torch.batteryUsage / VanillaUpgrades.Lasts("v_flashlight");
            S.Progress("v_flashlight").DurationLevel = 2;
            yield return new WaitForSecondsRealtime(3f);
            float upgraded = torch.batteryUsage;
            string threw = null;
            try { SetFor("v_flashlight", "Enabled", false); } catch (Exception e) { threw = e.Message; }
            yield return new WaitForSecondsRealtime(3f);
            float off = torch.batteryUsage;
            UndoSettings();
            Check("config: a battery upgrade that's turned off wears off", () => threw ?? First(Want("upgraded battery", upgraded, normal * 2), Want("battery once off", off, normal)));

            CheckWith("config: scrap that's off doesn't spawn, and comes back", () =>
            {
                int Total(string item) => StartOfRound.Instance.levels.Where(l => l?.spawnableScrap != null).SelectMany(l => l.spawnableScrap).Where(x => x?.spawnableItem?.itemName == item).Sum(x => x.rarity);
                var names = new[] { BrokenRobotItem.ItemName, UsableItems.CoreName, UsableItems.ThrusterName };
                var before = names.Select(Total).ToArray();
                if (before.Any(x => x <= 0)) return "they didn't spawn to begin with: " + string.Join(", ", before);
                foreach (var n in names) Set("Scrap and specimens", n, false);
                if (names.Any(n => Total(n) != 0)) return "still on a moon's list: " + string.Join(", ", names.Where(n => Total(n) != 0));
                UndoSettings();
                var after = names.Select(Total).ToArray();
                return before.SequenceEqual(after) ? null : $"before {string.Join(", ", before)}, after {string.Join(", ", after)}";
            });

            CheckWith("config: each passive upgrade can be individual or global", () =>
            {
                var gear = Kits.Passive.ToList();
                foreach (var g in gear)
                {
                    foreach (var l in S.Players.Values) l.RemoveAll(e => e.GearId == g.Id);
                    var p = S.Progress(g.Id); p.Unlocked = true; p.EffectLevel = 1; p.DurationLevel = 0;
                    S.EffectsOf("self-test crewmate").Add(new ActiveEffect { GearId = g.Id, Level = 2, Permanent = true });
                    bool Shown() => EffectsHud.Lines(P).Any(x => x.StartsWith(g.Name + " (crew)"));
                    string Individual(string when) => Effects.LevelOf(P, g.Id) != 0f ? $"{g.Id}: {when}, a crewmate's works for you" : Shown() ? $"{g.Id}: {when}, it's on your effects list"
                        : !Research.WouldImprove(MyKey, g) ? $"{g.Id}: {when}, you can't turn on your own" : null;
                    var problem = Individual("individual");
                    if (problem != null) return problem;
                    SetFor(g.Id, "Scope", GearScope.Global);
                    if (Effects.LevelOf(P, g.Id) != Rules.Effect(g.Id, 2)) return $"{g.Id}: global, a crewmate's doesn't work for you";
                    if (!Shown()) return $"{g.Id}: global, it's not on your effects list";
                    if (Research.WouldImprove(MyKey, g)) return $"{g.Id}: global, you could waste a kit";
                    if (gear.Any(o => o != g && Rules.IsGlobal(o.Id))) return $"{g.Id}: it made other gear global too";
                    // a robot's spare stays on its bench
                    S.Robots[0].Ready[g.Id] = 1;
                    Research.Handle(new Request { Type = "take", Robot = 0, GearId = g.Id, Player = MyKey }, Me);
                    if (!S.Robots[0].Ready.TryGetValue(g.Id, out var left) || left != 1) return $"{g.Id}: global, a robot's spare was wasted";
                    S.Robots[0].Ready.Remove(g.Id);
                    SetFor(g.Id, "Scope", GearScope.Individual);
                    problem = Individual("individual again");
                    if (problem != null) return problem;
                    if (!S.EffectsOf("self-test crewmate").Any(e => e.GearId == g.Id)) return $"{g.Id}: switching lost the crewmate's effect";
                }
                return null;
            });

            Check("config: reads every kind of GlobalPriceMultiplier", () =>
            {
                string Read(string text, bool ok, float number, bool perPlayer) =>
                    Rules.ReadMultiplier(text, out var gotN, out var gotP) == ok && Mathf.Abs(gotN - number) < 0.001f && gotP == perPlayer
                        ? null : $"\"{text}\" gave {gotN}{(gotP ? "n" : "")}";
                return First(Read("n", true, 1, true), Read(" N ", true, 1, true), Read("2", true, 2, false), Read("1.5", true, 1.5f, false), Read("0", true, 0, false),
                    Read("0.5n", true, 0.5f, true), Read("0.5 * n", true, 0.5f, true), Read("n*2", true, 2, true),
                    Read("", false, 1, true), Read("lots", false, 1, true), Read("-2", false, 1, true), Read("NaN", false, 1, true), Read("nn", false, 1, true), Read("1,5", false, 1, true));
            });

            CheckWith("config: global upgrades cost more, and only them", () =>
            {
                var g = Catalog.Get("hushed"); var other = Catalog.Get("plating");
                int players = S.PricePlayers;
                try
                {
                    var p = S.Progress("hushed"); p.Unlocked = true; p.DurationLevel = 0;
                    var q = S.Progress("plating"); q.Unlocked = true; q.DurationLevel = 0;
                    S.PricePlayers = 4;
                    Set("Balance", "GlobalPriceMultiplier", "n");
                    string Prices(string when, int want, int wantOther) => First(Want($"{when}: Hushed Steps", Research.Price(g, p), want), Want($"{when}: Plating", Research.Price(other, q), wantOther),
                        Want($"{when}: Hushed Steps in the store", Shop.Entries().First(e => e.Id == "hushed").Price, want));
                    var problem = Prices("individual", 50, 60);
                    SetFor("hushed", "Scope", GearScope.Global);
                    problem = problem ?? Prices("n, 4 players", 200, 60);
                    Set("Balance", "GlobalPriceMultiplier", "0.5n"); problem = problem ?? Prices("0.5n", 100, 60);
                    Set("Balance", "GlobalPriceMultiplier", "3"); problem = problem ?? Prices("3", 150, 60);
                    Set("Balance", "GlobalPriceMultiplier", "n"); Set("Balance", "PriceMultiplier", 2f); problem = problem ?? Prices("with PriceMultiplier 2", 400, 120);
                    Research.CountPlayers();
                    return problem ?? Want("players counted", S.PricePlayers, StartOfRound.Instance.connectedPlayersAmount + 1) ?? Prices("counted again, 1 player", 100, 120);
                }
                finally { S.PricePlayers = players; }
            });

            CheckWith("config: what a client receives matches the host", () =>
            {
                Set("Balance", "PriceMultiplier", 3f); Set("Balance", "GlobalPriceMultiplier", "0.5n");
                SetFor("hushed", "Scope", GearScope.Global);
                SetFor("plating", "Enabled", false); SetFor("lidar", "YieldGain", 2.5f); SetFor("hushed", "EffectCostCurve", 4f);
                Set("Scrap and specimens", Specimens.ItemOf("jester"), false); Set("Balance", "CostCurveBase", 1.5f);
                var sent = Rules.ToJson();
                Rules.Use(new RuleSet()); // a client before the host's rules arrive
                if (!Rules.On("plating")) return "a client doesn't start from the defaults";
                Rules.FromJson(sent);
                return First(Rules.ToJson() == sent ? null : "it changed on the way", Rules.On("plating") ? "plating is on" : null, Rules.IsGlobal("hushed") ? null : "hushed isn't global",
                    Want("price multiplier", Rules.Current.Price, 3), Want("global price", Rules.Current.GlobalPrice, 0.5f), Rules.Current.GlobalPerPlayer ? null : "the global price isn't per player",
                    Want("lidar yield gain", Rules.Gain("lidar", "yield"), 2.5f), Want("hushed cost", Rules.Curve("hushed", "effect"), 4), Want("shared curve", Rules.Curve("plating", "duration"), 1.5f),
                    Rules.ItemOn(Specimens.ItemOf("jester")) ? "jester specimens are on" : null);
            });

            CheckWith("config: every description reads properly at odd gains", () =>
            {
                foreach (var g in Catalog.Gear)
                    foreach (var t in Rules.ConfigTracks(g)) SetFor(g.Id, char.ToUpperInvariant(t[0]) + t.Substring(1) + "Gain", 0.37f);
                foreach (var g in Catalog.Gear.Where(x => x.Id != "robot"))
                    for (int level = 1; level <= 6; level++)
                    {
                        var p = S.Progress(g.Id);
                        p.Unlocked = true; p.EffectLevel = level; p.DurationLevel = p.YieldLevel = p.CooldownLevel = level - 1;
                        var texts = Rules.ConfigTracks(g).Select(t => Research.Explain(g, t)).Append(Catalog.Summary(g, p));
                        var bad = texts.FirstOrDefault(x => string.IsNullOrEmpty(x) || Regex.IsMatch(x, @"\d\.\d{3,}|NaN|Infinity|E[+-]\d"));
                        if (bad != null) return $"{g.Id} level {level}: \"{bad}\"";
                    }
                Note("example: " + Research.Explain(Catalog.Get("lidar"), "yield"));
                return null;
            });

            UndoSettings();
            Store.FromJson(snapshot); Store.Save();
            Check("config: all settings were put back", () => Rules.ToJson() == basis ? null : $"left over: {Rules.ToJson()}");
        }
    }
}
