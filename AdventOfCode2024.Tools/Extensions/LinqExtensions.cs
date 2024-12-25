namespace AdventOfCode2024.Tools.Extensions;

using System.Collections.Generic;
using System.Linq;

public static class LinqExtensions
{
    // https://stackoverflow.com/a/33336576
    public static IEnumerable<IEnumerable<T>> DifferentCombinations<T>(this IEnumerable<T> elements, int k)
    {
        if (k == 0)
        {
            return new[] { Array.Empty<T>() };
        }
        
        return elements.SelectMany((e, i) =>
                elements.Skip(i + 1).DifferentCombinations(k - 1).Select(c => new[] { e }.Concat(c)));
    }

    public static IEnumerable<(string Left, string Right)> SplitInTwo(this IEnumerable<string> elements, char splitChar) =>
        elements.Select(e =>
        {
            string[] split = e.Split(splitChar);
            return (split[0], split[1]);
        });

    public static void AddRange<T>(this HashSet<T> hashset, IEnumerable<T> elements)
    {
        foreach (T element in elements)
        {
            hashset.Add(element);
        }
    }
}