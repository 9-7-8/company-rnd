using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CompanyRnD
{
    /// <summary>How the mod's items rest after they arrive by dropship, from a robot, or back at the Company, and how many
    /// shots battery guns really get from a full charge (--rnd-arrivals, from tools/selftest.sh arrivals).</summary>
    internal static partial class SelfTest
    {
        internal static bool Arrivals => HasFlag("--rnd-arrivals");

        static IEnumerator ArrivalsRun()
        {
            var sor = StartOfRound.Instance;
            Store.S.DebugUnlimited = false;
            foreach (var g in Catalog.Gear) Store.S.Progress(g.Id).Unlocked = true;
            yield return BackToCompany();
            if (!Research.AtCompany || !sor.shipHasLanded) { Finish(); yield break; }
            if (!WikiSpot(out var spot)) { Fail("arrivals: a clear spot", "none found"); Finish(); yield break; }

            ExactCharges();
            yield return RealShots(spot);

            // by dropship: the real order, delivery and landing
            GoOutside(spot + Vector3.back * 3f);
            var term = Object.FindObjectOfType<Terminal>();
            term.groupCredits = 5000; term.SyncGroupCreditsClientRpc(5000, term.numberOfItemsInDropship);
            var entry = Shop.Entries().FirstOrDefault(e => e.Id == "flare");
            Check("dropship: Flare Packs are for sale", () => entry != null ? null : "they aren't");
            if (entry != null)
            {
                var before = new HashSet<GrabbableObject>(Flares());
                Research.Handle(new Request { Type = "buy", GearId = "flare", Value = 2, Slot = entry.Price * 2 }, Me); // the shop checks the price of the whole order
                List<GrabbableObject> Came() => Flares().Where(f => !before.Contains(f)).ToList();
                for (float t = 0; t < 150 && Came().Count < 2; t += 1f) yield return new WaitForSecondsRealtime(1f);
                yield return new WaitForSecondsRealtime(5f);
                var came = Came();
                Check("dropship: two were delivered", () => came.Count == 2 ? null : $"{came.Count} ({Delivery.Orders.Count} waiting, {Delivery.Aboard.Count} aboard)");
                foreach (var f in came) Resting("dropship: a Flare Pack", f);
                foreach (var f in came) Despawn(f);
            }

            // from a robot's bench
            GoOutside(spot);
            yield return new WaitForSecondsRealtime(1.5f);
            var old = new HashSet<GrabbableObject>(Flares());
            Store.S.Robots[0].Ready["flare"] = 1;
            Research.Handle(new Request { Type = "take", Robot = 0, GearId = "flare", Player = MyKey }, Me);
            yield return new WaitForSecondsRealtime(4f);
            var taken = Flares().FirstOrDefault(f => !old.Contains(f));
            Check("robot: the Flare Pack appears", () => taken != null ? null : "it doesn't");
            if (taken != null) { Resting("robot: a Flare Pack", taken); Despawn(taken); }

            // left at the Company: one of every item that uses the mod's resting heights, put back twice
            var names = UsableItems.rests.Where(i => i != null && i.spawnPrefab != null).Select(i => i.itemName).Distinct().OrderBy(n => n).ToList();
            Note($"stored: {names.Count} kinds of item use the mod's resting heights");
            var spots = new Dictionary<string, Vector3>();
            for (int n = 0; n < names.Count; n++)
            {
                var at = spot + Quaternion.Euler(0f, 360f * n / names.Count, 0f) * Vector3.forward * (n % 2 == 0 ? 0.6f : 1.1f);
                spots[names[n]] = at;
                UsableItems.SpawnByName(names[n], at);
            }
            yield return new WaitForSecondsRealtime(5f);
            var first = names.ToDictionary(n => n, n => Outside(n));
            foreach (var n in names) Resting($"stored, before leaving: {n}", first[n], quiet: true);
            CheckAll("stored: every item rests on the ground before leaving", names);
            for (int visit = 1; visit <= 2; visit++)
            {
                yield return LeaveMoon($"the Company (stored items, trip {visit})");
                yield return BackToCompany();
                yield return new WaitForSecondsRealtime(4f);
                Check($"stored: after trip {visit}, there's one of each", () =>
                {
                    var wrong = names.Where(n => CountOf(n) != 1).Select(n => $"{n}: {CountOf(n)}").ToList();
                    return wrong.Count == 0 ? null : string.Join(", ", wrong);
                });
                CheckAll($"stored: after trip {visit}, every item rests on the ground", names);
            }
            Check("no Company R&D errors in the log", () => errors.Count == 0 ? null : $"{errors.Count} error(s); first: {errors[0]}");
            Finish();
        }

        static List<GrabbableObject> Flares() => Object.FindObjectsOfType<GrabbableObject>().Where(g => g.itemProperties != null && g.itemProperties.itemName == "Flare Pack" && g.NetworkObject != null && g.NetworkObject.IsSpawned).ToList();

        static void GoOutside(Vector3 at)
        {
            Teleport(at + Vector3.up * 0.1f, inside: false);
            P.isInElevator = false; P.isInHangarShipRoom = false;
        }

        /// <summary>It should rest on the ground, not in it or hovering over it. Uneven ground can account for 1.5 cm.</summary>
        static string BadHeight(GrabbableObject it)
        {
            if (it == null) return "it's gone";
            return Gap(it) is float g ? g < -0.015f || g > 0.06f ? GroundGap(it) : null : "no ground found";
        }

        static void Resting(string what, GrabbableObject it, bool quiet = false)
        {
            if (quiet) { if (BadHeight(it) != null) Note($"{what}: {BadHeight(it)}"); return; }
            Note($"{what}: {(it == null ? "gone" : GroundGap(it))}");
            Check($"{what} rests on the ground", () => BadHeight(it));
        }

        static void CheckAll(string what, List<string> names) => Check(what, () =>
        {
            var bad = names.Select(n => (n, why: BadHeight(Outside(n)))).Where(x => x.why != null).Select(x => $"{x.n}: {x.why}").ToList();
            return bad.Count == 0 ? null : $"{bad.Count} of {names.Count} don't: " + string.Join("; ", bad);
        });

        /// <summary>The charge on a player's game when they aren't the host: rounded charges come back late, after more shots.</summary>
        static void ExactCharges()
        {
            Check("charge: late rounded charges don't change it", () =>
            {
                var x = new ExactCharge();
                float left = 1f;
                for (int n = 0; n < 12; n++) { left -= 0.0022f; x.Sent(left, Mathf.RoundToInt(left * 100f), n * 0.15f); } // 12 quick shots; the first one was sent as 100%
                float a = x.Now(1f, 1.9f), b = x.Now(0.99f, 1.9f), c = x.Now(0.97f, 1.9f);
                return First(Mathf.Abs(a - left) < 0.0001f ? null : $"the first shot's 100% counted: {a}", Mathf.Abs(b - left) < 0.0001f ? null : $"a later shot's 99% counted: {b}", Mathf.Abs(c - left) < 0.0001f ? null : $"the newest one's counted: {c}");
            });
            Check("charge: charging it counts, and so does someone else firing it", () =>
            {
                var x = new ExactCharge(); x.Sent(0.5f, 50, 0f);
                var y = new ExactCharge(); y.Sent(0.5f, 50, 0f);
                var z = new ExactCharge();
                return First(x.Now(1f, 10f) == 1f ? null : "charging it didn't", y.Now(0.3f, 10f) == 0.3f ? null : "someone else firing it didn't", z.Now(0.42f, 0f) == 0.42f ? null : "a gun nobody here has fired doesn't use its battery's charge");
            });
            Check("charge: an old charge isn't mistaken for a late one", () =>
            {
                var x = new ExactCharge(); x.Sent(0.9f, 90, 0f); x.Sent(0.5f, 50, 1f);
                return x.Now(0.9f, 10f) == 0.9f ? null : "it was";
            });
        }

        /// <summary>Fires each battery gun until it's empty, at several cooldown levels, and counts the shots. Nothing's in front of
        /// it. The game syncs the charge as a whole percentage after each shot, which could change how many there are.</summary>
        static IEnumerator RealShots(Vector3 spot)
        {
            GoOutside(spot);
            yield return new WaitForSecondsRealtime(1f);
            P.gameplayCamera.transform.localEulerAngles = new Vector3(-70f, 0f, 0f); // at the sky
            foreach (var id in new[] { "smg", "arc", "shrink", "freeze" })
            {
                var g = Catalog.Get(id);
                var prog = Store.S.Progress(id);
                int was = prog.CooldownLevel;
                var wrong = new List<string>();
                foreach (int level in new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 })
                {
                    prog.CooldownLevel = level;
                    int expected = Weapons.Shots(g, level), limit = expected * 2 + 20, shots = 0;
                    float cost = Weapons.Cost(g, level);
                    var it = SpawnGear(id);
                    if (it == null) { wrong.Add($"level {level}: it didn't spawn"); continue; }
                    yield return null;
                    string threw = null;
                    while (shots < limit && it.insertedBattery != null && !it.insertedBattery.empty && Weapons.CanFire(it.Exact.Now(it.insertedBattery.charge), cost))
                    {
                        it.NextUse = 0f;
                        try { GearUse.Use(it); } catch (Exception e) { threw = e.GetBaseException().Message; break; }
                        if (it.NextUse <= 0f) { threw = "it wasn't used"; break; }
                        shots++;
                        if (shots % 5 == 0) yield return null;
                    }
                    Drop(it);
                    if (threw != null) wrong.Add($"level {level}: {threw}");
                    else if (shots >= limit) wrong.Add($"level {level}: still firing after {shots} (should be {expected})");
                    else if (shots != expected) wrong.Add($"level {level}: {shots} (should be {expected})");
                    yield return null;
                }
                prog.CooldownLevel = was;
                Check($"shots: the {g.Name} gets as many shots from a full charge as its bench says", () => wrong.Count == 0 ? null : string.Join("; ", wrong));
            }
            P.gameplayCamera.transform.localEulerAngles = Vector3.zero;
        }
    }
}
