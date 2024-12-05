namespace AdventOfCode2024.Days.Day02;

public class Day02 : BaseDay
{
    /// <inheritdoc />
    public override string Part1()
    {
        List<List<int>> inputs = InputAsStrings
            .Select(l => l.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList())
            .ToList();

        int safeCount = 0;

        for (int i = 0; i < inputs.Count; i++)
        {
            var current = inputs[i];

            bool isSafe = true;
            bool allDecreasing = current[1] < current[0];

            for (int j = 0; j < current.Count - 1; j++)
            {
                if (allDecreasing && current[j + 1] > current[j])
                {
                    isSafe = false;
                    break;
                }

                if (allDecreasing == false && current[j + 1] < current[j])
                {
                    isSafe = false;
                    break;
                }

                int difference = Math.Abs(current[j + 1] - current[j]);
                if (difference < 1 || difference > 3)
                {
                    isSafe = false;
                    break;
                }
            }

            if (isSafe)
            {
                safeCount++;
            }
        }


        return safeCount.ToString();
    }

    /// <inheritdoc />
    public override string Part2()
    {
        List<List<int>> inputs = InputAsStrings
            .Select(l => l.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList())
            .ToList();

        int safeCount = 0;

        for (int i = 0; i < inputs.Count; i++)
        {
            var current = inputs[i];

            bool isSafe = IsSafe(current);

            if (isSafe)
            {
                safeCount++;
            }
            else
            {
                for (int j = 0; j < current.Count; j++)
                {
                    var copy = current.ToList();
                    copy.RemoveAt(j);

                    if (IsSafe(copy))
                    {
                        safeCount++;
                        break;
                    }
                }
            }
        }


        return safeCount.ToString();

        return "";
    }

    private static bool IsSafe(List<int> current)
    {
        bool isSafe = true;
        bool allDecreasing = current[1] < current[0];

        for (int j = 0; j < current.Count - 1; j++)
        {
            if (allDecreasing && current[j + 1] > current[j])
            {
                isSafe = false;
                break;
            }

            if (allDecreasing == false && current[j + 1] < current[j])
            {
                isSafe = false;
                break;
            }

            int difference = Math.Abs(current[j + 1] - current[j]);
            if (difference < 1 || difference > 3)
            {
                isSafe = false;
                break;
            }
        }

        return isSafe;
    }
}
