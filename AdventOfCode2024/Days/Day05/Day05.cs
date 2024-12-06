namespace AdventOfCode2024.Days.Day05;

public class Day05 : BaseDay
{
    /// <inheritdoc />
    public override string Part1()
    {
        List<PageRule> rules = new List<PageRule>();

        var inputParts = Input.Split("\r\n\r\n");
        foreach (string rule in inputParts[0].Split("\r\n"))
        {
            string[] parts = rule.Split('|');

            rules.Add(
                new PageRule
                {
                    Before = int.Parse(parts[0]),
                    After = int.Parse(parts[1])
                });
        }

        long checksum = 0;
        foreach (string line in inputParts[1].Split("\r\n"))
        {
            List<int> pages = line.Split(',').Select(int.Parse).ToList();

            bool valid = true;
            foreach (PageRule pageRule in rules)
            {
                if (pages.Contains(pageRule.Before) && pages.Contains(pageRule.After))
                {
                    if (pages.IndexOf(pageRule.Before) > pages.IndexOf(pageRule.After))
                    {
                        valid = false;
                    }
                }
            }

            if (valid)
            {
                checksum += pages[pages.Count / 2];
            }
        }

        return checksum.ToString();
    }

    /// <inheritdoc />
    public override string Part2()
    {
        List<PageRule> rules = new List<PageRule>();

        var inputParts = Input.Split("\r\n\r\n");
        foreach (string rule in inputParts[0].Split("\r\n"))
        {
            string[] parts = rule.Split('|');

            rules.Add(
                new PageRule
                {
                    Before = int.Parse(parts[0]),
                    After = int.Parse(parts[1])
                });
        }

        long checksum = 0;
        //List<Task<int>> tasks = new List<Task<int>>();

        foreach (string line in inputParts[1].Split("\r\n"))
        {
            List<int> pages = line.Split(',').Select(int.Parse).ToList();

            bool valid = ValidatePages(rules, pages);

            if (!valid)
            {
                /*
                tasks.Add(Task.Run(() =>
                {
                    // try to fix the order
                    foreach (List<int> permutation in GetPermutations(pages, pages.Count))
                    {
                        if (ValidatePages(rules, permutation))
                        {
                            return permutation[permutation.Count / 2];
                        }
                    }

                    throw new Exception("no solution found");
                }));
                */

                var relevantRules = rules.Where(r => pages.Contains(r.Before) && pages.Contains(r.After)).ToList();

                for (int i = 0; i < relevantRules.Count; i++)
                {
                    PageRule rule = relevantRules[i];
                    if (!pages.Contains(rule.Before) || !pages.Contains(rule.After))
                    {
                        continue;
                    }

                    if (pages.IndexOf(rule.Before) > pages.IndexOf(rule.After))
                    {
                        int afterIndex = pages.IndexOf(rule.After);
                        int beforeIndex = pages.IndexOf(rule.Before);

                        (pages[beforeIndex], pages[afterIndex]) = (pages[afterIndex], pages[beforeIndex]);

                        i = -1;
                    }
                }

                checksum += pages[pages.Count / 2];
            }
        }

        //var sum = Task.WhenAll(tasks).Result.Sum();
        //return sum.ToString();
        return checksum.ToString();
    }

    private static bool ValidatePages(List<PageRule> rules, List<int> pages)
    {
        bool valid = true;
        foreach (PageRule pageRule in rules)
        {
            if (pages.Contains(pageRule.Before) && pages.Contains(pageRule.After))
            {
                if (pages.IndexOf(pageRule.Before) > pages.IndexOf(pageRule.After))
                {
                    valid = false;
                }
            }
        }

        return valid;
    }

    private static IEnumerable<List<T>> GetPermutations<T>(List<T> list, int length)
    {
        if (length == 1)
        {
            return list.Select(t => new List<T> { t }).ToList();
        }

        return GetPermutations(list, length - 1)
            .SelectMany(t => list.Where(e => !t.Contains(e)),
                (t1, t2) => t1.Concat([t2]).ToList());
    }

    public class PageRule
    {
        public int Before { get; set; }

        public int After { get; set; }
    }
}
