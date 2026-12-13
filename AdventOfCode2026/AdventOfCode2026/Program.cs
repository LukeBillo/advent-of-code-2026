using AdventOfCode2026.DayOne;
using AdventOfCode2026.DayTwo;
using AdventOfCode2026.Shared;

var puzzleSolutionsByDay = new Dictionary<int, IDayPuzzleSolution>
{
    { 1, new DayOnePuzzleSolution() },
    { 2, new DayTwoPuzzleSolution() },
};

const int dayToRun = 2;

if (!puzzleSolutionsByDay.TryGetValue(dayToRun, out var solution))
{
    Console.WriteLine($"No puzzle solution has been registered for day {dayToRun}.");
    return;
}

var puzzleInput = PuzzleInputLoader.Load(2026, dayToRun);
var output = await solution.Solve(puzzleInput);

Console.WriteLine(output);
