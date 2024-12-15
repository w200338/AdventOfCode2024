namespace AdventOfCode2024.Days.Day14;

using System.Text;

public class Day14 : BaseDay
{
    /// <inheritdoc />
    public override string Part1()
    {
        List<Robot> robots = new List<Robot>();
        foreach (string line in InputAsStrings)
        {
            List<int> numbers = line.ExtractNumbers(includeNegatives: true).Select(i => (int)i).ToList();

            robots.Add(
                new Robot
                {
                    Position = new Vector2Int(numbers[0], numbers[1]),
                    Velocity = new Vector2Int(numbers[2], numbers[3])
                });
        }

        //var bounds = new RectangleInt(Vector2Int.Zero, new Vector2Int(101, 103));
        var bounds = new RectangleInt(Vector2Int.Zero, new Vector2Int(101, 103));
        
        for (int i = 0; i < 100; i++)
        {
            foreach (Robot robot in robots)
            {
                robot.Position += robot.Velocity;
                robot.Position %= bounds.Size;
            }
        }

        // TODO: split into 4 quadrants
        // TODO: multiply robots everywhere
        var quadrantSize = new Vector2Int(bounds.Size.X / 2, bounds.Size.Y / 2);
        var quadrants = new List<RectangleInt>
        {
            new RectangleInt(new Vector2Int(-1, -1), quadrantSize),
            new RectangleInt(new Vector2Int(quadrantSize.X + 1, -1), quadrantSize),
            new RectangleInt(new Vector2Int(quadrantSize.X + 1, quadrantSize.Y + 1), quadrantSize),
            new RectangleInt(new Vector2Int(-1, quadrantSize.Y + 1), quadrantSize),
        };

        List<int> robotsPerQuadrant = [0,0,0,0];
        foreach (Robot robot in robots)
        {
            for (int i = 0; i < quadrants.Count; i++)
            {
                if (quadrants[i].IsInRectangle(robot.Position))
                {
                    robotsPerQuadrant[i]++;
                    break;
                }
            }
        }

        return (robotsPerQuadrant[0] * robotsPerQuadrant[1] * robotsPerQuadrant[2] * robotsPerQuadrant[3]).ToString();
        // not 86442132
    }

    /// <inheritdoc />
    public override string Part2()
    {
        List<Robot> robots = new List<Robot>();
        foreach (string line in InputAsStrings)
        {
            List<int> numbers = line.ExtractNumbers(includeNegatives: true).Select(i => (int)i).ToList();

            robots.Add(
                new Robot
                {
                    Position = new Vector2Int(numbers[0], numbers[1]),
                    Velocity = new Vector2Int(numbers[2], numbers[3])
                });
        }

        //var bounds = new RectangleInt(Vector2Int.Zero, new Vector2Int(101, 103));
        var bounds = new RectangleInt(Vector2Int.Zero, new Vector2Int(101, 103));

        StringBuilder sb = new StringBuilder((bounds.Size.X + 1) * (bounds.Size.Y + 1));
        int i = 0;
        while (true)
        {
            i++;
            foreach (Robot robot in robots)
            {
                robot.Position += robot.Velocity;
                robot.Position %= bounds.Size;
            }

            // robots all in unique positions
            if (robots.Select(r => r.Position).Distinct().Count() != robots.Count)
            {
                continue;
            }

            // print grid
            sb.Clear();
            sb.AppendLine("step " + i);

            for (int y = 0; y < bounds.Size.Y; y++)
            {
                for (int x = 0; x < bounds.Size.X; x++)
                {
                    sb.Append(robots.Any(r => r.Position == new Vector2Int(x, y)) ? '#' : '.');
                }

                sb.AppendLine();
            }

            sb.AppendLine();
            Console.WriteLine(sb.ToString());

            return i.ToString();
        }
    }

    private class Robot
    {
        public Vector2Int Position { get; set; }

        public Vector2Int Velocity { get; set; }
    }
}
