using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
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
                foreach (var g in Catalog.Gear.Where(x => !OtherMods.Foreign.Contains(x.Id))) // other mods' projects come after the settings file
                {
                    var sec = Rules.SectionFor(g);
                    if (!Rules.File.TryGetEntry<bool>(sec, "Enabled", out _)) return $"[{sec}] has no Enabled";
                    // passives are permanent once researched: no Scope and no duration path any more
                    if (Kits.Passive.Contains(g) && (Rules.File.TryGetEntry<string>(sec, "Scope", out _) || Rules.File.TryGetEntry<float>(sec, "DurationGain", out _))) return $"[{sec}] still has a Scope or DurationGain setting";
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
                // other mods' projects (their own settings decide) and projects another mod turned off or hid don't count
                Want("items off", Rules.Current.OffGear.Count(id => !OtherMods.Foreign.Contains(id) && !Rules.OffByAMod(id)) + Rules.Current.OffItems.Count, 0),
                Want("changed gains and costs", Rules.Current.Gain.Count + Rules.Current.Cost.Count, 0),
                Want("plating level 3", Rules.Effect("plating", 3), 3),
                Want("recall level 5 (caps at 2)", Rules.Effect("recall", 5), 2),
                Want("copies for step 4", Research.CopiesNeeded("plating", TrackId.Effect, 4), 8),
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
                Research.Handle(new Request { Type = "start", Robot = 0, GearId = "plating", Track = TrackId.Effect, Item = "Metal sheet", Value = 1 }, Me);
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
                if (Research.CanResearch(Catalog.Get("shrink"), TrackId.Unlock)) return "the Shrink Ray didn't need the Arc Rifle to begin with";
                SetFor("arc", "Enabled", false);
                return Research.CanResearch(Catalog.Get("shrink"), TrackId.Unlock) ? null : "the Shrink Ray can't be unlocked";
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
                    Want("lidar price share at price level 1, gain 3 (stops at the floor)", Research.PriceShare("lidar", 1), Research.PriceFloor),
                    Want("flare price share at price level 1 (normal gain)", Research.PriceShare("flare", 1), 0.5f),
                    Want("flare price share at price level 5 (floor)", Research.PriceShare("flare", 5), 1f / 3f),
                    FlareStopsAtFloor(),
                    Want("shotgun shells at duration 2, gain 2", VanillaUpgrades.Shells(2), 6));
            });

            // unlocked here, whatever the save had (a locked Flare Pack can't be researched at all, so the old check
            // failed on a save where it wasn't unlocked yet)
            string FlareStopsAtFloor()
            {
                var g = Catalog.Get("flare"); var p = S.Progress("flare");
                bool unlocked = p.Unlocked; int was = p.YieldLevel;
                try
                {
                    p.Unlocked = true;
                    p.YieldLevel = 1; bool above = Research.CanResearch(g, TrackId.Yield);   // half price: one more level to go
                    p.YieldLevel = 2; bool atFloor = Research.CanResearch(g, TrackId.Yield); // a third: the floor
                    return First(above ? null : "flare price research is closed at half price", atFloor ? "flare price research goes on past the floor" : null);
                }
                finally { p.Unlocked = unlocked; p.YieldLevel = was; }
            }

            CheckWith("config: caps can be reached at any gain", () =>
            {
                var g = Catalog.Get("recall"); var p = S.Progress("recall"); p.Unlocked = true;
                SetFor("recall", "EffectGain", 0.5f);
                p.EffectLevel = 2; if (!Research.CanResearch(g, TrackId.Effect)) return "recall stopped at 1.5 of 2";
                p.EffectLevel = 3; if (Research.CanResearch(g, TrackId.Effect) || Rules.Effect("recall", 3) != 2f) return $"recall level 3 gives {Rules.Effect("recall", 3)}, still improvable={Research.CanResearch(g, TrackId.Effect)}";
                var f = Catalog.Get("featherfall"); var fp = S.Progress("featherfall"); fp.Unlocked = true;
                SetFor("featherfall", "EffectGain", 0.1f);
                fp.EffectLevel = 41; // 40 tenths above 1: exactly 5
                return First(Want("featherfall level 41 at gain 0.1", Rules.Effect("featherfall", 41), 5),
                    Want("fall damage there", Effects.FeatherfallMult(Rules.Effect("featherfall", 41)), 0),
                    Research.CanResearch(f, TrackId.Effect) ? "featherfall can still be improved" : null);
            });

            CheckWith("config: a gain of 0 turns one upgrade path off", () =>
            {
                var g = Catalog.Get("lidar"); S.Progress("lidar").Unlocked = true; S.Progress("lidar").EffectLevel = 1;
                SetFor("lidar", "EffectGain", 0f);
                return First(Research.CanResearch(g, TrackId.Effect) ? "the effect path is still there" : null,
                    Research.CanResearch(g, TrackId.Duration) ? null : "the duration path went too",
                    Want("lidar level 4 at gain 0", Rules.Effect("lidar", 4), 1));
            });

            CheckWith("config: each upgrade path can have its own cost", () =>
            {
                SetFor("plating", "EffectCostCurve", 3f);
                SetFor("hushed", "EffectCostCurve", 100f);
                var first = First(
                    Want("plating effect step 3 at curve 3", Research.CopiesNeeded("plating", TrackId.Effect, 3), 9),
                    Want("lidar duration step 3 (shared curve)", Research.CopiesNeeded("lidar", TrackId.Duration, 3), 4),
                    Want("a huge step (capped, not wrapped round)", Research.CopiesNeeded("hushed", TrackId.Effect, 30), 1000000));
                if (first != null) return first;
                Set("Balance", "CostCurveBase", 1f);
                if (Research.CopiesNeeded("lidar", TrackId.Duration, 5) != 1) return "the shared curve isn't used";
                // and for real: at curve 3, level 2 -> 3 takes three pieces
                var p = S.Progress("plating"); p.Unlocked = true; p.EffectLevel = 2; p.EffectCopies = 0;
                for (int i = 1; i <= 3; i++)
                {
                    Research.Handle(new Request { Type = "start", Robot = 0, GearId = "plating", Track = TrackId.Effect, Item = "Metal sheet", Value = 1 }, Me);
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

            CheckWith("passive upgrades: permanent for the whole crew once researched (2026-12-05)", () =>
            {
                var gear = Kits.Passive.Where(x => !OtherMods.Foreign.Contains(x.Id)).ToList();
                if (gear.Count != 12) return $"{gear.Count} passive upgrades, expected 12";
                var term = UnityEngine.Object.FindObjectOfType<Terminal>();
                foreach (var g in gear)
                {
                    foreach (var l in S.Players.Values) l.RemoveAll(e => e.GearId == g.Id);
                    var p = S.Progress(g.Id);
                    p.Unlocked = false; p.EffectLevel = 1;
                    if (Effects.LevelOf(P, g.Id) != 0f) return $"{g.Id}: works before it's researched";
                    p.Unlocked = true;
                    // nothing bought, nothing used: it just works, for you and for a crewmate who never touched it
                    if (Effects.LevelOf(P, g.Id) != Rules.Effect(g.Id, 1)) return $"{g.Id}: researched, but it doesn't work for you";
                    if (Effects.ResearchedLevel(g.Id) != 1) return $"{g.Id}: the crew's researched level is {Effects.ResearchedLevel(g.Id)}";
                    p.EffectLevel = 3;
                    if (Effects.LevelOf(P, g.Id) != Rules.Effect(g.Id, 3)) return $"{g.Id}: improving the effect didn't carry over";
                    if (!EffectsHud.Lines(P).Any(x => x == g.Name || x == g.Name + " (off)")) return $"{g.Id}: not on the effects list by its name alone ({string.Join(" | ", EffectsHud.Lines(P))})";
                    if (!Catalog.Summary(g, p).Contains("permanent")) return $"{g.Id}: its summary doesn't say permanent: {Catalog.Summary(g, p)}";
                    // no re-paying: not sold, not made, no duration project, a leftover kit adds nothing
                    if (Shop.Entries().Any(e => e.Id == g.Id)) return $"{g.Id}: still sold in CRD STORE";
                    if (Research.CanResearch(g, TrackId.Duration)) return $"{g.Id}: still has a duration project";
                    if (Runner.Options(g.Items.FirstOrDefault() ?? "").Any(o => o.g == g && o.track == TrackId.Duration)) return $"{g.Id}: the bench still offers a duration project";
                    if (Research.WouldImprove(MyKey, g)) return $"{g.Id}: a kit could still be used on top";
                    S.Robots[0].Making = null; S.Robots[0].Current = null;
                    Research.Handle(new Request { Type = "make", Robot = 0, GearId = g.Id }, Me);
                    if (S.Robots[0].Making != null) { S.Robots[0].Making = null; return $"{g.Id}: a robot started making it"; }
                    // an old save's robot making it, or with one ready on its bench: cleared, nothing lost
                    S.Robots[0].Making = new Production { GearId = g.Id, FinishQuota = 999 };
                    S.Robots[0].Ready[g.Id] = 2;
                    Research.Tick();
                    if (S.Robots[0].Making != null || S.Robots[0].Ready.ContainsKey(g.Id)) { S.Robots[0].Making = null; S.Robots[0].Ready.Remove(g.Id); return $"{g.Id}: an old save's job or ready copies weren't cleared"; }
                    // turned off: it stops; back on: it's back, research kept
                    SetFor(g.Id, "Enabled", false);
                    if (Effects.LevelOf(P, g.Id) != 0f) return $"{g.Id}: still works while turned off";
                    SetFor(g.Id, "Enabled", true);
                    if (Effects.LevelOf(P, g.Id) != Rules.Effect(g.Id, 3)) return $"{g.Id}: didn't come back when turned on again";
                    p.EffectLevel = 1; p.Unlocked = false;
                }
                // an old save's timed kit effect still counts (the stronger of the two wins)
                var plating = S.Progress("plating"); plating.Unlocked = true; plating.EffectLevel = 1;
                S.EffectsOf(MyKey).Add(new ActiveEffect { GearId = "plating", Level = 4, UntilQuota = 99 });
                var kept = Want("an old kit effect above the researched level", Effects.LevelOf(P, "plating"), Rules.Effect("plating", 4));
                S.EffectsOf(MyKey).RemoveAll(e => e.GearId == "plating");
                plating.Unlocked = false;
                return kept;
            });

            CheckWith("passive upgrades: sent to a client and to players who join late", () =>
            {
                var p = S.Progress("plating"); p.Unlocked = true; p.EffectLevel = 2;
                var json = Store.ToJson();
                var was = Store.S;
                try
                {
                    // what a client (or a late joiner, sent the same state on "hello") ends up with
                    Store.FromJson(json); // what Net does with the host's state message
                    return First(Want("researched level on the client", Effects.ResearchedLevel("plating"), 2),
                        Want("plating on the client", Effects.LevelOf(P, "plating"), Rules.Effect("plating", 2)));
                }
                finally { Store.S = was; p.Unlocked = false; p.EffectLevel = 1; }
            });

            CheckWith("config: what a client receives matches the host", () =>
            {
                Set("Balance", "PriceMultiplier", 3f);
                SetFor("plating", "Enabled", false); SetFor("lidar", "YieldGain", 2.5f); SetFor("hushed", "EffectCostCurve", 4f);
                Set("Scrap and specimens", Specimens.ItemOf("jester"), false); Set("Balance", "CostCurveBase", 1.5f);
                var sent = Rules.ToJson();
                Rules.Use(new RuleSet()); // a client before the host's rules arrive
                if (!Rules.On("plating")) return "a client doesn't start from the defaults";
                Rules.FromJson(sent);
                return First(Rules.ToJson() == sent ? null : "it changed on the way", Rules.On("plating") ? "plating is on" : null,
                    Want("price multiplier", Rules.Current.Price, 3),
                    Want("lidar yield gain", Rules.Gain("lidar", TrackId.Yield), 2.5f), Want("hushed cost", Rules.Curve("hushed", TrackId.Effect), 4), Want("shared curve", Rules.Curve("lidar", TrackId.Duration), 1.5f),
                    Rules.ItemOn(Specimens.ItemOf("jester")) ? "jester specimens are on" : null);
            });

            CheckWith("config: every description reads properly at odd gains", () =>
            {
                // other mods' projects have no per-item settings (OtherMods.Foreign); they're still read below, at their gains
                foreach (var g in Catalog.Gear.Where(x => !OtherMods.Foreign.Contains(x.Id)))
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
                Note("example: " + Research.Explain(Catalog.Get("lidar"), TrackId.Yield));
                return null;
            });

            UndoSettings();
            Store.FromJson(snapshot); Store.Save();
            Check("config: all settings were put back", () => Rules.ToJson() == basis ? null : $"left over: {Rules.ToJson()}");
        }
    }
}
