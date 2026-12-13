namespace AdventOfCode2026.DayTwo;

public class RobotState
{
    public char CurrentWaypoint { get; private set; }
    public int DistanceTravelled { get; private set; }

    public RobotState(char currentWaypoint)
    {
        CurrentWaypoint = currentWaypoint;
        DistanceTravelled = 0;
    }

    public void Move(char toWaypoint)
    {
        var distance = Waypoints.DistanceBetweenWaypoints(CurrentWaypoint, toWaypoint);
        DistanceTravelled += distance;
        CurrentWaypoint = toWaypoint;
    }
}
