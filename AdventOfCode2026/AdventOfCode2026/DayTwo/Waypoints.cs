namespace AdventOfCode2026.DayTwo;

public static class Waypoints
{
    public const char Red = 'r';
    public const char Orange = 'o';
    public const char Yellow = 'y';
    public const char Green = 'g';
    public const char Blue = 'b';
    public const char Violet = 'v';

    public static readonly List<char> RepeatingPattern = [Red, Orange, Yellow, Green, Blue, Violet];

    public static bool IsValid(char waypoint) => RepeatingPattern.Contains(waypoint);

    public static int DistanceBetweenWaypoints(char start, char end)
    {
        var indexAtStart = RepeatingPattern.IndexOf(start);
        var indexAtEnd = RepeatingPattern.IndexOf(end);

        var distance = indexAtEnd - indexAtStart;

        if (indexAtEnd <= indexAtStart)
        {
            distance += RepeatingPattern.Count;
        }

        return distance;
    }
}
