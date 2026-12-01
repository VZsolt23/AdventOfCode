using AdventOfCode.Core.Enums;

namespace AdventOfCode.Solutions.Y2026.Utilities;

public static class SolutionHelpers
{
    public static IOrderedEnumerable<T> OrderBy<T, TKey>(this IEnumerable<T> source, Func<T, TKey> keySelector,
        SortingType sorting) => sorting == SortingType.Asc
        ? source.OrderBy(keySelector)
        : source.OrderByDescending(keySelector);
}
