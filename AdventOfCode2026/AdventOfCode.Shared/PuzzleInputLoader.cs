namespace AdventOfCode2026.Shared;

public static class PuzzleInputLoader
{
    private static readonly string[] DayFolderNames =
    [
        "day-one",
        "day-two",
        "day-three",
        "day-four",
        "day-five",
        "day-six",
        "day-seven",
        "day-eight",
        "day-nine",
        "day-ten",
        "day-eleven",
        "day-twelve",
        "day-thirteen",
        "day-fourteen",
        "day-fifteen",
        "day-sixteen",
        "day-seventeen",
        "day-eighteen",
        "day-nineteen",
        "day-twenty",
        "day-twenty-one",
        "day-twenty-two",
        "day-twenty-three",
        "day-twenty-four",
        "day-twenty-five",
    ];

    public static string GetDayFolderName(int day)
    {
        if (day < 1 || day > DayFolderNames.Length)
        {
            throw new ArgumentOutOfRangeException(
                nameof(day),
                day,
                $"Advent of Code days must be between 1 and {DayFolderNames.Length}."
            );
        }

        return DayFolderNames[day - 1];
    }

    public static string Load(int year, int day, string fileName = "input.txt")
    {
        return File.ReadAllText(GetInputPath(year, day, fileName));
    }

    public static string GetInputPath(int year, int day, string fileName = "input.txt")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        var relativePath = Path.Combine("inputs", GetDayFolderName(day), fileName);
        var searchedPaths = new List<string>();

        foreach (var root in GetSearchRoots(year))
        {
            var candidate = Path.GetFullPath(Path.Combine(root, relativePath));

            if (searchedPaths.Contains(candidate))
            {
                continue;
            }

            searchedPaths.Add(candidate);

            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        throw new FileNotFoundException(
            $"Could not find the puzzle input for day {day}. Expected '{fileName}' under "
                + $"'inputs/{GetDayFolderName(day)}'. Searched:{Environment.NewLine}"
                + string.Join(Environment.NewLine, searchedPaths)
        );
    }

    private static IEnumerable<string> GetSearchRoots(int year)
    {
        yield return AppContext.BaseDirectory;

        var currentDirectory = new DirectoryInfo(Directory.GetCurrentDirectory());

        while (currentDirectory is not null)
        {
            yield return currentDirectory.FullName;
            yield return Path.Combine(currentDirectory.FullName, $"AdventOfCode{year}");
            currentDirectory = currentDirectory.Parent;
        }
    }
}
