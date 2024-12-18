namespace AdventOfCode2024.Tools.PathFinding.AStar2D;

using System.Collections.Generic;
using System.Linq;
using Grids;
using Mathematics.Vectors;

public class AStarSolver2D
{
    public Vector2Int StartPos { get; set; }

    public Vector2Int EndPos { get; set; }

    public bool WalkDiagonal { get; set; }

    public Func<GridCell2D, GridCell2D, double> CalculateGScoreFunc { get; set; } = CalculateGScore;

    protected readonly Grid2D<AStarGridCell2D> Grid;

    public AStarSolver2D(int width, int height)
    {
        Grid = new Grid2D<AStarGridCell2D>(width, height);

        foreach (var cell in Grid)
        {
            Grid.Set(cell.Position, new AStarGridCell2D() { Position = cell.Position });
        }
    }

    /// <summary>
    /// Set which tiles are not walkable
    /// </summary>
    /// <param name="positions"></param>
    public void SetWalls(IEnumerable<Vector2Int> positions)
    {
        foreach (Vector2Int position in positions)
        {
            Grid.Get(position).Walkable = false;
        }
    }

    /// <summary>
    /// Set which tiles are walkable
    /// </summary>
    /// <param name="positions"></param>
    public void SetWalkable(IEnumerable<Vector2Int> positions)
    {
        foreach (Vector2Int position in positions)
        {
            Grid.Get(position).Walkable = true;
        }
    }

    public void Reset()
    {
        foreach (Grid2D<AStarGridCell2D>.EnumerationResult cell in Grid)
        {
            cell.Item.DistanceFromStart = double.PositiveInfinity;
            cell.Item.FScore = double.PositiveInfinity;
            cell.Item.GScore = double.PositiveInfinity;
            cell.Item.CameFrom = null;
        }
    }

    public List<GridCell2D> Solve()
    {
        AStarGridCell2D starGridCell = Grid.Get(StartPos);
        starGridCell.GScore = 0;
        starGridCell.FScore = CalcHScore(StartPos);

        //var openSet = new SortedSet<AStarGridCell2D> { starGridCell };
        var openSet = new PriorityQueue<AStarGridCell2D, double>();
        openSet.Enqueue(starGridCell, 0);

        while (openSet.Count > 0)
        {
            AStarGridCell2D current = openSet.Dequeue()!;
            //openSet.Remove(current);

            // reached end
            if (current.Position == EndPos)
            {
                return CreatePathFrom(current);
            }

            foreach (AStarGridCell2D neighbor in GetNeighbors(current))
            {
                if (current.CameFrom == null || !current.CameFrom.Equals(neighbor))
                {
                    // calculate new scores
                    double newGScore = current.GScore + CalculateGScoreFunc(current, neighbor);   // Distance between current tile and neighbor tile (or other function)
                    double newFScore = newGScore + Vector2Int.Distance(EndPos, neighbor.Position);                  // Distance between target and neighbor + GScore

                    // check if this path is better
                    if (newFScore < neighbor.FScore)
                    {
                        neighbor.GScore = newGScore;
                        neighbor.FScore = newFScore;
                        neighbor.CameFrom = current;
                        openSet.Enqueue(neighbor, newFScore);
                    }

                    /* dijkstra
					double newDistanceFromStart = neighbor.Position.Distance(current.Position) + current.DistanceFromStart;
					if (newDistanceFromStart < neighbor.DistanceFromStart)
					{
						neighbor.DistanceFromStart = newDistanceFromStart;
						neighbor.CameFrom = current;
						openSet.Add(neighbor);
					}
					*/
                }
            }
        }

        throw new PathNotFoundException();
    }

    protected List<GridCell2D> CreatePathFrom(GridCell2D end)
    {
        List<GridCell2D> gridCells = new List<GridCell2D>();
        GridCell2D? current = end;

        while (current != null)
        {
            gridCells.Add(current);
            current = current.CameFrom;
        }

        return gridCells;
    }

    protected virtual List<AStarGridCell2D> GetNeighbors(AStarGridCell2D cell)
    {
        List<Vector2Int> positions = new List<Vector2Int>();
        if (WalkDiagonal)
        {
            foreach (Vector2Int offset in DiagonalDirectionOffsets)
            {
                positions.Add(cell.Position + offset);
            }
        }

        foreach (Vector2Int offset in DirectionOffsets)
        {
            positions.Add(cell.Position + offset);
        }

        return positions.Where(pos => pos.X > -1 && pos.Y > -1 && pos.X < Grid.Width && pos.Y < Grid.Height)
            .Select(pos => Grid.Get(pos))
            .Where(gridCell => gridCell.Walkable)
            .ToList();
    }

    private static readonly List<Vector2Int> DirectionOffsets = new List<Vector2Int>
    {
        new Vector2Int(-1, 0),
        new Vector2Int(1, 0),
        new Vector2Int(0, -1),
        new Vector2Int(0, 1),
    };

    private static readonly List<Vector2Int> DiagonalDirectionOffsets = new List<Vector2Int>
    {
        new Vector2Int(-1, -1),
        new Vector2Int(-1, 1),
        new Vector2Int(1, -1),
        new Vector2Int(1, 1),
    };

    protected virtual double CalcHScore(Vector2Int position)
    {
        return Vector2Int.Distance(EndPos, position);
    }

    protected static double CalculateGScore(GridCell2D currentPos, GridCell2D neighborPos)
    {
        return neighborPos.Position.Distance(currentPos.Position);
    }
}