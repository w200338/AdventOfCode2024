namespace AdventOfCode2024.Days.Day19;

public class Day19 : BaseDay
{
    /// <inheritdoc />
    public override string Part1()
    {
        var inputParts = Input.Split("\r\n\r\n");
        List<string> patterns = inputParts[0].Split(", ").ToList();

        List<string> designs = inputParts[1].Split("\r\n").ToList();

        long possible = 0;
        foreach (string targetDesign in designs)
        {
            if (TryMakePattern(targetDesign, patterns, ""))
            {
                possible++;
            }
        }

        return possible.ToString();
    }

    /// <inheritdoc />
    public override string Part2()
    {
        var inputParts = Input.Split("\r\n\r\n");
        List<string> patterns = inputParts[0].Split(", ").ToList();

        List<string> designs = inputParts[1].Split("\r\n").ToList();

        long possible = 0;
        foreach (string targetDesign in designs)
        {
            possible += TryMakePattern2(targetDesign, patterns, "", new Dictionary<string, long>());
        }

        return possible.ToString(); // not 1271551994
    }

    private long TryMakePattern2(string targetDesign, List<string> availablePatterns, string currentDesign, Dictionary<string, long> cache)
    {
        if (cache.TryGetValue(currentDesign, out long patternCount))
        {
            return patternCount;
        }

        long total = 0;

        if (targetDesign.StartsWith(currentDesign))
        {
            if (targetDesign == currentDesign)
            {
                return 1;
            }

            foreach (string design in availablePatterns)
            {
                total += TryMakePattern2(targetDesign, availablePatterns, currentDesign + design, cache);
            }
        }

        cache[currentDesign] = total;

        return total;
    }

    private bool TryMakePattern(string targetDesign, List<string> availablePatterns, string currentDesign)
    {
        if (targetDesign.StartsWith(currentDesign))
        {
            if (targetDesign == currentDesign)
            {
                return true;
            }

            foreach (string design in availablePatterns)
            {
                if (TryMakePattern(targetDesign, availablePatterns, currentDesign + design))
                {
                    return true;
                }
            }
        }

        return false;
    }
}
