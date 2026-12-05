using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    // Self-test in orbit and at the Company: ship saves, storage, spawning gear, research, buying and making. See SelfTest.cs.
    internal static partial class SelfTest
    {
        /// <summary>Our items in the ship are really saved and loaded by the game itself: each kind of item prefab, spawned
        /// in the ship, saved by SaveItemsInShip, removed, and loaded back by LoadShipGrabbableItems (throwaway save only).</summary>
        static IEnumerator ShipSaveFlow()
        {
            var sor = StartOfRound.Instance;
            string gearName = Catalog.Get("recall").Name;
            var names = new[] { BrokenRobotItem.ItemName, UsableItems.CoreName, TrapItems.TurretName, TrapItems.MineName, Specimens.Kinds[0].Item, gearName, Weapons.HammerName, Kits.NameFor(Catalog.Get("plating")) };
            var made = new List<NetworkObject>();
            foreach (var n in names) made.AddRange(DebugCommands.SpawnInShip(n, 1, quiet: true));
            yield return new WaitForSecondsRealtime(2f);
            var found = UnityEngine.Object.FindObjectsOfType<GrabbableObject>();
            Check("ship save: the game's searches find our items", () =>
            {
                var lost = made.Where(no => no == null || !found.Contains(no.GetComponent<GrabbableObject>())).Select(no => no == null ? "(gone)" : no.GetComponent<GrabbableObject>().itemProperties.itemName).ToList();
                return made.Count != names.Length ? $"only {made.Count} of {names.Length} spawned" : lost.Count == 0 ? null : "not found: " + string.Join(", ", lost);
            });
            var gear = made.Select(no => no != null ? no.GetComponent<GearItem>() : null).FirstOrDefault(g => g != null);
            if (gear != null) gear.UsesLeft = 2;
            string err = null;
            try { GameNetworkManager.Instance.SaveItemsInShip(); } catch (Exception e) { err = e.GetBaseException().Message; }
            foreach (var no in made) if (no != null && no.IsSpawned) no.Despawn(true);
            yield return new WaitForSecondsRealtime(1f);
            var before = new HashSet<NetworkObject>(NetworkManager.Singleton.SpawnManager.SpawnedObjects.Values);
            if (err == null) try { sor.LoadShipGrabbableItems(); } catch (Exception e) { err = e.GetBaseException().Message; }
            yield return new WaitForSecondsRealtime(2f);
            var back = NetworkManager.Singleton.SpawnManager.SpawnedObjects.Values.Where(no => no != null && !before.Contains(no) && no.GetComponent<GrabbableObject>() != null).ToList();
            Check("ship save: our items come back after saving and loading", () =>
            {
                if (err != null) return err;
                var missing = names.Where(n => !back.Any(no => no.GetComponent<GrabbableObject>().itemProperties.itemName == n)).ToList();
                return missing.Count == 0 ? null : "missing: " + string.Join(", ", missing);
            });
            Check("ship save: gear keeps its uses", () =>
            {
                var g = back.Select(no => no.GetComponent<GearItem>()).FirstOrDefault(x => x != null && x.itemProperties.itemName == gearName);
                return g == null ? "no gear came back" : g.UsesLeft == 2 ? null : $"{g.UsesLeft} uses, expected 2";
            });
            foreach (var no in back) if (no != null && no.IsSpawned) no.Despawn(true); // the loaded copies of everything
            yield return new WaitForSecondsRealtime(1f);
        }

        /// <summary>Gear and scrap left outside at the Company are written down, with the gear's uses. (Putting them back
        /// happens on the next landing, which isn't tested here.)</summary>
        static IEnumerator StorageFlow()
        {
            string gearName = Catalog.Get("recall").Name;
            var made = DebugCommands.SpawnInShip(gearName, 1, quiet: true);
            made.AddRange(DebugCommands.SpawnInShip(UsableItems.CoreName, 1, quiet: true));
            yield return new WaitForSecondsRealtime(2f);
            foreach (var no in made)
            {
                var g = no.GetComponent<GrabbableObject>();
                g.isInShipRoom = g.isInElevator = false; // as if it had been left outside
                if (g is GearItem gi) gi.UsesLeft = 2;
            }
            var kept = CompanyStorage.Snapshot();
            Check("Company storage: keeps our items, and gear's uses", () =>
            {
                var gear = kept.FirstOrDefault(s => s.Name == gearName);
                return !kept.Any(s => s.Name == UsableItems.CoreName) ? "the scrap isn't kept" : gear == null ? "the gear isn't kept" : gear.Data == 2 ? null : $"kept with {gear.Data?.ToString() ?? "no"} uses";
            });
            foreach (var no in made) if (no != null && no.IsSpawned) no.Despawn(true);
        }

        static IEnumerator SpawnEveryGear()
        {
            var gear = Catalog.Gear.Where(g => UsableItems.IsItemGear(g.Id)).ToList();
            var bad = new List<string>();
            var spawned = new List<NetworkObject>();
            foreach (var g in gear)
            {
                List<NetworkObject> got = null;
                string err = null;
                try { got = DebugCommands.SpawnInShip(g.Name, 1, quiet: true); }
                catch (Exception e) { err = e.GetBaseException().Message; }
                if (err != null) { bad.Add($"{g.Id}: {err}"); continue; }
                if (got == null || got.Count == 0) { bad.Add($"{g.Id}: nothing spawned"); continue; }
                var gi = got[0].GetComponent<GearItem>();
                if (gi == null || gi.GearId != g.Id) bad.Add($"{g.Id}: spawned without its gear id");
                spawned.AddRange(got);
            }
            yield return new WaitForSecondsRealtime(3f);
            foreach (var no in spawned)
            {
                if (no == null) { bad.Add("a spawned item vanished"); continue; }
                if (!no.GetComponentsInChildren<Renderer>().Any(r => r.enabled)) bad.Add($"{no.name}: invisible");
            }
            if (bad.Count == 0) Pass("spawn every gear item", $"{gear.Count} items"); else Fail("spawn every gear item", string.Join("; ", bad));
            foreach (var no in spawned) if (no != null && no.IsSpawned) no.Despawn(true);
        }

        static GearDef FirstPlainGear() => Catalog.Gear.FirstOrDefault(g => g.Id != "robot" && g.Vanilla == null && g.Requires == null && g.Items.Length > 0);

        static ulong Me => NetworkManager.Singleton.LocalClientId;
        static string MyKey => Effects.PlayerKey(StartOfRound.Instance.localPlayerController);

        static void Finish(int robot)
        {
            var pr = Store.S.Robots[robot].Current;
            if (pr != null) pr.FinishQuota = -1;
            try { Research.Tick(); }
            catch (Exception e) { Fail("Research.Tick", e.GetBaseException().GetType().Name + ": " + e.GetBaseException().Message); }
            if (pr == null) return;
            // finished research waits at the robot until someone confirms it there (the user, 2026-12-04)
            Check("finished research waits at the robot", () => Store.S.Robots[robot].Current == pr && pr.Done ? null : "it didn't wait to be confirmed");
            Research.Handle(new Request { Type = "confirm", Robot = robot }, Me);
        }

        static IEnumerator ResearchFlow()
        {
            var g = FirstPlainGear();
            if (g == null) { Fail("research", "no plain gear to research"); yield break; }
            var S = Store.S;
            // unlock
            Research.Handle(new Request { Type = "start", Robot = 0, GearId = g.Id, Track = "unlock", Item = g.Items[0], Value = 10 }, Me);
            Check($"start unlock research ({g.Id})", () => S.Robots[0].Current?.GearId == g.Id && S.Robots[0].Current.Track == "unlock" ? null : "robot 0 isn't researching it");
            yield return new WaitForSecondsRealtime(1f);
            Finish(0);
            Check($"finish unlock ({g.Id})", () => S.Progress(g.Id).Unlocked && S.Robots[0].Current == null ? null : $"unlocked={S.Progress(g.Id).Unlocked} busy={S.Robots[0].Busy}");
            // a track after unlocking
            var track = new[] { "effect", "duration", "cooldown", "yield" }.FirstOrDefault(t => Catalog.Has(g, t));
            if (track != null)
            {
                int before = Level(S.Progress(g.Id), track), copiesBefore = Copies(S.Progress(g.Id), track);
                Research.Handle(new Request { Type = "start", Robot = 0, GearId = g.Id, Track = track, Item = g.Items[0], Value = 10 }, Me);
                yield return new WaitForSecondsRealtime(0.5f);
                Finish(0);
                var p = S.Progress(g.Id);
                Check($"finish {track} research ({g.Id})", () => Level(p, track) > before || Copies(p, track) > copiesBefore ? null : $"{track} level {Level(p, track)} copies {Copies(p, track)}, unchanged");
            }
            // cancel gives the scrap back
            Research.Handle(new Request { Type = "start", Robot = 0, GearId = g.Id, Track = track ?? "unlock", Item = g.Items[0], Value = 10 }, Me);
            bool started = S.Robots[0].Current != null;
            Research.Handle(new Request { Type = "cancel", Robot = 0 }, Me);
            Check("cancel research", () => !started ? "couldn't start one to cancel" : S.Robots[0].Current == null ? null : "still researching after cancel");
        }

        static int Level(GearProgress p, string t) => t == "effect" ? p.EffectLevel : t == "duration" ? p.DurationLevel : t == "cooldown" ? p.CooldownLevel : p.YieldLevel;
        static int Copies(GearProgress p, string t) => t == "effect" ? p.EffectCopies : t == "duration" ? p.DurationCopies : t == "cooldown" ? p.CooldownCopies : p.YieldCopies;

        /// <summary>CRD STORE: a wrong total is refused, a real order is charged and queued (nothing is given yet), the
        /// dropship comes and opens by itself at the Company, and the kit it brings turns the effect on once and shows on
        /// the effects list. It sends the kit's request itself instead of picking the kit up and clicking.</summary>
        static IEnumerator BuyFlow(GearDef g, Terminal term)
        {
            var S = Store.S;
            S.EffectsOf(MyKey).RemoveAll(e => e.GearId == g.Id);
            var entry = Shop.Entries().FirstOrDefault(e => e.Id == g.Id);
            var kitName = Kits.NameFor(g);
            Check("store: lists unlocked gear, and finds it by name", () => entry == null ? "not listed"
                : !Shop.Find(g.Name.Substring(0, 5)).Any(e => e.Id == g.Id) ? "not found by the start of its name"
                : entry.Items.SequenceEqual(new[] { kitName }) ? null : "would deliver: " + string.Join(", ", entry.Items));
            Check("store: not in the game's own store", () =>
            {
                var sold = term.buyableItemsList.Where(i => i != null && Kits.Passive.Any(k => Kits.NameFor(k) == i.itemName || k.Name == i.itemName)).Select(i => i.itemName).ToList();
                return sold.Count == 0 ? null : string.Join(", ", sold);
            });
            if (entry == null) yield break;
            Delivery.Orders.Clear();
            Research.Handle(new Request { Type = "buy", GearId = g.Id, Value = 1, Slot = entry.Price + 1 }, Me);
            Check("store: refuses an order whose price changed", () => term.groupCredits == 5000 && Delivery.Orders.Count == 0 ? null : $"credits {term.groupCredits}, {Delivery.Orders.Count} ordered");
            Research.Handle(new Request { Type = "buy", GearId = g.Id, Value = 1, Slot = entry.Price }, Me);
            yield return new WaitForSecondsRealtime(1f);
            Check($"buy {g.Id}: charged and ordered, not given yet", () => term.groupCredits != 5000 - entry.Price ? $"credits {term.groupCredits}, expected {5000 - entry.Price}"
                : Delivery.Orders.Count + Delivery.Aboard.Count != 1 ? $"{Delivery.Orders.Count} waiting, {Delivery.Aboard.Count} aboard"
                : S.EffectsOf(MyKey).Any(e => e.GearId == g.Id) ? "the effect was given straight away" : null);
            S.Orders.Clear();
            Delivery.OnGameSaved();
            Check("store: orders aren't saved while landed (credits aren't either)", () => S.Orders.Count == 0 ? null : $"{S.Orders.Count} saved");

            KitItem kit = null;
            for (float t = 0; t < 120 && kit == null; t += 1f)
            {
                yield return new WaitForSecondsRealtime(1f);
                kit = UnityEngine.Object.FindObjectsOfType<KitItem>().FirstOrDefault(k => k.GearId == g.Id);
            }
            Check("dropship: lands and delivers the kit", () => kit == null ? $"no kit after 2 minutes ({Delivery.Orders.Count} waiting, {Delivery.Aboard.Count} aboard)"
                : Delivery.Orders.Count + Delivery.Aboard.Count + S.OnTheWay != 0 ? "still counted as on the way" : null);
            if (kit == null) yield break;
            Check("kit: visible, and not research scrap", () => !kit.GetComponentsInChildren<Renderer>().Any(r => r.enabled) ? "invisible" : Runner.Researchable(kit) ? "counts as research scrap" : null);
            var use = new Request { Type = "usekit", Name = kit.NetworkObjectId.ToString(), Player = MyKey, Slot = 0 };
            Research.Handle(use, Me);
            Check("kit: turns the effect on", () => Effects.LevelOf(P, g.Id) > 0f ? null : "no effect");
            Check("effects list: shows it and the time left", () =>
            {
                var line = EffectsHud.Lines(P).FirstOrDefault(l => l.StartsWith(g.Name));
                return line == null ? "not listed" : line.Contains("left") || line.Contains("permanent") ? null : line;
            });
            S.EffectsOf(MyKey).RemoveAll(e => e.GearId == g.Id);
            Research.Handle(use, Me);
            Check("kit: works only once", () => S.EffectsOf(MyKey).Any(e => e.GearId == g.Id) ? "worked twice" : null);
            EffectsHud.Start("stim", 10f);
            Check("effects list: counts down seconds", () => EffectsHud.Lines(P).Any(l => l == Catalog.Get("stim").Name + ": 10 s") ? null : string.Join(" | ", EffectsHud.Lines(P)));
            Check("effects list: moons, quotas and permanent", () =>
            {
                S.NextDeadline = Research.FinishQuotaFor(1);
                return First(
                    Same("one moon", EffectsHud.Left(new ActiveEffect { MoonsLeft = 1 }), "1 moon left"),
                    Same("one quota", EffectsHud.Left(new ActiveEffect { UntilQuota = Research.FinishQuotaFor(1) }), "1 quota left"),
                    Same("three quotas", EffectsHud.Left(new ActiveEffect { UntilQuota = Research.FinishQuotaFor(3) }), "3 quotas left"),
                    Same("permanent", EffectsHud.Left(new ActiveEffect { Permanent = true }), "permanent"));
            });
            if (kit != null && kit.NetworkObject.IsSpawned) kit.NetworkObject.Despawn(true);
        }

        static IEnumerator BuyAndMake()
        {
            var g = FirstPlainGear();
            var S = Store.S;
            if (g == null || !S.Progress(g.Id).Unlocked) { Fail("buy", "nothing unlocked to buy"); yield break; }
            var term = UnityEngine.Object.FindObjectOfType<Terminal>();
            term.groupCredits = 5000; term.SyncGroupCreditsClientRpc(5000, term.numberOfItemsInDropship);
            yield return BuyFlow(g, term);

            Research.Handle(new Request { Type = "make", Robot = 0, GearId = g.Id }, Me);
            Check("make starts", () => S.Robots[0].Making?.GearId == g.Id ? null : "robot isn't making it");
            if (S.Robots[0].Making != null) S.Robots[0].Making.FinishQuota = -1;
            Research.Tick();
            S.Robots[0].Ready.TryGetValue(g.Id, out var ready);
            Check("make finishes", () => ready >= 1 ? null : "nothing ready on the bench");
            Research.Handle(new Request { Type = "take", Robot = 0, GearId = g.Id, Player = MyKey }, Me);
            S.Robots[0].Ready.TryGetValue(g.Id, out var after);
            Check("take made gear", () => after == ready - 1 ? null : $"ready went {ready} -> {after}");
            Research.Handle(new Request { Type = "stopmake", Robot = 0 }, Me);
            Check("stop making", () => S.Robots[0].Making == null ? null : "still making");
        }
    }
}
