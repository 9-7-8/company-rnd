using System.Collections;
using System.Linq;

namespace CompanyRnD
{
    /// <summary>The user's morning-review answers, 2026-12-05: a reminder on landing at the Company when a finished research
    /// waits to be confirmed (Q9), and research fired before it was confirmed counting as still in progress (Q6).</summary>
    internal static partial class SelfTest
    {
        /// <summary>A passive upgrade nobody has unlocked, for a research that is never confirmed (so nothing else changes).</summary>
        static GearDef UnconfirmedGear() => Catalog.Gear.FirstOrDefault(g => Catalog.IsPassive(g) && g.Items.Length > 0 && Rules.On(g.Id) && !Store.S.Progress(g.Id).Unlocked);

        /// <summary>Puts a finished, unconfirmed research on robot 0, if it's free. Returns it, or null.</summary>
        static Project PlantWaitingResearch()
        {
            var g = UnconfirmedGear();
            if (g == null || Store.S.Robots.Count == 0 || Store.S.Robots[0].Busy) return null;
            var pr = new Project { GearId = g.Id, Track = "unlock", InputItem = g.Items[0], FinishQuota = -1, Done = true };
            Store.S.Robots[0].Current = pr;
            Store.Save(); Net.BroadcastState();
            Note($"landing reminder: robot 0 left waiting with a finished {g.Id} unlock; message: {ConfirmReminder.Message()}");
            return pr;
        }

        static void ClearWaitingResearch(Project pr)
        {
            foreach (var r in Store.S.Robots) if (r.Current == pr) r.Current = null;
            Store.Save(); Net.BroadcastState();
        }

        static IEnumerator FiredBeforeConfirm()
        {
            var S = Store.S;
            var g = UnconfirmedGear();
            if (g == null || S.Robots.Count == 0 || S.Robots[0].Busy) { Note("fired before confirming: skipped (no free robot or no locked passive upgrade)"); yield break; }
            var robot = S.Robots[0];

            int shown = ConfirmReminder.Shown;
            ConfirmReminder.OnLanded();
            Check("no landing reminder when nothing is waiting", () => ConfirmReminder.Shown == shown && ConfirmReminder.Message() == null ? null : "it was shown");

            foreach (var how in new[] { ResearchOnFiring.Keep, ResearchOnFiring.Restart, ResearchOnFiring.Delete })
            {
                var pr = new Project { GearId = g.Id, Track = "unlock", InputItem = g.Items[0], FinishQuota = -1, Done = true };
                robot.Current = pr;
                Research.FiredResearch(how);
                string want = how == ResearchOnFiring.Keep ? "still waits at the robot" : how == ResearchOnFiring.Restart ? "is back in progress" : "is removed";
                Check($"fired before confirming, {how}: not applied, and it {want}", () =>
                    S.Progress(g.Id).Unlocked ? "the result was applied"
                    : how == ResearchOnFiring.Keep ? (robot.Current == pr && pr.Done ? null : "it isn't waiting any more")
                    : how == ResearchOnFiring.Restart ? (robot.Current == pr && !pr.Done ? null : $"current={robot.Current != null} done={pr.Done}")
                    : robot.Current == null ? null : "it's still there");
                robot.Current = null;
            }
            Store.Save(); Net.BroadcastState();
            yield break;
        }
    }
}
