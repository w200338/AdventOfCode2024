namespace AdventOfCode2024.Tools.Extensions;

using System.Text;
using Grids;
using PathFinding.AStar2D;

public static class GridExtensions
{
    public static string PrintGrid(this Grid2D<char> grid)
    {
        var stringBuilder = new StringBuilder();
        
        foreach (List<Grid2D<char>.EnumerationResult> row in grid.GetRows())
        {
            stringBuilder.AppendJoin("", row.Select(i => i.Item));
            stringBuilder.AppendLine();
        }

        return stringBuilder.ToString();
    }

    public static AStarSolver2D CreateAStarSolver<T>(this Grid2D<T> grid)
    {
        var solver = new AStarSolver2D(grid.Width, grid.Height);

        return solver;
    }
}
