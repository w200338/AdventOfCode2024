namespace AdventOfCode2024.Days.Day25;

public class Day25 : BaseDay
{
    /// <inheritdoc />
    public override string Part1()
    {
        var inputGrids = Input.Split("\r\n\r\n")
            .Select(i => i.Split("\r\n").Select(l => l.ToCharArray()).ToArray())
            .Select(c => new Grid2D<char>(c))
            .ToList();

        List<List<int>> keys = new List<List<int>>();
        List<List<int>> locks = new List<List<int>>();

        foreach (var grid in inputGrids)
        {
            bool isKey = grid[0, 0] == '.';

            List<int> currentValues = new List<int>();
            for (int i = 0; i < 5; i++)
            {
                if (isKey)
                {
                    int height = 0;
                    for (int j = 6; j >= 0; j--)
                    {
                        if (grid[i, j] == '.')
                        {
                            height = 6 - j - 1;
                            break;
                        }
                    }

                    currentValues.Add(height);
                }
                else
                {
                    int height = 0;
                    for (int j = 0; j <= 6; j++)
                    {
                        if (grid[i, j] == '.')
                        {
                            height = j - 1;
                            break;
                        }
                    }
                    currentValues.Add(height);
                }
            }

            if (isKey)
            {
                keys.Add(currentValues);
            }
            else
            {
                locks.Add(currentValues);
            }
        }

        long result = 0;
        foreach (List<int> lockPins in locks)
        {
            foreach (List<int> keyPins in keys)
            {
                bool overlap = false;
                for (int i = 0; i < 5; i++)
                {
                    if (lockPins[i] + keyPins[i] >= 6)
                    {
                        overlap = true;
                        break;
                    }
                }

                if (!overlap)
                {
                    result += 1;
                }

            }
        }

        return result.ToString();
    }

    /// <inheritdoc />
    public override string Part2()
    {
        return "Merry christmas!";
    }
}
