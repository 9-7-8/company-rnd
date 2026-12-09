using System.Collections;
using System.Linq;
using UnityEngine;

namespace CompanyRnD
{
    /// <summary>--rnd-weapons (5he): the weapons research. In orbit: the prices come from the shovel and Buyable Shotgun Plus
    /// (her Q40 answer), the game's weapons are research projects, the weapon mods' ones are added only when their items
    /// exist, and once researched CRD STORE lists each with no limit and the right item comes out.</summary>
    internal static partial class SelfTest
    {
        internal static bool WeaponsTest => HasFlag("--rnd-weapons");

        static IEnumerator WeaponsRun()
        {
            var names = StartOfRound.Instance.allItemsList.itemsList.Where(i => i != null).Select(i => i.itemName).ToList();
            bool wise = names.Contains("Crowbar"), scp = names.Contains("Invincible Katana");
            WeaponResearch.Curve(out var a, out var k);
            Note($"weapon prices: a = {a:0.00}, k = {k:0.000}; shovel ${WeaponResearch.PriceOf(1f, 0.78f)}, shotgun ${WeaponResearch.PriceOf(5f, 0.35f)}; WiseWeapons {(wise ? "installed" : "not installed")}, SCPWeapons {(scp ? "installed" : "not installed")}");
            Check("weapons: the curve goes through the shovel ($30) and the shotgun ($666)", () =>
                WeaponResearch.PriceOf(1f, 0.78f) == WeaponResearch.ShovelPrice && WeaponResearch.PriceOf(5f, 0.35f) == WeaponResearch.ShotgunPrice ? null
                : $"shovel ${WeaponResearch.PriceOf(1f, 0.78f)}, shotgun ${WeaponResearch.PriceOf(5f, 0.35f)}");
            Check("weapons: faster or harder hitting weapons cost more", () =>
                WeaponResearch.PriceOf(1f, 0.43f) > WeaponResearch.PriceOf(1f, 0.78f) && WeaponResearch.PriceOf(2f, 0.78f) > WeaponResearch.PriceOf(1f, 0.78f) ? null : "they don't");
            Check("weapons: shells cost Buyable Shotgun Plus's shell price", () => Catalog.Get("shells")?.BasePrice == WeaponResearch.ShellPrice ? null : $"${Catalog.Get("shells")?.BasePrice}");
            Check("weapons: the Company Shotgun costs the Buyable Shotgun's price", () => Catalog.Get("shotgun")?.BasePrice == WeaponResearch.ShotgunPrice ? null : $"${Catalog.Get("shotgun")?.BasePrice}");
            var expect = WeaponResearch.All.Where(w => w.From == null || (w.From == "WiseWeapons" && wise) || (w.From == "SCPWeapons" && scp)).Select(w => w.Id).ToList();
            var notExpect = WeaponResearch.All.Select(w => w.Id).Except(expect).ToList();
            Check("weapons: every weapon that's installed is a research project, and no others", () =>
            {
                var missing = expect.Where(id => Catalog.Get(id) == null).ToList();
                var extra = notExpect.Where(id => Catalog.Get(id) != null).ToList();
                return missing.Count == 0 && extra.Count == 0 ? null : $"missing {string.Join(", ", missing)}; extra {string.Join(", ", extra)}";
            });
            Check("weapons: each one's item exists in the game", () =>
            {
                var bad = expect.Select(Catalog.Get).Where(g => g != null && !names.Contains(g.SpawnItem)).Select(g => $"{g.Id} ({g.SpawnItem})").ToList();
                return bad.Count == 0 ? null : string.Join(", ", bad);
            });
            Check("weapons: not in CRD STORE before they're researched", () =>
            {
                var early = Shop.Entries().Where(e => expect.Contains(e.Id) && !Store.S.Progress(e.Id).Unlocked).Select(e => e.Id).ToList();
                return early.Count == 0 ? null : string.Join(", ", early);
            });
            foreach (var id in expect.Concat(new[] { "shotgun" })) Store.S.Progress(id).Unlocked = true;
            var entries = Shop.Entries();
            foreach (var id in expect.Concat(new[] { "shotgun" }))
            {
                var g = Catalog.Get(id);
                var e = entries.FirstOrDefault(x => x.Id == id);
                Note($"weapon {id}: {g?.Name}, ${e?.Price}, gives {string.Join(", ", e?.Items ?? new System.Collections.Generic.List<string>())}");
                Check($"weapons: {id} is in CRD STORE once researched, at its price, for one item a purchase", () =>
                    e == null ? "not listed" : e.Price != Research.Price(g, Store.S.Progress(id)) ? $"${e.Price}" : e.Items.Count != 1 || e.Items[0] != g.SpawnItem ? string.Join(", ", e.Items) : null);
            }
            Check("weapons: up to the store's most each purchase, as often as you like", () => Shop.MaxAmount >= 10 ? null : $"{Shop.MaxAmount}");
            // the item that comes out is the real weapon
            var at = P.transform.position + P.transform.forward * 1.5f + Vector3.up * 0.5f;
            foreach (var id in expect)
            {
                var g = Catalog.Get(id);
                var made = UsableItems.SpawnByName(g.SpawnItem, at);
                yield return new WaitForSecondsRealtime(0.5f);
                Check($"weapons: {id} comes out as {g.SpawnItem}", () => made == null ? "nothing" : made.itemProperties.itemName != g.SpawnItem ? made.itemProperties.itemName : null);
                if (id == "knife") Check("weapons: the knife is a real knife", () => made is KnifeItem ? null : made?.GetType().Name);
                if (made != null && made.NetworkObject != null && made.NetworkObject.IsSpawned) made.NetworkObject.Despawn(true);
            }
            foreach (var id in expect.Concat(new[] { "shotgun" })) Store.S.Progress(id).Unlocked = false;
            Check("no Company R&D errors in the log", () => errors.Count == 0 ? null : $"{errors.Count} error(s); first: {errors[0]}");
        }
    }
}
