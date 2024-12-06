namespace AdventOfCode2024.Days.Day06;

using Tools.Enums;

public class Day06 : BaseDay
{
    /// <inheritdoc />
    public override string Part1()
    {
        Grid2D<char> grid = InputAsGrid;

        Vector2Int position = Vector2Int.Zero;
        for (int y = 0; y < grid.Height; y++)
        {
            for (int x = 0; x < grid.Width; x++)
            {
                if (grid[x, y] == '^')
                {
                    position = new Vector2Int(x, y);
                    break;
                }
            }

            if (position != Vector2Int.Zero)
            {
                break;
            }
        }

        var direction = Direction.Up;
        var collectedPositions = new List<VisitPosition> { new VisitPosition { Direction = direction, Position = position } };

        while (true)
        {
            Vector2Int forwardPos = position + DirectionToCoordinates(direction);

            // End of the grid
            if (!grid.Bounds.IsInRectangle(forwardPos))
            {
                break;
            }

            // blocked (turn right)
            while (grid[forwardPos] == '#')
            {
                direction = direction.TurnRight();
                forwardPos = position + DirectionToCoordinates(direction);
            }

            position = forwardPos;
            collectedPositions.Add(new VisitPosition { Direction = direction, Position = forwardPos });
        }

        return collectedPositions.Select(pos => pos.Position).Distinct().Count().ToString();
    }

    /// <inheritdoc />
    public override string Part2()
    {
        Grid2D<char> grid = InputAsGrid;

        Vector2Int startPosition = Vector2Int.Zero;
        for (int y = 0; y < grid.Height; y++)
        {
            for (int x = 0; x < grid.Width; x++)
            {
                if (grid[x, y] == '^')
                {
                    startPosition = new Vector2Int(x, y);
                    break;
                }
            }

            if (startPosition != Vector2Int.Zero)
            {
                break;
            }
        }

        int total = 0;
        foreach (Grid2D<char>.EnumerationResult enumerationResult in grid.Where(er => er.Item == '.'))
        {
            grid[enumerationResult.Position] = '#';

            if (IsLooped(startPosition, grid))
            {
                total++;
            }

            grid[enumerationResult.Position] = '.';
        }
        

        return total.ToString();
    }

    private bool IsLooped(Vector2Int position, Grid2D<char> grid)
    {
        var direction = Direction.Up;
        var collectedPositions = new HashSet<VisitPosition> { new VisitPosition { Direction = direction, Position = position } };

        while (true)
        {
            Vector2Int forwardPos = position + DirectionToCoordinates(direction);

            // End of the grid
            if (!grid.Bounds.IsInRectangle(forwardPos))
            {
                break;
            }

            // blocked (turn right)
            while (grid[forwardPos] == '#')
            {
                direction = direction.TurnRight();
                forwardPos = position + DirectionToCoordinates(direction);
            }

            position = forwardPos;
            if (!collectedPositions.Add(new VisitPosition { Direction = direction, Position = forwardPos }))
            {
                return true;
            }
        }

        return false;
    }

    private record struct VisitPosition
    {
        public Vector2Int Position { get; set; }

        public Direction Direction { get; set; }
    }

    private Vector2Int DirectionToCoordinates(Direction direction)
    {
        return direction switch
        {
            Direction.Up => Vector2Int.Up,
            Direction.Down => Vector2Int.Down,
            Direction.Left => Vector2Int.Left,
            Direction.Right => Vector2Int.Right,
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
        };
    }
}
