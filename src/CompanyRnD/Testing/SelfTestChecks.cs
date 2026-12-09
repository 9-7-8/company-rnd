using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    // Self-test: quick checks that need no game flow (catalog, scrap, names, save round trip). See SelfTest.cs.
    internal static partial class SelfTest
    {
        // ------------------------------------------------------------ checks

        static string CatalogOk()
        {
            var items = StartOfRound.Instance.allItemsList.itemsList.Where(i => i != null).Select(i => i.itemName).ToHashSet();
            var problems = new List<string>();
            foreach (var g in Catalog.Gear)
            {
                if (string.IsNullOrEmpty(g.Id) || string.IsNullOrEmpty(g.Name)) problems.Add($"gear without id/name");
                if (g.Items.Length == 0 && (g.Tags == null || g.Tags.Length == 0)) problems.Add($"{g.Id}: nothing feeds it");
            }
            int dupes = Catalog.Gear.GroupBy(g => g.Id).Count(x => x.Count() > 1);
            if (dupes > 0) problems.Add($"{dupes} duplicate ids");
            var missing = Catalog.Gear.SelectMany(g => g.Items).Distinct().Where(i => !items.Contains(i)).ToList();
            Note($"catalog: {Catalog.Gear.Count} gear; feeding items not in this game: {(missing.Count == 0 ? "none" : string.Join(", ", missing))}");
            return problems.Count == 0 ? null : string.Join("; ", problems);
        }

        /// <summary>5dk: placing furniture at the Company stretches the ship's "inside" box for a moment. A bigger-ship mod
        /// (Wider Ship, 2 Story Ship) makes that box bigger; leaving build mode must give back that bigger size, not the vanilla one.</summary>
        static IEnumerator ShipBoxCheck()
        {
            var box = StartOfRound.Instance.shipInnerRoomBounds as BoxCollider;
            var build = ShipBuildModeManager.Instance;
            if (box == null || build == null) { Note("ship box: no BoxCollider or build mode here, not checked"); yield break; }
            // placing is only stretched once the ship has really landed at the Company
            for (float end = Time.realtimeSinceStartup + 20f; !CompanyDecor.AllowedHere() && Time.realtimeSinceStartup < end;) yield return null;
            Note($"ship box: placing here is allowed: {CompanyDecor.AllowedHere()} (at the Company {Research.AtCompany}, landed {StartOfRound.Instance.shipHasLanded})");
            var start = box.size;
            Note($"ship box: size {start.x:0.0} x {start.y:0.0} x {start.z:0.0}, scale {box.transform.lossyScale} (vanilla is 1 x 1 x 1, sized by its scale)");
            var bigger = start + new Vector3(4f, 0f, 2f); // as if another mod made the ship bigger after the game started
            box.size = bigger;
            yield return null;
            // the game leaves build mode at once when nothing is being placed, so tick the mod here, in the same frame
            bool was = build.InBuildMode;
            build.InBuildMode = true;
            CompanyDecor.Tick();
            var stretchedTo = box.size;
            build.InBuildMode = false;
            CompanyDecor.Tick();
            var after = box.size;
            build.InBuildMode = was;
            box.size = start;
            Check("ship box: stretched while placing at the Company", () => stretchedTo.x > bigger.x + 100f ? null : $"was {stretchedTo}");
            Check("ship box: a bigger ship's size comes back after placing", () => (after - bigger).sqrMagnitude < 0.0001f ? null : $"came back as {after}, the bigger ship had {bigger}");
        }

        /// <summary>The even spread (5hh, her answer Q43): no project over twice the average unless only named or locked scrap
        /// keeps it there; the scrap its recipe names still feeds it; the same spread every time; locked scrap keeps its projects.</summary>
        static void SpreadChecks()
        {
            var before = Spread.Loads(after: false);
            var now = Spread.Loads(after: true);
            double cap = 2.0 * now.Values.Sum() / Math.Max(1, now.Count);
            Note("spread: " + string.Join(", ", now.Where(kv => before[kv.Key] != kv.Value).Select(kv => $"{kv.Key} {before[kv.Key]}->{kv.Value}")) + $"; cap {cap:0.#}; most fed now: "
                + string.Join(", ", now.OrderByDescending(kv => kv.Value).Take(4).Select(kv => $"{kv.Key} {kv.Value}")));
            Check("spread: no project has more than twice the average, unless only scrap it names keeps it there", () =>
            {
                var over = now.Where(kv => kv.Value > cap).Select(kv => Catalog.Get(kv.Key))
                    .Where(g => ScrapMatch.All().Any(n => Catalog.Feeds(g, n) && !Catalog.Lists(g, n) && !Store.S.LockedFeeds.ContainsKey(Catalog.Norm(n)))).Select(g => $"{g.Id} {now[g.Id]}").ToList();
                return over.Count == 0 ? null : string.Join(", ", over);
            });
            Check("spread: scrap a recipe names still feeds it", () =>
            {
                var lost = Catalog.Active.SelectMany(g => g.Items.Where(i => ScrapMatch.IsScrap(i) && !Catalog.Feeds(g, i)).Select(i => $"{i} -> {g.Id}")).ToList();
                return lost.Count == 0 ? null : string.Join(", ", lost);
            });
            var all = ScrapMatch.All();
            string Snapshot() => string.Join(";", all.OrderBy(n => n, StringComparer.Ordinal).Select(n => n + ":" + string.Join(",", Catalog.GearFedBy(n).Select(g => g.Id).OrderBy(x => x, StringComparer.Ordinal))));
            var first = Snapshot();
            Spread.Reset();
            Check("spread: the same every time it's worked out", () => Snapshot() == first ? null : "it changed");
            // a lock: scrap the spread moved, researched back when it fed its old projects, keeps them
            var movedName = all.FirstOrDefault(n => Catalog.Active.Any(g => Spread.Removed(n, g)));
            if (movedName == null) { Note("spread: nothing moved in this game, so the lock isn't checked"); return; }
            var lostTo = Catalog.Active.First(g => Spread.Removed(movedName, g));
            var key = Catalog.Norm(movedName);
            bool hadLock = Store.S.LockedFeeds.ContainsKey(key);
            if (!hadLock)
            {
                Store.S.LockedFeeds[key] = Catalog.DirectlyFedBy(movedName).Concat(ScrapMatch.Extra(movedName)).Select(g => g.Id).Distinct().ToList();
                Spread.Reset();
                Check($"spread: locked scrap keeps its projects ({movedName} still feeds {lostTo.Name})", () => Catalog.Feeds(lostTo, movedName) ? null : "it was moved anyway");
                Store.S.LockedFeeds.Remove(key);
                Spread.Reset();
            }
        }

        /// <summary>Every scrap in this game (modded too) has a project that never runs out, and every upgradeable vanilla
        /// item can be researched from scrap that isn't itself.</summary>
        static string ScrapOk()
        {
            var problems = new List<string>();
            var all = ScrapMatch.All();
            var known = new HashSet<string>(ScrapMatch.VanillaNames.Select(Catalog.Norm));
            foreach (var name in all)
            {
                var feeds = Catalog.GearFedBy(name).ToList();
                if (!feeds.Any(ScrapMatch.OpenEnded)) problems.Add($"{name}: nothing it can always go towards");
                if (!feeds.Any(g => Catalog.AllTracks(g).Append("unlock").Any(t => Research.CanResearch(g, t)))) problems.Add($"{name}: nothing to research right now");
                if (feeds.Any(g => !Catalog.Feeds(g, name)) || feeds.Distinct().Count() != feeds.Count) problems.Add($"{name}: the bench and the host disagree, or it's listed twice");
                if (known.Contains(Catalog.Norm(name)))
                {
                    if (ScrapMatch.Extra(name).Count > 0) problems.Add($"{name}: vanilla scrap shouldn't need a closest match");
                }
                else
                {
                    var closest = ScrapMatch.Extra(name);
                    Note($"scrap \"{name}\": {string.Join(", ", feeds.Select(g => g.Name))}{(closest.Count > 0 ? " (closest match)" : "")}");
                }
            }
            var here = new HashSet<string>(all.Select(Catalog.Norm));
            var gone = ScrapMatch.VanillaNames.Where(v => !here.Contains(Catalog.Norm(v))).ToList();
            if (gone.Count > 0) problems.Add("vanilla scrap not in the game: " + string.Join(", ", gone));
            foreach (var g in Catalog.Gear.Where(x => x.Vanilla != null))
                if (!g.Items.Any(i => Catalog.Norm(i) != Catalog.Norm(g.Vanilla) && here.Contains(Catalog.Norm(i)))) problems.Add($"{g.Vanilla}: no scrap of its own");
            foreach (var (item, metal, twoHanded, want) in new[] { ("Cracked Magic Orb", false, false, "Magic 7 ball"), ("Rusty Register", true, true, "Cash register"), ("Zzyx", true, true, "") })
            {
                var got = ScrapMatch.Closest(item, metal, twoHanded);
                if (got == null || want != "" && got != want || got == "Apparatus" || got == "Shotgun" || got == "Kitchen knife") problems.Add($"closest match for {item}: {got ?? "none"}");
                else Note($"closest match for a made-up \"{item}\": {got}");
            }
            var used = new HashSet<string>(Catalog.Gear.SelectMany(g => g.Tags));
            if (Catalog.Patches.Count < 400) problems.Add($"only {Catalog.Patches.Count} scrap mod patches loaded");
            foreach (var p in Catalog.Patches.Where(p => !p.Value.Any(t => Catalog.Gear.Any(g => g.Tags.Contains(t) && ScrapMatch.OpenEnded(g))) || p.Value.Any(t => !used.Contains(t))))
                problems.Add($"patch {p.Key} has an unknown tag, or nothing it can always go towards");
            Note($"scrap mod patches: {Catalog.Patches.Count}");
            if (ScrapMatch.IsScrap("Body")) problems.Add("players' bodies count as scrap");
            Note($"scrap: {all.Count} kinds, {all.Count(a => !known.Contains(Catalog.Norm(a)))} not vanilla");
            return problems.Count == 0 ? null : string.Join("; ", problems.Take(8));
        }

        static string NamesOk()
        {
            for (int i = 0; i < 50; i++)
            {
                var n = Names.Random();
                if (n.Length != 7 || n[3] != '-') return $"bad random name {n}";
            }
            if (Names.Clean(new string('x', 50)).Length != 36) return "Clean doesn't cut to 36";
            if (Names.Clean("héllo<>") != "hllo<>".Where(c => c < 128 && (char.IsLetterOrDigit(c) || char.IsPunctuation(c) || c == ' ')).Aggregate("", (a, c) => a + c)) return "Clean kept non-ASCII";
            return null;
        }

        static string SaveRoundTrip()
        {
            Store.Save();
            var before = Store.ToJson();
            var path = System.IO.Path.Combine(Application.persistentDataPath, "CompanyRnD", GameNetworkManager.Instance.currentSaveFileName + ".json");
            var onDisk = Newtonsoft.Json.JsonConvert.DeserializeObject<SaveState>(System.IO.File.ReadAllText(path));
            var after = Newtonsoft.Json.JsonConvert.SerializeObject(onDisk);
            return before == after ? null : "the saved file doesn't match the state";
        }
    }
}
