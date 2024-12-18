namespace AdventOfCode2024.Days.Day18;

using Tools.PathFinding.AStar2D;

public class Day18 : BaseDay
{
    /// <inheritdoc />
    public override string Part1()
    {
        List<Vector2Int> vectors = InputAsVector2;
        var grid = new Grid2D<char>(71, 71);
        foreach (Grid2D<char>.EnumerationResult result in grid)
        {
            grid[result.Position] = '.';
        }

        for (int i = 0; i < 1024; i++)
        {
            grid[vectors[i]] = '#';
        }

        //Console.WriteLine(grid.PrintGrid());

        var solver = new AStarSolver2D(grid.Width, grid.Height)
        {
            StartPos = Vector2Int.Zero,
            EndPos = new Vector2Int(grid.Width - 1, grid.Height - 1),
            WalkDiagonal = false
        };

        solver.SetWalls(grid.Where(g => g.Item == '#').Select(g => g.Position));
        solver.SetWalkable(grid.Where(g => g.Item == '.').Select(g => g.Position));
        

        var solution = solver.Solve();

        return (solution.Count - 1).ToString();
    }

    /// <inheritdoc />
    public override string Part2()
    {
        List<Vector2Int> vectors = InputAsVector2;
        var grid = new Grid2D<char>(71, 71); // TODO; 71 x 71
        foreach (Grid2D<char>.EnumerationResult result in grid)
        {
            grid[result.Position] = '.';
        }

        var solver = new AStarSolver2D(grid.Width, grid.Height)
        {
            StartPos = Vector2Int.Zero,
            EndPos = new Vector2Int(grid.Width - 1, grid.Height - 1),
            WalkDiagonal = false
        };

        List<Vector2Int> walls = grid.Where(g => g.Item == '#').Select(g => g.Position).ToList();
        List<Vector2Int> walkable = grid.Where(g => g.Item == '.').Select(g => g.Position).ToList();

        for (int i = 0; i < vectors.Count; i++)
        {
            grid[vectors[i]] = '#';
            solver.Reset();

            walkable.Remove(vectors[i]);
            walls.Add(vectors[i]);

            solver.SetWalls(walls);
            solver.SetWalkable(walkable);

            try
            {
                solver.Solve();
            }
            catch (Exception)
            {
                return $"{vectors[i].X},{vectors[i].Y}";
            }
        }

        return "nothing";
    }
}
