namespace AdventOfCode2024.Days.Day01;

public class Day01 : BaseDay
{
    /// <inheritdoc />
    public override string Part1()
    {
        var inputs = InputAsStrings
            .Select(s => s.Split("   "))
            .Select(a => (int.Parse(a[0]), int.Parse(a[1])))
            .ToList();

        var inputLeft = inputs.Select(i => i.Item1).OrderBy(a => a).ToList();
        var inputRight = inputs.Select(i => i.Item2).OrderBy(a => a).ToList();

        long result = 0;
        for (var i = 0; i < inputLeft.Count; i++)
        {
            result += Math.Abs(inputLeft[i] - inputRight[i]);
        }

        return result.ToString();
    }

    /// <inheritdoc />
    public override string Part2()
    {
        var inputs = InputAsStrings
            .Select(s => s.Split("   "))
            .Select(a => (int.Parse(a[0]), int.Parse(a[1])))
            .ToList();

        var inputLeft = inputs.Select(i => i.Item1).OrderBy(a => a).ToList();
        var inputRight = inputs.Select(i => i.Item2).OrderBy(a => a).ToList();

        Dictionary<int, int> counts = new Dictionary<int, int>();

        for (var i = 0; i < inputRight.Count; i++)
        {
            if (counts.ContainsKey(inputRight[i]))
            {
                counts[inputRight[i]]++;
            }
            else
            {
                counts[inputRight[i]] = 1;
            }
        }

        long total = 0;
        for (var i = 0; i < inputLeft.Count; i++)
        {
            if (counts.ContainsKey(inputLeft[i]))
            {
                total += inputLeft[i] * counts[inputLeft[i]];
            }
        }

        return total.ToString();
    }
}