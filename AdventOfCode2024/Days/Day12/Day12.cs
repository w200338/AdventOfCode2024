namespace AdventOfCode2024.Days.Day12;

public class Day12 : BaseDay
{
    /// <inheritdoc />
    public override string Part1()
    {
        var grid = InputAsGrid;

        List<IGrouping<char, Grid2D<char>.EnumerationResult>> letterGroups = grid.GroupBy(l => l.Item)
            .ToList();

        List<Group> allGroups = new List<Group>();
        foreach (IGrouping<char, Grid2D<char>.EnumerationResult> letterGroup in letterGroups)
        {
            List<Vector2Int> positions = letterGroup.Select(l => l.Position).ToList();
            List<Group> groups = new List<Group>();

            foreach (Vector2Int position in positions)
            {
                Group? groupToJoin = groups.FirstOrDefault(group => group.Positions.Any(pos => grid.GetNeighbours(pos, diagonals: false).Select(n => n.Position).Contains(position)));
                if (groupToJoin is not null)
                {
                    groupToJoin.Positions.Add(position);
                }
                else
                {
                    groups.Add(
                        new Group
                        {
                            Letter = letterGroup.Key,
                            Positions = [position]
                        });
                }
            }

            for (int i = 0; i < groups.Count; i++)
            {
                Group first = groups[i];
                List<Vector2Int> firstNeighborPositions = first.Positions
                    .SelectMany(pos => grid.GetNeighbours(pos, diagonals: false).Select(res => res.Position))
                    .ToList();

                for (int j = i + 1; j < groups.Count; j++)
                {
                    Group second = groups[j];

                    if (firstNeighborPositions.Intersect(second.Positions).Any())
                    {
                        first.Positions.AddRange(second.Positions);
                        groups.Remove(second);

                        i--;
                        break;
                    }
                }
            }

            allGroups.AddRange(groups);
        }


        long totalCost = 0;
        // calculate cost
        foreach (Group group in allGroups)
        {
            int area = group.Positions.Count;

            // all neighbors of positions which are a different letter
            int perimeter = group.Positions.Sum(pos => grid.GetNeighbours(pos, diagonals: false).Count(n => n.Item != group.Letter));

            perimeter += group.Positions.Count(pos => grid.Bounds.IsOnEdge(pos));
            perimeter += group.Positions.Count(pos => grid.Bounds.IsOnCorner(pos));
            
            totalCost += area * perimeter;
        }

        return totalCost.ToString();
        // not 1442568
    }

    /// <inheritdoc />
    public override string Part2()
    {
        var grid = new Grid2D<char>(InputAsGrid.Width + 2, InputAsGrid.Height + 2);
        for (int x = 0; x < grid.Width; x++)
        {
            for (int y = 0; y < grid.Height; y++)
            {
                if (x == 0 || y == 0 || x == grid.Width - 1 || y == grid.Height - 1)
                {
                    grid[x, y] = ' ';
                }
                else
                {
                    grid[x, y] = InputAsGrid[x - 1, y - 1];

                }
            }
        }

        var visited = new bool[grid.Width, grid.Height];
        long totalCost = 0;

        for (int i = 1; i < grid.Width - 1; i++)
        {
            for (int j = 1; j < grid.Height - 1; j++)
            {
                if (visited[i, j])
                {
                    continue;
                }

                var currentCosts = new CurrentCosts();
                VisitPosition(currentCosts, new Vector2Int(i, j), visited, grid);

                totalCost += currentCosts.Area * currentCosts.Perimeter;
            }
        }

        return totalCost.ToString();
    }

    private void VisitPosition(CurrentCosts currentCosts, Vector2Int pos, bool[,] visited, Grid2D<char> grid)
    {
        visited[pos.X, pos.Y] = true;
        currentCosts.Area++;

        for (var i = 0; i < _directions.Count; i++)
        {
            Vector2Int direction = _directions[i];
            var nextPos = pos + direction;

            if (grid[pos] != grid[nextPos])
            {
                currentCosts.Perimeter++;

                // look ahead
                var nextDirection = _directions[(i + 1) % 4];
                var pos2 = pos + nextDirection;
                var nextPos2 = nextPos + nextDirection;

                if (grid[pos2] == grid[pos] && grid[nextPos2] != grid[pos])
                {
                    currentCosts.Perimeter--;
                }
            }
            else if (!visited[nextPos.X, nextPos.Y])
            {
                // continue along the same path
                VisitPosition(currentCosts, nextPos, visited, grid);
            }
        }
    }

    private class Group
    {
        public char Letter { get; set; }

        public required List<Vector2Int> Positions { get; set; }
    }

    private class CurrentCosts
    {
        public long Area { get; set; }

        public long Perimeter { get; set; }
    }

    private readonly List<Vector2Int> _directions = [Vector2Int.Up, Vector2Int.Left, Vector2Int.Down, Vector2Int.Right];
}
