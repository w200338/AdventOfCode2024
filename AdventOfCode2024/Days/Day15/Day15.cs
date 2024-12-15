namespace AdventOfCode2024.Days.Day15;

public class Day15 : BaseDay
{
    /// <inheritdoc />
    public override string Part1()
    {
        var inputParts = Input.Split("\r\n\r\n");
        var grid = new Grid2D<char>(inputParts[0].Split("\r\n").Select(x => x.ToCharArray()).ToArray());

        var moves = inputParts[1].ToCharArray();

        Vector2Int robotPos = grid.First(x => x.Item == '@').Position;

        foreach (char move in moves)
        {
            switch (move)
            {
                case '<':
                    TryMove(grid, ref robotPos, Vector2Int.Left);
                    break;

                case '>':
                    TryMove(grid, ref robotPos, Vector2Int.Right);
                    break;

                case '^':
                    TryMove(grid, ref robotPos, Vector2Int.Up);
                    break;

                case 'v':
                    TryMove(grid, ref robotPos, Vector2Int.Down);
                    break;
            }

            //Console.WriteLine(grid.PrintGrid());
        }

        int total = grid
            .Where(x => x.Item == 'O')
            //.Select(x => x.Position - Vector2Int.One)
            .Select(x => x.Y * 100 + x.X)
            .Sum();

        return total.ToString();
    }

    private void TryMove(Grid2D<char> grid, ref Vector2Int robotPos, Vector2Int direction)
    {
        Vector2Int nextPos = robotPos + direction;
        
        if (grid[nextPos] == '#')
        {
            return;
        }
        else if (grid[nextPos] == 'O')
        {
            // try to move boxes
            List<Vector2Int> boxPositions =
            [
                nextPos
            ];

            // find a line of boxes
            while (grid[nextPos + direction * boxPositions.Count] == 'O')
            {
                boxPositions.Add(nextPos + direction * boxPositions.Count);
            }

            // boxes all the way to a wall => can't move
            if (grid[nextPos + direction * boxPositions.Count] == '#')
            {
                return;
            }

            // open space => move boxes
            if (grid[nextPos + direction * boxPositions.Count] == '.')
            {
                grid[nextPos + direction * boxPositions.Count] = 'O';
            }
        }

        grid[robotPos] = '.';
        grid[nextPos]= '@';

        robotPos = nextPos;
    }

    /// <inheritdoc />
    public override string Part2()
    {
        var inputParts = Input.Split("\r\n\r\n");

        List<List<char>> gridData = new List<List<char>>();
        foreach (string line in inputParts[0].Split("\r\n"))
        {
            var gridLine = new List<char>();

            foreach (char c in line)
            {
                switch (c)
                {
                    case '#':
                        gridLine.AddRange(['#', '#']);
                        break;
                    case '.':
                        gridLine.AddRange(['.', '.']);
                        break;

                    case '@':
                        gridLine.AddRange(['@', '.']);
                        break;

                    case 'O':
                        gridLine.AddRange(['[', ']']);
                        break;

                    default:
                        throw new Exception();
                }
            }

            gridData.Add(gridLine);
        }

        Grid2D<char> grid = new Grid2D<char>(gridData);

        var moves = inputParts[1].ToCharArray();

        Vector2Int robotPos = grid.First(x => x.Item == '@').Position;

        foreach (char move in moves)
        {
            //Console.WriteLine(move);

            switch (move)
            {
                case '<':
                    TryMovePart2(grid, ref robotPos, Vector2Int.Left);
                    break;

                case '>':
                    TryMovePart2(grid, ref robotPos, Vector2Int.Right);
                    break;

                case '^':
                    TryMovePart2(grid, ref robotPos, Vector2Int.Up);
                    break;

                case 'v':
                    TryMovePart2(grid, ref robotPos, Vector2Int.Down);
                    break;
            }

            //Console.WriteLine(grid.PrintGrid());
            //Console.WriteLine();
        }

        int total = grid
            .Where(x => x.Item == '[')
            //.Select(x => x.Position - Vector2Int.One)
            .Select(x => x.Y * 100 + x.X)
            .Sum();

        return total.ToString();
    }

    private void TryMovePart2(Grid2D<char> grid, ref Vector2Int robotPos, Vector2Int direction)
    {
        Vector2Int nextPos = robotPos + direction;

        if (grid[nextPos] == '#')
        {
            return;
        }
        else if (grid[nextPos] == '[' || grid[nextPos] == ']')
        {
            // try to find all boxes to push
            HashSet<Vector2Int> boxPositions =
            [
                nextPos,
                grid[nextPos] == '['
                    ? nextPos + Vector2Int.Right
                    : nextPos + Vector2Int.Left
            ];

            HashSet<Vector2Int> forwardPositionsToCheck = boxPositions.Select(bp => bp + direction).ToHashSet();
            while (true)
            {
                bool allOpen = true;
                var nextPositionsToCheck = new HashSet<Vector2Int>();
                foreach (Vector2Int pos in forwardPositionsToCheck)
                {
                    // cannot move
                    if (grid[pos] == '#')
                    {
                        return;
                    }

                    if (grid[pos] == '[')
                    {
                        allOpen = false;

                        boxPositions.Add(pos);
                        boxPositions.Add(pos + Vector2Int.Right);

                        nextPositionsToCheck.Add(pos + direction);
                        nextPositionsToCheck.Add(pos + direction + Vector2Int.Right);
                    }
                    else if (grid[pos] == ']')
                    {
                        allOpen = false;

                        boxPositions.Add(pos);
                        boxPositions.Add(pos + Vector2Int.Left);

                        nextPositionsToCheck.Add(pos + direction);
                        nextPositionsToCheck.Add(pos + direction + Vector2Int.Left);
                    }
                }

                forwardPositionsToCheck = nextPositionsToCheck.Except(forwardPositionsToCheck).ToHashSet();
                if (allOpen)
                {
                    break;
                }
            }

            List<(Vector2Int, char)> changedPositions =
                boxPositions.Select(bp => (bp + direction, grid[bp]))
                .ToList();
            foreach (Vector2Int boxPosition in boxPositions)
            {
                grid[boxPosition] = '.';
            }

            foreach ((Vector2Int, char) changedPosition in changedPositions)
            {
                grid[changedPosition.Item1] = changedPosition.Item2;
            }
        }

        grid[robotPos] = '.';
        grid[nextPos] = '@';

        robotPos = nextPos;
    }
}
