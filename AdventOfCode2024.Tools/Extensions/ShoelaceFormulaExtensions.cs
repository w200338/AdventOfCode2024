namespace AdventOfCode2024.Tools.Extensions;

using Mathematics.Vectors;

public static class ShoelaceFormulaExtensions
{
    /// <summary>
    /// Use Shoelace formula and Pick's theorem to get area of a polygon
    /// </summary>
    /// <param name="corners"></param>
    /// <returns></returns>
    public static long ShoelaceFormulaArea(this List<Vector2Int> corners)
    {
        Vector2Int start = corners.Last();
        long area = 0;
        foreach (Vector2Int end in corners)
        {
            area += start * end;
            start = end;
        }

        area /= 2;

        long perimeterLength = 0;
        for (int i = 1; i < corners.Count; i++)
        {
            perimeterLength += corners[i - 1].DistanceManhattan(corners[i]);
        }

        area += perimeterLength / 2;
        area += 1;

        return area;
    }

    /// <summary>
    /// Use Shoelace formula and Pick's theorem to get area of a polygon
    /// </summary>
    /// <param name="corners"></param>
    /// <returns></returns>
    public static long ShoelaceFormulaArea(this List<Vector2Long> corners)
    {
        Vector2Long start = corners.Last();
        long area = 0;
        foreach (Vector2Long end in corners)
        {
            area += start * end;
            start = end;
        }

        area /= 2;

        long perimeterLength = 0;
        for (int i = 1; i < corners.Count; i++)
        {
            perimeterLength += corners[i - 1].DistanceManhattan(corners[i]);
        }

        area += perimeterLength / 2;
        area += 1;

        return area;
    }
}
