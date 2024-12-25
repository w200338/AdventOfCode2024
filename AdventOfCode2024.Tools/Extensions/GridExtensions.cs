namespace AdventOfCode2024.Tools.Extensions;

using System.Text;
using Grids;
using Mathematics.Vectors;
using PathFinding.AStar2D;

public static class GridExtensions
{
    public static string PrintGrid(this Grid2D<char> grid, Dictionary<Vector2Int, char>? overrides = null)
    {
        var stringBuilder = new StringBuilder();
        
        if (overrides is not null)
        {
            int currentRow = 0;
            foreach (Grid2D<char>.EnumerationResult result in grid)
            {
                if (result.Position.Y != currentRow)
                {
                    stringBuilder.AppendLine();
                    currentRow = result.Position.Y;
                }

                if (overrides.TryGetValue(result.Position, out char overrideValue))
                {
                    stringBuilder.Append(overrideValue);
                }
                else
                {
                    stringBuilder.Append(result.Item);
                }
            }
        }
        else
        {
            foreach (List<Grid2D<char>.EnumerationResult> row in grid.GetRows())
            {
                stringBuilder.AppendJoin("", row.Select(i => i.Item));
                stringBuilder.AppendLine();
            }
        }
        
        return stringBuilder.ToString();
    }

    public static AStarSolver2D CreateAStarSolver<T>(this Grid2D<T> grid)
    {
        var solver = new AStarSolver2D(grid.Width, grid.Height);

        return solver;
    }
}
