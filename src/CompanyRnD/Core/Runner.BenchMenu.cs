using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using UnityEngine;

namespace CompanyRnD
{
    // What a bench offers for the held item, what the player looks at, and the bench menu. See Runner.cs.
    internal partial class Runner
    {
        /// <summary>Scrap, or any item a recipe asks for (vanilla gear for its upgrades, stun grenades, specimens). Not our own gear,
        /// and (0.20.0) nothing bought in a store and no money scrap (Bought.Refusal).</summary>
        internal static bool Researchable(GrabbableObject held) => KindResearchable(held) && Bought.Refusal(held) == null;

        /// <summary>Would this kind of item be research scrap, whatever its own history (bought or found)?</summary>
        internal static bool KindResearchable(GrabbableObject held) =>
            held != null && !(held is GearItem) && !(held is KitItem) && !Weapons.IsCopy(held.itemProperties.itemName) && !(held is RagdollGrabbableObject) && (held.itemProperties.isScrap || KeyResearch.IsKey(held) || Catalog.GearFedBy(held.itemProperties.itemName).Any());

        /// <summary>Every project this item could start, in a sensible order: unlocks first.</summary>
        static List<(GearDef g, string track, string label)> Options(string itemName, Project onBench)
        {
            // the project on the bench is in the list even if this robot's own research is what makes it look "taken"
            return Options(itemName);
        }

        internal static List<(GearDef g, string track, string label)> Options(string itemName)
        {
            var list = new List<(GearDef, string, string)>();
            // 0.20.6: a key also goes to every project already started (KeyResearch)
            foreach (var g in KeyResearch.FedBy(itemName))
            {
                if (g.Id == "robot") { list.Add((g, "repair", "Repair into a new robot")); continue; }
                void Add(string track, string label) { if (Research.CanResearch(g, track)) list.Add((g, track, label)); }
                if (g.Vanilla != null)
                {
                    // vanilla gear: straight to its upgrade tracks
                    Add("effect", $"{g.Vanilla}: stronger");
                    Add("duration", g.Id == "v_shotgun" ? "Shotgun: holds more shells" : $"{g.Vanilla}: lasts longer");
                    Add("cooldown", $"{g.Vanilla}: faster");
                    continue;
                }
                Add("unlock", $"Unlock {g.Name}");
                Add("effect", $"{g.Name}: {(g.Battery > 0 ? "more damage" : "stronger")}");
                Add("duration", $"{g.Name}: {(g.Look != null ? "more uses" : "lasts longer")}");
                Add("yield", $"{g.Name}: cheaper ({Research.Price(g, Store.S.Progress(g.Id))} credits now)");
                Add("cooldown", $"{g.Name}: {(g.Battery > 0 ? "more shots per charge" : "recharges faster")}");
            }
            return list.OrderBy(o => o.Item2 == "unlock" ? 0 : 1).ToList();
        }

        static void FindLookTarget(PlayerControllerB p)
        {
            lookRobot = -1; lookScrap = false; lookReady = false;
            if (p.gameplayCamera == null) return;
            var cam = p.gameplayCamera.transform;
            var ray = new Ray(cam.position, cam.forward);
            float best = 3f;
            for (int i = 0; i < Stations.All.Count && i < Store.S.Robots.Count; i++)
            {
                var st = Stations.All[i];
                if (Stations.LookingAtReady(st, ray)) { lookRobot = i; lookReady = true; return; }
                if (Stations.LookingAtScrap(st, ray)) { lookRobot = i; lookScrap = true; return; }
                if (st.BenchCol != null && st.BenchCol.Raycast(ray, out var hit, best)) { best = hit.distance; lookRobot = i; }
            }
        }

        // ---------------- the bench menu ----------------
        static void OpenMenu(PlayerControllerB p, int robot)
        {
            menuRobot = robot;
            if (Store.S.Robots[robot].Current == null) Stations.PlayOnce(robot, "Wave", 1.8f);
            TerminalMenu.Open(p, $"Company R&D  //  {Store.S.Robots[robot].Name}", () => MenuRows(p, robot));
        }

        static void CloseMenu()
        {
            TerminalMenu.Close();
            menuRobot = -1;
        }

        static List<TerminalMenu.Row> MenuRows(PlayerControllerB p, int i)
        {
            var S = Store.S;
            var rows = new List<TerminalMenu.Row>();
            void Line(string t) => rows.Add(new TerminalMenu.Row { Text = t });
            if (i >= S.Robots.Count) return rows;
            var robot = S.Robots[i];

            if (robot.Making != null)
            {
                var mg = Catalog.Get(robot.Making.GearId);
                Line($"Status: making {mg?.Name} ({Research.Yield(robot.Making.GearId)} per run, ready on the deadline day, repeats)");
                if (CanManage) rows.Add(new TerminalMenu.Row { Text = $"Stop making {mg?.Name}", OnChoose = () => Net.Send(new Request { Type = "stopmake", Robot = i }) });
            }
            else if (robot.Current != null)
            {
                var g = Catalog.Get(robot.Current.GearId);
                Line($"Status: researching {g?.Name} ({Research.TrackName(robot.Current.Track)})");
                Line($"Sample: {robot.Current.InputItem}");
                Line(robot.Current.Done ? "Finished! Close this, look at the bench and press [E] to confirm it."
                    : robot.Current.CancelAllowed ? "Today only: look at the bench and press [R] to change the project, or take the sample back to cancel."
                    : "Locked in. Done on the deadline day.");
            }
            else
            {
                Line("Status: idle");
                Line("To research: hold scrap at the bench, press [E]. [R] changes the project.");
            }
            Line("");
            if (CanManage)
            {
                rows.Add(new TerminalMenu.Row { Text = "Rename robot", OnChoose = () => TerminalMenu.StartTyping(robot.Name, n => Net.Send(new Request { Type = "rename", Robot = i, Name = n })) });
                rows.Add(new TerminalMenu.Row { Text = "Random name", OnChoose = () => Net.Send(new Request { Type = "rename", Robot = i, Name = Names.Random() }) });
                rows.Add(new TerminalMenu.Row { Text = "Move station", OnChoose = () => { CloseMenu(); Mover.Begin(i); } });
            }
            Line("");
            // robots only make gear, for free; buying is on the ship's terminal (the user, 2026-11-28)
            Line("Gear this robot can make for free  (to buy gear, type CRD STORE on the ship's terminal)");
            bool any = false;
            foreach (var g in Catalog.Active)
            {
                if (g.Id == "robot" || Catalog.IsPassive(g)) continue; // passives: permanent once researched, listed below
                var pr = S.Progress(g.Id);
                if (!pr.Unlocked) continue;
                any = true;
                var gear = g;
                float mine = Effects.LevelOf(p, g.Id);
                string about = Catalog.Summary(g, pr);
                Line($"{g.Name}  // {about}" + (mine > 0 ? "  [you have it]" : ""));
                if (CanManage && !robot.Busy)
                    rows.Add(new TerminalMenu.Row
                    {
                        Text = $"  Have {robot.Name} make it  ({Research.Yield(g.Id)} per run, free, ready on the deadline day)",
                        OnChoose = () => Net.Send(new Request { Type = "make", Robot = i, GearId = gear.Id }),
                    });
            }
            if (!any) Line("  Nothing unlocked yet.");

            // the user, 2026-12-05: researched passive upgrades just work, for everyone, for the rest of the game
            var perm = Catalog.Active.Where(g => Catalog.IsPassive(g) && S.Progress(g.Id).Unlocked).ToList();
            if (perm.Count > 0)
            {
                Line("");
                Line("Permanent upgrades (the whole crew, for the rest of the game)");
                foreach (var g in perm) Line($"{g.Name}  // {Catalog.Summary(g, S.Progress(g.Id))}");
            }

            if (Plugin.Config2.Spoilers.Value)
            {
                Line("");
                Line("All projects (spoilers on)");
                foreach (var g in Catalog.Active) Line($"  {g.Name}: {string.Join(", ", g.Items)} or [{string.Join(", ", g.Tags)}]");
            }
            return rows;
        }
    }
}
