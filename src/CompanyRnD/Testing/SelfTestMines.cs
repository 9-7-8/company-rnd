using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace CompanyRnD
{
    /// <summary>--rnd-mines (5ho): lands three times with the mines as the facility and checks that no broken robot is in the
    /// first room, above the elevator (her answer, 2026-12-08: "It should be down the elevator. It can be close to the
    /// elevator, but it should never spawn in that first room"), and that the one placed near the entrance is a short walk
    /// from where the elevator lets you out.</summary>
    internal static partial class SelfTest
    {
        internal static bool Mines => HasFlag("--rnd-mines");
        const int MinesKind = 4; // the game's dungeon type for the mines

        static IEnumerator MinesRun()
        {
            // LethalLevelLoader picks the facility itself, so it can't be forced: Offense has the mines about 4 landings in 5
            moonScene = "Level7Offense";
            int mines = 0;
            for (int round = 1; round <= 7 && mines < 3; round++)
            {
                var ok = new bool[1];
                yield return LandOnMoon($"mines landing {round}", ok);
                if (!ok[0]) { Fail($"mines landing {round}", "didn't land"); break; }
                yield return new WaitForSecondsRealtime(5f);
                var lift = Object.FindObjectOfType<MineshaftElevatorController>();
                if (lift == null) Note($"landing {round}: not the mines (dungeon type {RoundManager.Instance.currentDungeonType}), so it doesn't count");
                else
                {
                    mines++;
                    float floor = NearEntrance.RoomFloor(lift);
                    var robots = Object.FindObjectsOfType<GrabbableObject>().Where(g => g.itemProperties == BrokenRobotItem.Item && !g.isInShipRoom).ToList();
                    Note($"mines {round}: {robots.Count} broken robots (by chance {BrokenRobotOnEveryMoon.ByChanceLast}, moved near the entrance {BrokenRobotOnEveryMoon.MovedLast}, "
                        + $"moved out of the first room {BrokenRobotOnEveryMoon.OutOfFirstRoomLast}, added {BrokenRobotOnEveryMoon.AddedLast}); first room above y={floor:0.0}; "
                        + $"elevator bottom {lift.elevatorBottomPoint.position}; robots at {string.Join(", ", robots.Select(r => r.transform.position.ToString("F1")))}; walk from the bottom {NearEntrance.LastDistance:0.0} m");
                    Check($"mines {round}: there's a broken robot", () => robots.Count > 0 ? null : "none");
                    Check($"mines {round}: no broken robot is in the first room", () =>
                        robots.Where(r => r.transform.position.y >= floor).Select(r => r.transform.position.ToString("F1")).ToList() is var up && up.Count == 0 ? null : $"{up.Count} up there: {string.Join(", ", up)}");
                    Check($"mines {round}: the placed one is on walkable ground below the elevator, a short walk from it", () =>
                        BrokenRobotOnEveryMoon.PlacedLast is Vector3 at
                            ? !NavMesh.SamplePosition(at, out _, 2f, NavMesh.AllAreas) ? $"not near walkable ground ({at})"
                            : at.y >= floor ? "in the first room"
                            : NearEntrance.LastDistance > NearEntrance.MaxDistance + 0.5f ? $"{NearEntrance.LastDistance:0.0} m walk (the nearest spots there are)" : null
                            : "none was placed");
                }
                yield return LeaveMoon($"mines landing {round}");
            }
            moonScene = null;
            Check("mines: landed in the mines at least twice", () => mines >= 2 ? null : $"{mines} times in 7 landings");
            Check("no Company R&D errors in the log", () => errors.Count == 0 ? null : $"{errors.Count} error(s); first: {errors[0]}");
        }
    }
}
