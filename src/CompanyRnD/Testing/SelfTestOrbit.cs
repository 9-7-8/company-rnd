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
            // finished research waits at the robot until someone confirms it there
            Check("finished research waits at the robot", () => Store.S.Robots[robot].Current == pr && pr.Done ? null : "it didn't wait to be confirmed");
            Research.Handle(new Request { Type = "confirm", Robot = robot }, Me);
        }

        static IEnumerator ResearchFlow()
        {
            var g = FirstPlainGear();
            if (g == null) { Fail("research", "no plain gear to research"); yield break; }
            var S = Store.S;
            // unlock
            Research.Handle(new Request { Type = "start", Robot = 0, GearId = g.Id, Track = TrackId.Unlock, Item = g.Items[0], Value = 10 }, Me);
            Check($"start unlock research ({g.Id})", () => S.Robots[0].Current?.GearId == g.Id && S.Robots[0].Current.Track == TrackId.Unlock ? null : "robot 0 isn't researching it");
            yield return new WaitForSecondsRealtime(1f);
            Finish(0);
            Check($"finish unlock ({g.Id})", () => S.Progress(g.Id).Unlocked && S.Robots[0].Current == null ? null : $"unlocked={S.Progress(g.Id).Unlocked} busy={S.Robots[0].Busy}");
            if (Catalog.IsPassive(g))
                Check($"researched {g.Id} works at once, permanently, with nothing bought", () =>
                    S.EffectsOf(MyKey).Any(e => e.GearId == g.Id) ? "it came as a timed effect"
                    : Effects.LevelOf(P, g.Id) > 0f && Effects.ResearchedLevel(g.Id) > 0 ? null : $"level {Effects.LevelOf(P, g.Id)}");
            // a track after unlocking
            var track = new[] { TrackId.Effect, TrackId.Duration, TrackId.Cooldown, TrackId.Yield }.FirstOrDefault(t => Catalog.Has(g, t));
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
            Research.Handle(new Request { Type = "start", Robot = 0, GearId = g.Id, Track = track ?? TrackId.Unlock, Item = g.Items[0], Value = 10 }, Me);
            bool started = S.Robots[0].Current != null;
            Research.Handle(new Request { Type = "cancel", Robot = 0 }, Me);
            Check("cancel research", () => !started ? "couldn't start one to cancel" : S.Robots[0].Current == null ? null : "still researching after cancel");
        }

        static int Level(GearProgress p, string t) => t == TrackId.Effect ? p.EffectLevel : t == TrackId.Duration ? p.DurationLevel : t == TrackId.Cooldown ? p.CooldownLevel : p.YieldLevel;
        static int Copies(GearProgress p, string t) => t == TrackId.Effect ? p.EffectCopies : t == TrackId.Duration ? p.DurationCopies : t == TrackId.Cooldown ? p.CooldownCopies : p.YieldCopies;

        /// <summary>CRD STORE: a wrong total is refused, a real order is charged and queued (nothing is given yet), and the
        /// dropship comes and opens by itself at the Company with the gear. Passive upgrades aren't sold (permanent once
        /// researched); a kit left over from an old save adds nothing on top. The effects list counts down.</summary>
        /// <summary>The game's own STORE page: unlocked gear is listed there, and typing its name (with or without "buy")
        /// opens our order page; the game's own items still go to the game.</summary>
        static void VanillaStoreCheck(GearDef g, Terminal term)
        {
            TerminalNode Type(string text)
            {
                term.modifyingText = true;
                term.screenText.text = "\n" + text;
                term.textAdded = text.Length;
                var n = term.ParsePlayerSentence();
                term.modifyingText = false;
                return n;
            }
            var store = term.terminalNodes.allKeywords.FirstOrDefault(k => k != null && k.word == "store")?.specialKeywordResult;
            string page = null, err = null;
            try { page = store == null ? null : term.TextPostProcess(store.displayText, store); } catch (Exception e) { err = e.GetBaseException().Message; }
            Check("game's store: lists unlocked Company R&D gear", () => err ?? (page == null ? "no store page" : page.Contains($"* {g.Name}  //  Price: $") && page.Contains("(Company R&D)") ? null : "not on the page"));
            Note("game's store, our part:" + TerminalCommands.VanillaStoreLines().Replace("\n", " | "));
            var withBuy = Type("buy " + g.Name.ToLowerInvariant() + " 2");
            Check("game's store: \"buy <name> 2\" orders it", () => withBuy != null && withBuy.displayText.StartsWith($"Order 2 x {g.Name}?") ? null : withBuy?.displayText?.Split('\n')[0] ?? "nothing");
            Type("deny");
            var bare = Type(g.Name.ToLowerInvariant());
            Check("game's store: its name alone orders it", () => bare != null && bare.displayText.StartsWith($"Order 1 x {g.Name}?") ? null : bare?.displayText?.Split('\n')[0] ?? "nothing");
            Type("deny");
            var shovel = Type("buy shovel");
            Check("game's store: the game's own items stay the game's", () => shovel != null && !shovel.displayText.StartsWith("Order ") ? null : shovel?.displayText?.Split('\n')[0] ?? "nothing");
            Check("game's store: ordering here never touches the game's order list", () => term.orderedItemsFromTerminal.Count == 0 ? null : $"{term.orderedItemsFromTerminal.Count} in the game's list");
        }

        /// <summary>CRD SCRAP (her answer): the list follows the Listed setting (picked up by default), the price is
        /// PriceTimes x the top value (never a profit), a wrong total is refused, and the dropship brings it at the Company with
        /// a normal value. Ordered on a moon, it waits for the Company.</summary>
        static IEnumerator ScrapFlow(Terminal term)
        {
            var S = Store.S;
            var cfg = Plugin.Config2.ScrapListed;
            var keep = cfg.Value;
            var keepLists = (new List<string>(S.PickedUpScrap), new List<string>(S.SoldScrap), new List<string>(S.ResearchedScrap));
            var item = StartOfRound.Instance.allItemsList.itemsList.FirstOrDefault(i => i != null && i.isScrap && i.itemName == "Large axle");
            if (item == null) { Fail("scrap store", "no Large axle in the game"); yield break; }
            S.PickedUpScrap.Clear(); S.SoldScrap.Clear(); S.ResearchedScrap.Clear();
            cfg.Value = ScrapListed.PickedUp;
            Check("scrap store: empty until something's picked up", () => ScrapShop.Entries().Count == 0 ? null : $"{ScrapShop.Entries().Count} listed");
            // the host's scan: hold it
            var held = UsableItems.SpawnByName("Large axle", P.transform.position + P.transform.forward);
            yield return new WaitForSecondsRealtime(1f);
            if (held != null) { yield return Runner.GrabReturned(P, held.NetworkObjectId); for (float t = 0; t < 4 && P.currentlyHeldObjectServer != held; t += 0.25f) yield return new WaitForSecondsRealtime(0.25f); }
            yield return new WaitForSecondsRealtime(2.5f);
            Check("scrap store: picking it up lists it", () => S.PickedUpScrap.Contains("Large axle") && ScrapShop.Find("large axle").Count == 1 ? null : $"picked up: {string.Join(", ", S.PickedUpScrap)}");
            if (held != null) { if (P.currentlyHeldObjectServer == held) { P.DiscardHeldObject(); yield return new WaitForSecondsRealtime(1f); } if (held.NetworkObject.IsSpawned) held.NetworkObject.Despawn(true); }
            S.SoldScrap.Add("Gold bar"); S.ResearchedScrap.Add("Bottles");
            cfg.Value = ScrapListed.Sold;
            Check("scrap store: Sold lists only sold scrap", () => string.Join(",", ScrapShop.Entries().Select(e => e.Name)) == "Gold bar" ? null : string.Join(", ", ScrapShop.Entries().Select(e => e.Name)));
            cfg.Value = ScrapListed.Researched;
            Check("scrap store: Researched lists only researched scrap", () => string.Join(",", ScrapShop.Entries().Select(e => e.Name)) == "Bottles" ? null : string.Join(", ", ScrapShop.Entries().Select(e => e.Name)));
            cfg.Value = ScrapListed.SoldOrResearched;
            Check("scrap store: SoldOrResearched lists both", () => ScrapShop.Entries().Count == 2 ? null : string.Join(", ", ScrapShop.Entries().Select(e => e.Name)));
            cfg.Value = ScrapListed.All;
            int scrapKinds = StartOfRound.Instance.allItemsList.itemsList.Where(i => i != null && i.isScrap && i.spawnPrefab != null && i.maxValue > 0).Select(i => i.itemName).Distinct().Count();
            Check("scrap store: All lists every scrap but the broken robot", () => ScrapShop.Entries().Count == scrapKinds - 1 && !ScrapShop.Entries().Any(e => e.Name == BrokenRobotItem.ItemName) ? null : $"{ScrapShop.Entries().Count} of {scrapKinds}");
            var dear = StartOfRound.Instance.allItemsList.itemsList.Where(i => i != null && i.isScrap && i.maxValue > 0 && i.spawnPrefab != null && i.itemName != BrokenRobotItem.ItemName)
                .FirstOrDefault(i => ScrapShop.PriceOf(i) < i.maxValue * RoundManager.Instance.scrapValueMultiplier);
            Check("scrap store: no scrap is worth more than it costs", () => dear == null ? null : $"{dear.itemName}: ${ScrapShop.PriceOf(dear)}, worth up to {dear.maxValue * RoundManager.Instance.scrapValueMultiplier:0}");
            cfg.Value = ScrapListed.Off;
            Check("scrap store: Off lists nothing", () => ScrapShop.Entries().Count == 0 ? null : "something's listed");
            cfg.Value = ScrapListed.PickedUp;
            int price = ScrapShop.PriceOf(item);
            Check("scrap store: Large axle costs 10 times its top value", () => price == Mathf.RoundToInt(item.maxValue * 0.4f * 10f) ? null : $"${price}");
            Note($"scrap store: Large axle ${price} (values {item.minValue * 0.4f:0} to {item.maxValue * 0.4f:0})");

            Delivery.ScrapOrders.Clear();
            Research.Handle(new Request { Type = "buyscrap", Item = "Large axle", Value = 2, Slot = price * 2 + 1 }, Me);
            Check("scrap store: refuses an order whose price changed", () => term.groupCredits == 5000 && Delivery.ScrapOrders.Count == 0 ? null : $"credits {term.groupCredits}, {Delivery.ScrapOrders.Count} ordered");
            var old = new HashSet<GrabbableObject>(UnityEngine.Object.FindObjectsOfType<GrabbableObject>());
            Research.Handle(new Request { Type = "buyscrap", Item = "Large axle", Value = 2, Slot = price * 2 }, Me);
            yield return new WaitForSecondsRealtime(1f);
            Check("scrap store: charged and ordered", () => term.groupCredits == 5000 - price * 2 && Delivery.ScrapOrders.Count + Delivery.AboardScrap.Count == 2 ? null : $"credits {term.groupCredits}, {Delivery.ScrapOrders.Count} waiting");
            var came = new List<GrabbableObject>();
            for (float t = 0; t < 120 && came.Count < 2; t += 1f)
            {
                yield return new WaitForSecondsRealtime(1f);
                came = UnityEngine.Object.FindObjectsOfType<GrabbableObject>().Where(x => !old.Contains(x) && x.itemProperties.itemName == "Large axle").ToList();
            }
            Check("scrap store: the dropship brings it at the Company", () => came.Count == 2 ? null : $"{came.Count} after 2 minutes ({Delivery.ScrapOrders.Count} waiting, {Delivery.AboardScrap.Count} aboard)");
            Check("scrap store: it has a normal value", () => came.All(c => c.scrapValue >= Mathf.FloorToInt(item.minValue * RoundManager.Instance.scrapValueMultiplier) && c.scrapValue <= Mathf.CeilToInt(item.maxValue * RoundManager.Instance.scrapValueMultiplier) && c.scrapValue < price) ? null : string.Join(", ", came.Select(c => c.scrapValue)));
            Check("scrap store: researchable", () => came.Count > 0 && Runner.Researchable(came[0]) ? null : "can't be researched");
            foreach (var c in came) if (c != null && c.NetworkObject.IsSpawned) c.NetworkObject.Despawn(true);
            cfg.Value = keep;
            S.PickedUpScrap.Clear(); S.PickedUpScrap.AddRange(keepLists.Item1); S.SoldScrap.Clear(); S.SoldScrap.AddRange(keepLists.Item2); S.ResearchedScrap.Clear(); S.ResearchedScrap.AddRange(keepLists.Item3);
        }

        static IEnumerator BuyFlow(GearDef g, Terminal term)
        {
            var S = Store.S;
            var entry = Shop.Entries().FirstOrDefault(e => e.Id == g.Id);
            Check("store: lists unlocked gear, and finds it by name", () => entry == null ? "not listed"
                : !Shop.Find(g.Name.Substring(0, 5)).Any(e => e.Id == g.Id) ? "not found by the start of its name"
                : entry.Items.Count == 1 && entry.Items[0] == g.Name && entry.Price == Research.Price(g, S.Progress(g.Id)) ? null : $"would deliver: {string.Join(", ", entry.Items)} for ${entry.Price}");
            Check("store: no passive upgrades, in CRD STORE or the game's own store", () =>
            {
                var ours = Shop.Entries().Where(e => Kits.Passive.Any(k => k.Id == e.Id)).Select(e => e.Name).ToList();
                var sold = term.buyableItemsList.Where(i => i != null && Kits.Passive.Any(k => Kits.NameFor(k) == i.itemName || k.Name == i.itemName)).Select(i => i.itemName).ToList();
                return ours.Count + sold.Count == 0 ? null : string.Join(", ", ours.Concat(sold));
            });
            if (entry == null) yield break;
            Delivery.Orders.Clear();
            var old = new HashSet<GearItem>(UnityEngine.Object.FindObjectsOfType<GearItem>());
            Research.Handle(new Request { Type = "buy", GearId = g.Id, Value = 1, Slot = entry.Price + 1 }, Me);
            Check("store: refuses an order whose price changed", () => term.groupCredits == 5000 && Delivery.Orders.Count == 0 ? null : $"credits {term.groupCredits}, {Delivery.Orders.Count} ordered");
            Research.Handle(new Request { Type = "buy", GearId = g.Id, Value = 1, Slot = entry.Price }, Me);
            yield return new WaitForSecondsRealtime(1f);
            Check($"buy {g.Id}: charged and ordered, not given yet", () => term.groupCredits != 5000 - entry.Price ? $"credits {term.groupCredits}, expected {5000 - entry.Price}"
                : Delivery.Orders.Count + Delivery.Aboard.Count != entry.Items.Count ? $"{Delivery.Orders.Count} waiting, {Delivery.Aboard.Count} aboard"
                : UnityEngine.Object.FindObjectsOfType<GearItem>().Any(x => x.GearId == g.Id && !old.Contains(x)) ? "the gear was given straight away" : null);
            S.Orders.Clear();
            Delivery.OnGameSaved();
            Check("store: orders aren't saved while landed (credits aren't either)", () => S.Orders.Count == 0 ? null : $"{S.Orders.Count} saved");

            GearItem got = null;
            for (float t = 0; t < 120 && got == null; t += 1f)
            {
                yield return new WaitForSecondsRealtime(1f);
                got = UnityEngine.Object.FindObjectsOfType<GearItem>().FirstOrDefault(x => x.GearId == g.Id && !old.Contains(x));
            }
            Check("dropship: lands and delivers the gear", () => got == null ? $"nothing after 2 minutes ({Delivery.Orders.Count} waiting, {Delivery.Aboard.Count} aboard)"
                : Delivery.Orders.Count + Delivery.Aboard.Count + S.OnTheWay != 0 ? "still counted as on the way" : null);
            if (got != null)
            {
                Check("delivered gear: visible, and not research scrap", () => !got.GetComponentsInChildren<Renderer>().Any(r => r.enabled) ? "invisible" : Runner.Researchable(got) ? "counts as research scrap" : null);
                if (got.NetworkObject.IsSpawned) got.NetworkObject.Despawn(true);
            }

            // a kit from an old save, for a passive upgrade that's researched: it says so and isn't used up
            var passive = Kits.Passive.FirstOrDefault(k => Effects.ResearchedLevel(k.Id) > 0);
            if (passive == null) { Fail("old kit", "no researched passive upgrade (research flow should have done one)"); yield break; }
            var kitObj = UsableItems.SpawnByName(Kits.NameFor(passive), P.transform.position + P.transform.forward);
            yield return new WaitForSecondsRealtime(1f);
            var kit = kitObj as KitItem;
            Check("old kit: still loads as a kit, not research scrap", () => kit == null ? "didn't spawn as a kit" : Runner.Researchable(kit) ? "counts as research scrap" : null);
            if (kit != null)
            {
                int before = S.EffectsOf(MyKey).Count(e => e.GearId == passive.Id);
                Research.Handle(new Request { Type = "usekit", Name = kit.NetworkObjectId.ToString(), Player = MyKey, Slot = 0 }, Me);
                Check("old kit: adds nothing on top of a researched upgrade", () =>
                    S.EffectsOf(MyKey).Count(e => e.GearId == passive.Id) != before ? "it added an effect" : kit.Used ? "it was used up" : null);
                if (kit.NetworkObject.IsSpawned) kit.NetworkObject.Despawn(true);
            }
            Check("effects list: a researched passive upgrade shows by its name alone (lasts the whole game)", () =>
                EffectsHud.Lines(P).Any(l => l == passive.Name) ? null : string.Join(" | ", EffectsHud.Lines(P)));
            Check("effects list: another mod's line (Api.AddEffectLine) shows, and goes again", () =>
            {
                Api.AddEffectLine("selftest", () => "Test armor: 5/10");
                bool shown = EffectsHud.Lines(P).Contains("Test armor: 5/10");
                Api.RemoveEffectLine("selftest");
                return !shown ? "not shown" : EffectsHud.Lines(P).Contains("Test armor: 5/10") ? "still shown after removing it" : null;
            });
            EffectsHud.Start("stim", 10f);
            Check("effects list: counts down seconds", () => EffectsHud.Lines(P).Any(l => l == Catalog.Get("stim").Name + ": 10 s") ? null : string.Join(" | ", EffectsHud.Lines(P)));
            // every effect on the list says what it means for you, with the level's numbers where it has a level
            Check("effects list: each effect says what it means for you", () =>
            {
                var bad = EffectsHud.Entries(P).Where(e => string.IsNullOrEmpty(e.detail) || e.detail.Length < 20).Select(e => e.line).ToList();
                foreach (var g in Kits.Passive)
                {
                    var d = EffectText.Passive(g, 2f, false);
                    var lv = g.DescribeLevel?.Invoke(2f);
                    if (string.IsNullOrEmpty(d) || d.Length < 20 || (!string.IsNullOrEmpty(lv) && !d.Contains(lv))) bad.Add($"{g.Id}: '{d}'");
                }
                foreach (var id in new[] { "stim", "jammer", "lidar", "cloak", "sporebomb cover" })
                    if ((EffectText.Short(id, 1f)?.Length ?? 0) < 20) bad.Add($"{id}: '{EffectText.Short(id, 1f)}'");
                return bad.Count == 0 ? null : string.Join(" | ", bad);
            });
            Plugin.Log.LogInfo("[RNDTEST] effects list as shown: " + string.Join(" || ", EffectsHud.Entries(P).Select(e => e.line + " / " + e.detail)));
            Check("effects list: moons, quotas and permanent", () =>
            {
                S.NextDeadline = Research.FinishQuotaFor(1);
                return First(
                    Same("one moon", EffectsHud.Left(new ActiveEffect { MoonsLeft = 1 }), "1 moon left"),
                    Same("one quota", EffectsHud.Left(new ActiveEffect { UntilQuota = Research.FinishQuotaFor(1) }), "1 quota left"),
                    Same("three quotas", EffectsHud.Left(new ActiveEffect { UntilQuota = Research.FinishQuotaFor(3) }), "3 quotas left"),
                    Same("whole game", EffectsHud.Left(new ActiveEffect { Permanent = true }), ""));
            });
        }

        /// <summary>Gear for sale and for making: usable gear with nothing it needs first (passives aren't sold or made any more).</summary>
        static GearDef FirstShopGear() => Catalog.Gear.FirstOrDefault(g => UsableItems.IsItemGear(g.Id) && g.Requires == null && g.Battery <= 0 && g.Items.Length > 0);

        static IEnumerator BuyAndMake()
        {
            var g = FirstShopGear();
            var S = Store.S;
            if (g == null) { Fail("buy", "no gear to buy"); yield break; }
            S.Progress(g.Id).Unlocked = true; // research itself is checked in the research flow
            var term = UnityEngine.Object.FindObjectOfType<Terminal>();
            term.groupCredits = 5000; term.SyncGroupCreditsClientRpc(5000, term.numberOfItemsInDropship);
            yield return BuyFlow(g, term);
            VanillaStoreCheck(g, term);
            term.groupCredits = 5000; term.SyncGroupCreditsClientRpc(5000, term.numberOfItemsInDropship);
            yield return ScrapFlow(term);

            Research.Handle(new Request { Type = "make", Robot = 0, GearId = g.Id }, Me);
            Check("make starts", () => S.Robots[0].Making?.GearId == g.Id ? null : "robot isn't making it");
            if (S.Robots[0].Making != null) S.Robots[0].Making.FinishQuota = -1;
            Research.Tick();
            S.Robots[0].Ready.TryGetValue(g.Id, out var ready);
            Check("make finishes", () => ready >= 1 ? null : "nothing ready on the bench");
            var before = new HashSet<GearItem>(UnityEngine.Object.FindObjectsOfType<GearItem>());
            Research.Handle(new Request { Type = "take", Robot = 0, GearId = g.Id, Player = MyKey }, Me);
            S.Robots[0].Ready.TryGetValue(g.Id, out var after);
            Check("take made gear", () => after == ready - 1 ? null : $"ready went {ready} -> {after}");
            yield return new WaitForSecondsRealtime(0.5f);
            foreach (var x in UnityEngine.Object.FindObjectsOfType<GearItem>().Where(x => !before.Contains(x) && x.NetworkObject.IsSpawned)) x.NetworkObject.Despawn(true);
            Research.Handle(new Request { Type = "stopmake", Robot = 0 }, Me);
            Check("stop making", () => S.Robots[0].Making == null ? null : "still making");
        }
    }
}
