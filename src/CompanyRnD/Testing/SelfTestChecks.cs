using System;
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
