namespace AdventOfCode2024.Tools.Extensions;

public static class ListExtensions
{
    public static IEnumerable<(T First, T Second)> CreatePairs<T>(this List<T> input) =>
        input.SelectMany((first, i) => input.Skip(i + 1).Select(second => (first, second)));
}
