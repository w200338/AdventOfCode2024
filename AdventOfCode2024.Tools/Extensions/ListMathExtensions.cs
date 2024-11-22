namespace AdventOfCode2024.Tools.Extensions;

using Mathematics;

public static class ListMathExtensions
{
    /// <summary>
    /// Get the least common multiple for multiple numbers
    /// </summary>
    /// <param name="numbers"></param>
    /// <returns></returns>
    public static long LeastCommonMultiple(this IEnumerable<long> numbers) => numbers.Aggregate(MathUtils.LeastCommonMultiple);
}
