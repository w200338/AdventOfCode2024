namespace AdventOfCode2024.Days.Day16;

using Tools.Enums;
using Tools.PathFinding.AStar2D;

public class Day16 : BaseDay
{
    /// <inheritdoc />
    public override string Part1()
    {
        Grid2D<char> grid = InputAsGrid;
        var startPos = grid.First(g => g.Item == 'S').Position;
        var endPos = grid.First(g => g.Item == 'E').Position;

        var solver = new AStarSolver2D(grid.Width, grid.Height)
        {
            WalkDiagonal = false,
            StartPos = startPos,
            EndPos = endPos
        };
        solver.SetWalls(grid.Where(g => g.Item == '#').Select(g => g.Position));
        solver.SetWalkable(grid.Where(g => g.Item is '.' or 'E' || g.Item == 'S').Select(g => g.Position));

        solver.CalculateGScoreFunc = CalculateGScoreFunc;

        List<GridCell2D> solve = solver.Solve();
        double score = ((AStarGridCell2D)solve.First()).FScore;

        return score.ToString();
    }

    /// <inheritdoc />
    public override string Part2()
    {
        Grid2D<char> grid = InputAsGrid;
        var startPos = grid.First(g => g.Item == 'S').Position;
        var endPos = grid.First(g => g.Item == 'E').Position;

        var moveQueue = new PriorityQueue<CellState, double>();
        moveQueue.Enqueue(
            new CellState
            {
                Position = startPos,
                Score = 0,
                Direction = Compass.East,
                PreviousPositions = [startPos]
            },
            0);

        long minScore = long.MaxValue;
        HashSet<Vector2Int> bestPositions = new HashSet<Vector2Int>();
        Dictionary<PositionAndDirection, long> seenStates = new Dictionary<PositionAndDirection, long>();
        while (moveQueue.Count > 0)
        {
            CellState currentCell = moveQueue.Dequeue();
            if (currentCell.Position == endPos)
            {
                if (currentCell.Score <= minScore)
                {
                    minScore = currentCell.Score;
                    bestPositions.UnionWith(currentCell.PreviousPositions);
                }
                else
                {
                    //return bestPositions.Count.ToString();
                }
            }

            var currentPosAndDir = new PositionAndDirection(currentCell.Position, currentCell.Direction);
            if (seenStates.TryGetValue(currentPosAndDir, out long seenScore) && seenScore < currentCell.Score)
            {
                continue;
            }

            seenStates[currentPosAndDir] = currentCell.Score;

            Vector2Int nextPosAlongCurrentDirection = currentCell.Position + _reverseDirections[currentCell.Direction];
            if (grid[nextPosAlongCurrentDirection] != '#')
            {
                moveQueue.Enqueue(
                    new CellState
                    {
                        Direction = currentCell.Direction,
                        Position = nextPosAlongCurrentDirection,
                        Score = currentCell.Score + 1,
                        PreviousPositions = [..currentCell.PreviousPositions, nextPosAlongCurrentDirection]
                    },
                    currentCell.Score + 1);
            }

            moveQueue.Enqueue(
                new CellState
                {
                    Direction = currentCell.Direction.TurnRight(),
                    Position = currentCell.Position,
                    Score = currentCell.Score + 1000,
                    PreviousPositions = currentCell.PreviousPositions
                },
                currentCell.Score + 1000);

            moveQueue.Enqueue(
                new CellState
                {
                    Direction = currentCell.Direction.TurnLeft(),
                    Position = currentCell.Position,
                    Score = currentCell.Score + 1000,
                    PreviousPositions = currentCell.PreviousPositions
                },
                currentCell.Score + 1000);
        }

        return bestPositions.Count.ToString();
    }

    private record struct PositionAndDirection(Vector2Int Position, Compass Direction);

    private class CellState
    {
        public Compass Direction { get; set; }

        public long Score { get; set; }

        public List<Vector2Int> PreviousPositions { get; set; }

        public Vector2Int Position { get; set; }

        protected bool Equals(CellState other)
        {
            return Direction == other.Direction && Score == other.Score && Position.Equals(other.Position) && PreviousPositions.Count == other.PreviousPositions.Count;
        }

        /// <inheritdoc />
        public override bool Equals(object? obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((CellState) obj);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return HashCode.Combine((int) Direction, Score, Position, PreviousPositions.Count);
        }
    }

    private readonly Dictionary<Vector2Int, Compass> _directions = new Dictionary<Vector2Int, Compass>
    {
        {new Vector2Int(0, -1), Compass.North},

        {new Vector2Int(0, 1), Compass.South},

        {new Vector2Int(-1, 0), Compass.West},

        {new Vector2Int(1, 0), Compass.East},
    };

    private readonly Dictionary<Compass, Vector2Int> _reverseDirections = new Dictionary<Compass, Vector2Int>
    {
        {Compass.North, new Vector2Int(0, -1)},
        {Compass.South, new Vector2Int(0, 1)},
        {Compass.West, new Vector2Int(-1, 0)},
        {Compass.East, new Vector2Int(1, 0)},
    };

    private double CalculateGScoreFunc(GridCell2D current, GridCell2D neighbor)
    {
        Compass previousDirection;

        if (current.CameFrom is null)
        {
            previousDirection = Compass.East; // face east at start
        }
        else
        {
            previousDirection = _directions[current.Position - current.CameFrom.Position];
        }

        var currentDirection = _directions[neighbor.Position - current.Position];

        if (currentDirection != previousDirection)
        {
            return 1001;
        }

        return 1;
    }
}
