using AdventOfCode.Core.Enums;
using AdventOfCode.Solutions.Y2026.Utilities;

namespace AdventOfCode.Solutions.Y2026;

[Puzzle(2026, 1, "Dusty Shed")]
public sealed class Day01 : ISolution
{
    public object? Part1(PuzzleInput input) => GetResult(input.Raw, SortingType.Desc);

    public object? Part2(PuzzleInput input) => GetResult(input.Raw, SortingType.Asc);

    private static int GetResult(string input, SortingType sortingType)
    {
        var numbers = input.Split('\n')
            .GroupBy(c => c)
            .OrderBy(g => g.Count(), sortingType)
            .Take(3)
            .Select(g => int.Parse(g.Key))
            .ToArray();

        return numbers[0] * numbers[1] * numbers[2];
    }
}
