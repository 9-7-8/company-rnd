using System.Collections;
using UnityEngine;

namespace CompanyRnD
{
    // Self-test (0.19.3): looking at a research robot shows its name above its head, and it fades when you look away. See SelfTest.cs.
    internal static partial class SelfTest
    {
        static IEnumerator RobotNamesFlow()
        {
            if (Stations.All.Count == 0 || Stations.All[0].Root == null || !Stations.All[0].Root.activeSelf) { Note("robot names: no robot standing"); yield break; }
            var st = Stations.All[0];
            var root = st.Root.transform;
            var head = st.Head != null ? st.Head.position : root.position + Vector3.up * 1.6f;
            var was = P.transform.position;
            // in front of the robot's bench, about 2.5 m from its head
            var stand = root.position + root.forward * 2.5f; stand.y = root.position.y;
            Teleport(stand, false);
            yield return new WaitForSecondsRealtime(0.5f);
            LookAt(head - Vector3.up * 0.4f);  // LookAt aims 0.4 m above the point given
            yield return new WaitForSecondsRealtime(0.8f);
            string name = Store.S.Robots[0].Name;
            Check("robot name: looking at robot 0 shows its name", () =>
                RobotNames.Looking != 0 ? $"looking at robot {RobotNames.Looking} (stood at {stand}, head {head}, camera {P.gameplayCamera.transform.position})"
                : RobotNames.Shown(0) < 0.99f ? $"faded in only {RobotNames.Shown(0):0.00}"
                : RobotNames.Text(0)?.StartsWith(name.ToUpperInvariant()) == true ? null : $"text: {RobotNames.Text(0)}");
            Check("robot name: second line says what it's doing", () => RobotNames.Text(0)?.Contains(RobotNames.Status(Store.S.Robots[0]).ToUpperInvariant()) == true ? null : $"text: {RobotNames.Text(0)}");
            Plugin.Log.LogInfo("[RNDTEST] robot name label: " + RobotNames.Text(0));
            LookAt(stand + (stand - root.position) * 3f);   // turn away
            yield return new WaitForSecondsRealtime(0.8f);
            Check("robot name: fades when you look away", () => RobotNames.Looking == -1 && RobotNames.Shown(0) <= 0f ? null : $"looking {RobotNames.Looking}, shown {RobotNames.Shown(0):0.00}");
            Teleport(was, false);
            yield return new WaitForSecondsRealtime(0.5f);
        }
    }
}
