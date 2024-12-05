namespace AdventOfCode2024.Days.Day04;

using System.Text;
using System.Text.RegularExpressions;

public class Day04 : BaseDay
{
    private List<Vector2Int> _directions = [new Vector2Int(1, 1), new Vector2Int(-1, -1), new Vector2Int(-1, 1), new Vector2Int(1, -1), new Vector2Int(0, 1), new Vector2Int(0, -1), new Vector2Int(1, 0), new Vector2Int(-1, 0)];

    /// <inheritdoc />
    public override string Part1()
    {
        StringBuilder sb = new StringBuilder();

        int total = 0;

        char[][] input = InputAsCharArray;

        for (int i = 0; i < input.Length; i++)
        {
            for (int j = 0; j < input[0].Length; j++)
            {
                if (input[i][j] != 'X')
                {
                    continue;
                }

                foreach (Vector2Int direction in _directions)
                {
                    sb.Clear();
                    Vector2Int current = new Vector2Int(j, i);
                    while (current.X >= 0 && current.X < input.Length &&
                           current.Y >= 0 && current.Y < input[0].Length &&
                           sb.Length < 4)
                    {
                        sb.Append(input[current.Y][current.X]);
                        current += direction;
                    }

                    if (sb.ToString() == "XMAS" || sb.ToString() == "SAMX")
                    {
                        total++;
                    }
                }
            }
        }

        return total.ToString();
    }

    /// <inheritdoc />
    public override string Part2()
    {
        int total = 0;

        char[][] input = InputAsCharArray;
        string[] validOptions = ["SM", "MS"];

        for (int i = 1; i < input.Length - 1; i++)
        {
            for (int j = 1; j < input[0].Length - 1; j++)
            {
                if (input[i][j] != 'A')
                {
                    continue;
                }

                Vector2Int current = new Vector2Int(i, j);

                List<char> surroundings = _directions
                    .Take(4)
                    .Select(dir => current + dir)
                    .Select(pos => input[pos.X][pos.Y])
                    .ToList();

                if (validOptions.Contains(new string([surroundings[0], surroundings[1]])) && validOptions.Contains(new string([surroundings[2], surroundings[3]])))
                {
                    total++;
                }
            }
        }

        return total.ToString();
        // NOT 1991
    }
}
