using AdventOfCode2026.Shared;

namespace AdventOfCode2026.DayTwo;

public class DayTwoPuzzleSolution : IDayPuzzleSolution
{
    public Task<string> Solve(string puzzleInput)
    {
        var waypointInstructions = puzzleInput.Select(c => c).Where(Waypoints.IsValid);
        return PartTwo([.. waypointInstructions]);
    }

    private static Task<string> PartOne(IEnumerable<char> waypointInstructions)
    {
        var robotState = new RobotState(Waypoints.Red);

        foreach (var waypointInstruction in waypointInstructions)
        {
            robotState.Move(waypointInstruction);

            Console.WriteLine(
                $"[Debug] Robot at: {robotState.CurrentWaypoint}, distance: {robotState.DistanceTravelled}"
            );
        }

        return Task.FromResult(robotState.DistanceTravelled.ToString());
    }

    private static Task<string> PartTwo(List<char> waypointInstructions)
    {
        var robotState = new RobotState(Waypoints.Red);
        var numberOfInstructions = waypointInstructions.Count;

        for (var i = 0; i < numberOfInstructions; i++)
        {
            var furthestPossibleInstruction = waypointInstructions
                .Distinct()
                .MaxBy(c => Waypoints.DistanceBetweenWaypoints(robotState.CurrentWaypoint, c));

            robotState.Move(furthestPossibleInstruction);

            Console.WriteLine(
                $"[Debug] Robot at: {robotState.CurrentWaypoint}, distance: {robotState.DistanceTravelled}"
            );

            waypointInstructions.Remove(furthestPossibleInstruction);
        }

        return Task.FromResult(robotState.DistanceTravelled.ToString());
    }
}
