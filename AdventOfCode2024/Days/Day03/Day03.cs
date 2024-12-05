namespace AdventOfCode2024.Days.Day03;

using System.Text.RegularExpressions;

public class Day03 : BaseDay
{
    private Regex _regex = new Regex(@"mul\(\d+\,\d+\)");

    /// <inheritdoc />
    public override string Part1()
    {
        long total = 0;

        foreach (string inputAsString in InputAsStrings)
        {
            var matches = _regex.Matches(inputAsString);

            foreach (Match match in matches)
            {
                int[] numbers = match.Value
                    .Split([',', '(', ')'], StringSplitOptions.RemoveEmptyEntries)
                    .Skip(1)
                    .Select(int.Parse)
                    .ToArray();

                total += numbers[0] * numbers[1];
            }
        }

        return total.ToString();
    }

    /// <inheritdoc />
    public override string Part2()
    {
        Regex doRegex = new Regex(@"do(n't)?\(\)");

        long total = 0;

        var totalInput = string.Join("", InputAsStrings);

        //foreach (string inputAsString in InputAsStrings)
        //{
            var matches = _regex.Matches(totalInput);
            var doMatches = doRegex.Matches(totalInput);

            foreach (Match match in matches)
            {
                Match? lastDoOrDont = doMatches.LastOrDefault(m => m.Index < match.Index);
                bool execute = lastDoOrDont is null || lastDoOrDont.Groups[0].Value == "do()";

                if (!execute)
                {
                    continue;
                }

                int[] numbers = match.Value
                    .Split([',', '(', ')'], StringSplitOptions.RemoveEmptyEntries)
                    .Skip(1)
                    .Select(int.Parse)
                    .ToArray();

                total += numbers[0] * numbers[1];
            }
        //}


        return total.ToString();

        // NOT 85698778
        // NOT 13640632
        // 83595109
    }
}
