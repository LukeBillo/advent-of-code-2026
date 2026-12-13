using AdventOfCode2026.Shared;

namespace AdventOfCode2026.DayOne;

public class DayOnePuzzleSolution : IDayPuzzleSolution
{
    public Task<string> Solve(string puzzleInput)
    {
        var lines = puzzleInput.Split("\n").Where(l => !string.IsNullOrWhiteSpace(l));

        var idsByCount = new Dictionary<int, int>();

        foreach (var id in lines.Distinct())
        {
            var count = lines.Count(l => l == id);
            var idParsedAsInteger = int.Parse(id);
            idsByCount.Add(idParsedAsInteger, count);
        }

        return PartTwo(idsByCount);
    }

    private Task<string> PartOne(Dictionary<int, int> idsByCount)
    {
        var topThree = idsByCount
            .OrderByDescending(ibc => ibc.Value)
            .Take(3)
            .Select(idWithCount => idWithCount.Key);

        var multiplied = topThree.Aggregate((current, next) => current * next);
        return Task.FromResult(multiplied.ToString());
    }

    private Task<string> PartTwo(Dictionary<int, int> idsByCount)
    {
        var topThree = idsByCount
            .OrderBy(ibc => ibc.Value)
            .Take(3)
            .Select(idWithCount => idWithCount.Key);

        var multiplied = topThree.Aggregate((current, next) => current * next);
        return Task.FromResult(multiplied.ToString());
    }
}
