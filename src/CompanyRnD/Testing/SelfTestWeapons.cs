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
            // a weapon mod's weapon is expected when its item exists and (5hs) its [Other mods] setting is on
            var expect = WeaponResearch.All.Where(w => w.From == null || (w.ItemNames.Any(names.Contains) && !OtherMods.OffGear.Contains(w.Id))).Select(w => w.Id).ToList();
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
            yield return EliteRun(names);
            yield return SlotsRun();
            Check("no Company R&D errors in the log", () => errors.Count == 0 ? null : $"{errors.Count} error(s); first: {errors[0]}");
        }

        /// <summary>5hs: Reserved Item Slots, when installed: a Utility belt project per slot, the slots locked until
        /// researched, unlocked by the host within a few seconds of the research, and the terminal points to the research.</summary>
        static IEnumerator SlotsRun()
        {
            Note($"Reserved Item Slots {(ReservedSlots.Installed ? "installed" : "not installed")}");
            if (!ReservedSlots.Installed) { Check("reserved slots: no projects without the mod", () => ReservedSlots.Ids.Any() ? "there are some" : null); yield break; }
            var ids = ReservedSlots.Ids.ToList();
            Note("reserved slots: " + string.Join(", ", ids.Select(i => Catalog.Get(i).Name)));
            Check("reserved slots: a Utility belt project for each slot", () => ids.Count > 0 ? null : "none");
            Check("reserved slots: the setting is on, so they're researched", () => ReservedSlots.Active ? null : "not active");
            if (ids.Count == 0) yield break;
            var term = UnityEngine.Object.FindObjectOfType<Terminal>();
            string page = ReservedSlots.Page("x " + ReservedSlots.Token);
            Check("reserved slots: the RESERVED page lists them as research, with no price", () => page.Contains("Utility belt research") && !page.Contains("$") ? null : page);
            Check("reserved slots: RESERVED [slot] doesn't sell one", () => ReservedSlots.Refuse("reserved flashlight") != null ? null : "it would");
            Check("reserved slots: locked before they're researched", () => ReservedSlots.UnlockedNames().Count == 0 ? null : string.Join(", ", ReservedSlots.UnlockedNames()));
            var first = ids[0];
            Store.S.Progress(first).Unlocked = true;
            float until = Time.realtimeSinceStartup + 6f;
            while (Time.realtimeSinceStartup < until && ReservedSlots.UnlockedNames().Count == 0) yield return new WaitForSecondsRealtime(0.5f);
            Check($"reserved slots: researching {Catalog.Get(first).Name} unlocks that slot (and only that one)", () =>
            {
                var got = ReservedSlots.UnlockedNames();
                return got.Count == 1 && ReservedSlots.IdFor(got[0]) == first ? null : $"unlocked: {string.Join(", ", got)}";
            });
            Store.S.Progress(first).Unlocked = false;
        }

        /// <summary>5hs: Elite Flashlight, when installed: a project after the Pro-flashlight upgrade, sold in CRD STORE once
        /// researched, and gone from the game's store (page and BUY word) while its setting is on.</summary>
        static IEnumerator EliteRun(System.Collections.Generic.List<string> names)
        {
            bool installed = names.Contains(OtherMods.EliteItem);
            Note($"Elite Flashlight {(installed ? "installed" : "not installed")}; SCPequipment {(names.Contains("Jailbird") ? "installed" : "not installed")}");
            if (!installed) { Check("elite flashlight: no project without the mod", () => Catalog.Get(OtherMods.EliteId) == null ? null : "there is one"); yield break; }
            var g = Catalog.Get(OtherMods.EliteId);
            Check("elite flashlight: a research project that needs the Pro-flashlight upgrade first", () => g == null ? "no project" : g.Requires != "v_proflashlight" ? $"requires {g.Requires}" : null);
            if (g == null) yield break;
            var pro = Store.S.Progress("v_proflashlight");
            int was = pro.EffectLevel;
            pro.EffectLevel = 1;
            Check("elite flashlight: can't be researched before the Pro-flashlight upgrade", () => Research.CanResearch(g, "unlock") ? "it can" : null);
            pro.EffectLevel = 2;
            Check("elite flashlight: can be researched once the Pro-flashlight is upgraded", () => Research.CanResearch(g, "unlock") ? null : "it can't");
            pro.EffectLevel = was;
            var term = UnityEngine.Object.FindObjectOfType<Terminal>();
            var storeNode = term.terminalNodes.allKeywords.FirstOrDefault(k => k.word == "store")?.specialKeywordResult;
            string page = storeNode == null ? null : term.TextPostProcess(storeNode.displayText, storeNode);
            Check("elite flashlight: not on the game's store page", () => page == null ? "no store page" : page.IndexOf(OtherMods.EliteItem, System.StringComparison.OrdinalIgnoreCase) >= 0 && !page.Contains("(Company R&D") ? "still listed" : null);
            Check("elite flashlight: the game's BUY no longer knows it", () =>
            {
                var buy = term.terminalNodes.allKeywords.First(k => k.word == "buy");
                var hit = buy.compatibleNouns.FirstOrDefault(n => n.noun != null && n.result != null && n.result.buyItemIndex >= 0 && term.buyableItemsList[n.result.buyItemIndex]?.itemName == OtherMods.EliteItem);
                return hit == null ? null : $"BUY {hit.noun.word} still orders it";
            });
            Check("elite flashlight: not in CRD STORE before it's researched", () => Shop.Entries().Any(e => e.Id == OtherMods.EliteId) ? "listed" : null);
            Store.S.Progress(OtherMods.EliteId).Unlocked = true;
            var e2 = Shop.Entries().FirstOrDefault(e => e.Id == OtherMods.EliteId);
            Check("elite flashlight: in CRD STORE once researched, as the Elite-flashlight", () => e2 == null ? "not listed" : e2.Items.Count != 1 || e2.Items[0] != OtherMods.EliteItem ? string.Join(", ", e2.Items) : null);
            Note($"elite flashlight: ${e2?.Price}");
            var made = UsableItems.SpawnByName(OtherMods.EliteItem, P.transform.position + P.transform.forward * 1.5f + Vector3.up * 0.5f);
            yield return new WaitForSecondsRealtime(0.5f);
            Check("elite flashlight: comes out as the real item", () => made == null ? "nothing" : made.itemProperties.itemName != OtherMods.EliteItem ? made.itemProperties.itemName : null);
            if (made != null && made.NetworkObject != null && made.NetworkObject.IsSpawned) made.NetworkObject.Despawn(true);
            Store.S.Progress(OtherMods.EliteId).Unlocked = false;
        }
    }
}
