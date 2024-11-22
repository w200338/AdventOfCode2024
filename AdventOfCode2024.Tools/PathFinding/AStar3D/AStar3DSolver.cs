namespace AdventOfCode2024.Tools.PathFinding.AStar3D;

using Grids;
using Mathematics.Vectors;

public class AStar3DSolver
{
    public Vector3Int StartPos { get; set; }
    public Vector3Int EndPos { get; set; }

    public bool WalkDiagonal { get; set; }

    private Grid3D<AStarGridCell3D> _grid;

    public AStar3DSolver(int width, int height, int depth)
    {
        _grid = new Grid3D<AStarGridCell3D>(width, height, depth, (x, y, z) => new AStarGridCell3D { Position = new Vector3Int(x, y, z), Walkable = true});
    }

    /// <summary>
    /// Set which tiles are not walkable
    /// </summary>
    /// <param name="positions"></param>
    public void SetWalls(IEnumerable<Vector3Int> positions)
    {
        foreach (Vector3Int position in positions)
        {
            _grid.Get(position).Walkable = false;
        }
    }

    /// <summary>
    /// Set which tiles are walkable
    /// </summary>
    /// <param name="positions"></param>
    public void SetWalkable(IEnumerable<Vector3Int> positions)
    {
        foreach (Vector3Int position in positions)
        {
            _grid.Get(position).Walkable = true;
        }
    }

    public List<GridCell3D> Solve()
    {
        AStarGridCell3D starGridCell = _grid.Get(StartPos);
        starGridCell.GScore = 0;
        starGridCell.FScore = CalcHScore(StartPos);
        starGridCell.DistanceFromStart = 0;

        SortedSet<AStarGridCell3D> openSet = new SortedSet<AStarGridCell3D>();
        openSet.Add(starGridCell);

        while (openSet.Count > 0)
        {
            AStarGridCell3D current = openSet.Min;
            openSet.Remove(openSet.Min);

            // reached end
            if (current.Position == EndPos)
            {
                return CreatePathFrom(current);
            }

            foreach (AStarGridCell3D neighbor in GetNeighbors(current))
            {
                if (current.CameFrom == null || !current.CameFrom.Equals(neighbor))
                {
                    /*
                    // calculate new scores
                    double newGScore = current.GScore + Vector3Int.Distance(neighbor.Position, current.Position);
                    double newFScore = newGScore + CalcHScore(neighbor.Position);

                    // check if this path is better
                    if (newFScore < neighbor.FScore)
                    {
                        neighbor.GScore = newGScore;
                        neighbor.FScore = newFScore;
                        neighbor.CameFrom = current;
                        openSet.Add(neighbor);
                    }
                    */

                    //dijkstra
                    double newDistanceFromStart = Vector3Int.Distance(neighbor.Position, current.Position) + current.DistanceFromStart;
                    if (newDistanceFromStart < neighbor.DistanceFromStart)
                    {
                        neighbor.DistanceFromStart = newDistanceFromStart;
                        neighbor.CameFrom = current;
                        openSet.Add(neighbor);
                    }
                }
            }
        }

        throw new PathNotFoundException();
    }

    private List<GridCell3D> CreatePathFrom(GridCell3D end)
    {
        List<GridCell3D> gridCells = new List<GridCell3D>();
        GridCell3D current = end;

        while (current != null)
        {
            gridCells.Add(current);
            current = current.CameFrom;
        }

        return gridCells;
    }

    private List<AStarGridCell3D> GetNeighbors(AStarGridCell3D cell)
    {
        List<Vector3Int> positions = new List<Vector3Int>();
        if (WalkDiagonal)
        {
            foreach (Vector3Int offset in DiagonalDirectionOffsets)
            {
                positions.Add(cell.Position + offset);
            }
        }

        foreach (Vector3Int offset in DirectionOffsets)
        {
            positions.Add(cell.Position + offset);
        }

        return positions.Where(pos => pos.X > -1 && pos.Y > -1 && pos.X < _grid.Width && pos.Y < _grid.Height)
            .Select(pos => _grid.Get(pos))
            .Where(gridCell => gridCell.Walkable)
            .ToList();
    }

    private static readonly List<Vector3Int> DirectionOffsets = new List<Vector3Int>()
        {
            new Vector3Int(1, 0, 0),
            new Vector3Int(-1, 0, 0),
            new Vector3Int(0, 1, 0),
            new Vector3Int(0, -1, 0),
            new Vector3Int(0, 0, 1),
            new Vector3Int(0, 0, -1)
        };

    private static readonly List<Vector3Int> DiagonalDirectionOffsets = new List<Vector3Int>()
        {
            // TODO: get diagonals
            new Vector3Int(1, 0, 0)
        };

    private double CalcHScore(Vector3Int position)
    {
        return Vector3Int.Distance(EndPos, position);
    }
}
