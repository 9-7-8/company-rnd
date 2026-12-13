using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace CompanyRnD
{
    // Self-test: a full robot repair. See SelfTest.cs.
    internal static partial class SelfTest
    {
        /// <summary>Sets the days left to the deadline the way the game has them after a day ends (both its day count and the
        /// time left, which Research.IsDeadlineDay checks together).</summary>
        static void SetDays(int d, float? timeLeft = null)
        {
            var t = TimeOfDay.Instance;
            t.daysUntilDeadline = d;
            t.timeUntilDeadline = timeLeft ?? t.totalTime * (d + 0.5f);
        }

        /// <summary>The whole repair, as a player does it: pick up a real broken robot, hand it in at a bench, wait for
        /// deadline day (the mod's own timer finishes the repair), then check the new robot works: its looks, its bench,
        /// research, making gear and being saved.</summary>
        static IEnumerator RepairFlow()
        {
            var S = Store.S;
            var p = P;
            var time = TimeOfDay.Instance;
            int before = S.Robots.Count, days = time.daysUntilDeadline;
            float timeLeft = time.timeUntilDeadline;
            SetDays(2); // not deadline day yet

            // pick up a real one, with the game's own grab
            if (p.currentlyHeldObjectServer != null) { p.DiscardHeldObject(); yield return new WaitForSecondsRealtime(1.5f); }
            // follow the exact one that was made, and say what happens to it
            var from = p.transform.position + p.transform.forward * 1.2f;
            var broken = UsableItems.SpawnScrapByName(BrokenRobotItem.ItemName, from);
            Note($"repair: made a broken robot at {from}: {(broken == null ? "no object" : $"{broken.GetType().Name} \"{broken.itemProperties?.itemName}\" active={broken.gameObject.activeInHierarchy}")}; player at {p.transform.position}, in the ship={p.isInHangarShipRoom}");
            for (int i = 0; i < 8; i++)
            {
                yield return new WaitForSecondsRealtime(0.25f);
                if (broken == null) { Note($"repair: it was destroyed within {(i + 1) * 0.25f:0.00} s"); break; }
            }
            if (broken != null) Note($"repair: after 2 s it's at {broken.transform.position}, active={broken.gameObject.activeInHierarchy}, spawned={broken.IsSpawned}, name \"{broken.itemProperties?.itemName}\", findable={UnityEngine.Object.FindObjectsOfType<GrabbableObject>().Contains(broken)}");
            if (broken == null) { SetDays(days, timeLeft); Fail("repair: spawn a broken robot", "it didn't stay (see the notes above)"); yield break; }
            ulong id = broken.NetworkObjectId;
            string colour = BrokenRobotItem.PaletteFor(id);
            yield return Runner.GrabReturned(p, id);
            for (float t = 0; t < 5 && p.currentlyHeldObjectServer != broken; t += 0.25f) yield return new WaitForSecondsRealtime(0.25f);
            Check("repair: pick up a broken robot", () => p.currentlyHeldObjectServer == broken ? null : $"holding {p.currentlyHeldObjectServer?.itemProperties?.itemName ?? "nothing"}");
            if (p.currentlyHeldObjectServer != broken) { if (broken.NetworkObject.IsSpawned) broken.NetworkObject.Despawn(true); SetDays(days, timeLeft); yield break; }

            // hand it in: the bench's own choice of project, and the request its E key sends
            var options = Runner.Researchable(broken) ? Runner.Options(broken.itemProperties.itemName) : new List<(GearDef g, string track, string label)>();
            Check("repair: the bench offers it", () => options.Count == 1 && options[0].g.Id == "robot" && options[0].track == "repair" ? null : $"{options.Count} options");
            int slot = p.currentItemSlot;
            Net.Send(new Request { Type = "start", Robot = 0, GearId = "robot", Track = "repair", Item = broken.itemProperties.itemName, Value = broken.scrapValue, Slot = slot, Palette = colour });
            yield return new WaitForSecondsRealtime(3f);
            Check("repair: starts in its own colour", () => S.Robots[0].Current?.Track == "repair" && S.Robots[0].Current.Palette == colour ? null : $"track {S.Robots[0].Current?.Track ?? "none"}, colour {S.Robots[0].Current?.Palette}, expected {colour}");
            Check("repair: the broken robot leaves your hands", () => broken != null && p.ItemSlots.Contains(broken) ? "still carried" : p.currentlyHeldObjectServer != null ? "still holding something" : null);
            Check("repair: it's shown on the bench", () => Stations.All[0].ScrapVisual != null ? null : "nothing on the bench");
            yield return new WaitForSecondsRealtime(5f);
            Check("repair: waits for deadline day", () => S.Robots.Count == before && S.Robots[0].Current != null ? null : "it finished early");

            // deadline day: the mod's own timer has to finish it
            SetDays(0);
            for (float t = 0; t < 10 && !(S.Robots[0].Current?.Done ?? true); t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);
            Check("repair: finished, it waits at the robot to be confirmed", () => S.Robots.Count == before && S.Robots[0].Current != null && S.Robots[0].Current.Done ? null : "it didn't wait");
            Research.Handle(new Request { Type = "confirm", Robot = 0 }, Me);
            for (float t = 0; t < 10 && S.Robots.Count == before; t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);
            SetDays(2);
            Check("repair a broken robot", () => S.Robots.Count == before + 1 ? null : $"robots {before} -> {S.Robots.Count}");
            if (S.Robots.Count != before + 1) { SetDays(days, timeLeft); yield break; }
            Check("repair: the first robot is free again", () => S.Robots[0].Busy ? "still busy" : null);

            // the new robot itself
            int n = before;
            var bot = S.Robots[n];
            for (float t = 0; t < 15 && !(Stations.All.Count > n && Stations.All[n].Root.activeInHierarchy && bot.Placed); t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);
            yield return new WaitForSecondsRealtime(2f);
            Check("new robot gets a station", () => Stations.All.Count >= S.Robots.Count ? null : $"{Stations.All.Count} stations for {S.Robots.Count} robots");
            Check("new robot: name and colour", () => string.IsNullOrEmpty(bot.Name) ? "no name" : bot.Palette == colour ? null : $"colour {bot.Palette}, expected {colour}");
            if (Stations.All.Count <= n) { SetDays(days, timeLeft); yield break; }
            var st = Stations.All[n];
            Check("new robot: standing there, painted and animated", () =>
                !st.Root.activeInHierarchy ? "not shown" : !bot.Placed ? "has no saved spot"
                : st.Palette != colour ? $"painted {st.Palette}" : !st.Root.GetComponentsInChildren<Renderer>().Any(r => r.enabled) ? "invisible"
                : st.Anim == null ? "no animator" : !st.Anim.isActiveAndEnabled ? "not animated" : null);
            Check("new robot: has its own spot", () =>
            {
                for (int i = 0; i < Stations.All.Count; i++)
                    if (i != n && Vector3.Distance(Stations.All[i].Root.transform.position, st.Root.transform.position) < 0.35f) return $"it overlaps station {i}";
                return null;
            });
            Check("new robot: nothing stands inside its station", () => Stations.Blocker(st.Root.transform.position, st.Root.transform.rotation) is string b ? $"{b} is in the way" : null);
            Check("new robot: its bench can be looked at", () =>
            {
                if (st.BenchCol == null || !st.BenchCol.enabled) return "no bench collider";
                var at = st.BenchCol.bounds.center;
                return st.BenchCol.Raycast(new Ray(at + Vector3.up * 2f, Vector3.down), out _, 3f) ? null : "looking at it does nothing";
            });

            // it does real work: research with scrap (a dust pan, for the shovel)...
            var shovel = S.Progress("v_shovel");
            int level = shovel.EffectLevel, copies = shovel.EffectCopies;
            Net.Send(new Request { Type = "start", Robot = n, GearId = "v_shovel", Track = "effect", Item = "Dust pan", Value = 10, Slot = -1 });
            yield return new WaitForSecondsRealtime(2f);
            Check("new robot: starts research", () => bot.Current?.GearId == "v_shovel" ? S.Robots[0].Busy ? "it made the first robot busy too" : null : "didn't start");
            Check("new robot: works at its bench", () => st.ScrapVisual == null ? "no scrap on its bench" : st.State != "Working" ? $"animation is {st.State}" : null);
            Check("confirming research that isn't finished does nothing", () => Research.Confirm(n) ? "it finished early" : bot.Current?.GearId == "v_shovel" ? null : "the project changed");
            // 0.18.2: switching the project the day it starts (R at the bench), and back
            var dustOpts = Runner.Options("Dust pan");
            var other = dustOpts.FirstOrDefault(o => !(o.g.Id == "v_shovel" && o.track == "effect"));
            if (dustOpts.Count > 1 && other.g != null)
            {
                Net.Send(new Request { Type = "retarget", Robot = n, GearId = other.g.Id, Track = other.track });
                yield return new WaitForSecondsRealtime(1f);
                Check("new robot: [R] switches the project the day it starts", () => bot.Current?.GearId == other.g.Id && bot.Current.Track == other.track ? null : $"still {bot.Current?.GearId}/{bot.Current?.Track}");
                Net.Send(new Request { Type = "retarget", Robot = n, GearId = "v_shovel", Track = "effect" });
                yield return new WaitForSecondsRealtime(1f);
                Check("new robot: and back again", () => bot.Current?.GearId == "v_shovel" && bot.Current.Track == "effect" ? null : $"now {bot.Current?.GearId}/{bot.Current?.Track}");
            }
            else Note($"switching projects not checked: a dust pan has {dustOpts.Count} project(s) here");
            // 0.19.0: the same switch from the terminal, RND PICK NAME [STAT] [BENCH], and its refusals
            if (other.g != null && other.g.Id != "v_shovel")
            {
                var said = ProjectPick.Text($"{ProjectsPage.Heading(other.g)} {bot.Name}");
                yield return new WaitForSecondsRealtime(1f);
                Check("RND PICK: picks a project for the scrap on a bench", () => !said.Contains("will research") ? said.Replace("\n", " | ")
                    : bot.Current?.GearId == other.g.Id ? null : $"still {bot.Current?.GearId}/{bot.Current?.Track}");
                said = ProjectPick.Text($"shovel damage {bot.Name}");
                yield return new WaitForSecondsRealtime(1f);
                Check("RND PICK SHOVEL DAMAGE: picks a stat, and back", () => bot.Current?.GearId == "v_shovel" && bot.Current.Track == "effect" ? null : said.Replace("\n", " | "));
            }
            Check("RND PICK: an unknown name is refused", () => ProjectPick.Text("zzqqx").Contains("No research project matches") ? null : "not refused");
            var nofeed = ProjectsPage.Look().Visible.FirstOrDefault(g => S.Robots.All(rb => rb.Current == null || !Catalog.Feeds(g, rb.Current.InputItem)));
            if (nofeed != null)
                Check("RND PICK: a project the bench's scrap can't research is refused, saying why", () =>
                    ProjectPick.Text(ProjectsPage.Heading(nofeed) + " " + bot.Name) is var t && t.Contains("can't research") && bot.Current?.GearId == "v_shovel" ? null : t.Replace("\n", " | "));
            SetDays(0);
            for (float t = 0; t < 10 && bot.Current != null && !bot.Current.Done; t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);
            Research.Handle(new Request { Type = "confirm", Robot = n }, Me);
            SetDays(2);
            Check("new robot: finishes research", () => bot.Current != null ? "still researching" : shovel.EffectLevel > level || shovel.EffectCopies > copies ? null : "nothing improved");

            // ...and making gear
            var make = FirstShopGear(); // passives aren't made any more (2026-12-05)
            Net.Send(new Request { Type = "make", Robot = n, GearId = make.Id });
            yield return new WaitForSecondsRealtime(1.5f);
            Check("new robot: starts making gear", () => bot.Making?.GearId == make.Id ? null : "didn't start");
            SetDays(0);
            for (float t = 0; t < 10 && !bot.Ready.ContainsKey(make.Id); t += 0.5f) yield return new WaitForSecondsRealtime(0.5f);
            SetDays(days, timeLeft);
            yield return new WaitForSecondsRealtime(1f);
            Check("new robot: makes gear, ready on its bench", () => !bot.Ready.TryGetValue(make.Id, out var have) || have < 1 ? "nothing ready" : st.ReadyVisual == null ? "no package on its bench" : null);
            Research.Handle(new Request { Type = "stopmake", Robot = n }, Me);

            Check("new robot: is saved", () =>
            {
                Store.Save();
                var path = System.IO.Path.Combine(Application.persistentDataPath, "CompanyRnD", GameNetworkManager.Instance.currentSaveFileName + ".json");
                var saved = Newtonsoft.Json.JsonConvert.DeserializeObject<SaveState>(System.IO.File.ReadAllText(path));
                return saved.Robots.Count == before + 1 && saved.Robots[n].Name == bot.Name && saved.Robots[n].Palette == colour && saved.Robots[n].Placed ? null : "the save doesn't match it";
            });
        }
    }
}
