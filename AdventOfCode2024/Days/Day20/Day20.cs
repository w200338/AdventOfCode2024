namespace AdventOfCode2024.Days.Day20;

using System.Linq;
using Tools.PathFinding.AStar2D;

public class Day20 : BaseDay
{
    /// <inheritdoc />
    public override string Part1()
    {
        var grid = InputAsGrid;
        var startPos = grid.First(g => g == 'S').Position;
        var endPos = grid.First(g => g == 'E').Position;

        var solver = new AStarSolver2D(grid.Width, grid.Height)
        {
            StartPos = startPos,
            EndPos = endPos,
            WalkDiagonal = false
        };

        List<Vector2Int> initialWalkable = grid.Where(g => g != '#').Select(g => g.Position).ToList();
        List<Vector2Int> initialWalls = grid.Where(g => g == '#').Select(g => g.Position).ToList();

        solver.SetWalkable(initialWalkable);
        solver.SetWalls(initialWalls);
        var regularPath = solver.Solve().Select(c => (AStarGridCell2D)c).ToList(); // TODO: only use positions around this?
        int initialLength = regularPath.Count - 1;
        Console.WriteLine("Standard race length: " + initialLength);

        int bigSkips = 0;
        Dictionary<int, int> saves = new Dictionary<int, int>();

        for (int i = 0; i < regularPath.Count - 1; i++)
        {
            for (int j = i + 1; j < regularPath.Count; j++)
            {
                int savedBySkipping = (int)regularPath[i].GScore - (int)regularPath[j].GScore;

                int distanceBetweenPathPositions = regularPath[i].Position.DistanceManhattan(regularPath[j].Position);
                if (distanceBetweenPathPositions <= 2)
                {
                    if (savedBySkipping - distanceBetweenPathPositions >= 100)
                    {
                        _ = saves.ContainsKey(savedBySkipping - distanceBetweenPathPositions)
                            ? saves[savedBySkipping - distanceBetweenPathPositions]++
                            : saves[savedBySkipping - distanceBetweenPathPositions] = 1;

                        bigSkips++;
                    }
                }
            }
        }

        // not 1317
        // less than 5900
        return bigSkips.ToString();
    }

    /// <inheritdoc />
    public override string Part2()
    {
        var grid = InputAsGrid;
        var startPos = grid.First(g => g == 'S').Position;
        var endPos = grid.First(g => g == 'E').Position;

        var solver = new AStarSolver2D(grid.Width, grid.Height)
        {
            StartPos = startPos,
            EndPos = endPos,
            WalkDiagonal = false
        };

        List<Vector2Int> initialWalkable = grid.Where(g => g != '#').Select(g => g.Position).ToList();
        List<Vector2Int> initialWalls = grid.Where(g => g == '#').Select(g => g.Position).ToList();

        solver.SetWalkable(initialWalkable);
        solver.SetWalls(initialWalls);
        var regularPath = solver.Solve().Select(c => (AStarGridCell2D)c).ToList(); // TODO: only use positions around this?
        int initialLength = regularPath.Count - 1;
        Console.WriteLine("Standard race length: " + initialLength);

        int bigSkips = 0;
        Dictionary<int, int> saves = new Dictionary<int, int>();

        for (int i = 0; i < regularPath.Count - 1; i++)
        {
            for (int j = i + 1; j < regularPath.Count; j++)
            {
                int savedBySkipping = (int)regularPath[i].GScore - (int)regularPath[j].GScore;

                int distanceBetweenPathPositions = regularPath[i].Position.DistanceManhattan(regularPath[j].Position);
                if (distanceBetweenPathPositions <= 20)
                {
                    if (savedBySkipping - distanceBetweenPathPositions >= 100)
                    {
                        _ = saves.ContainsKey(savedBySkipping - distanceBetweenPathPositions)
                            ? saves[savedBySkipping - distanceBetweenPathPositions]++
                            : saves[savedBySkipping - distanceBetweenPathPositions] = 1;

                        bigSkips++;
                    }
                }
            }
        }

        return bigSkips.ToString();
    }

    private readonly struct Cheat(Vector2Int pos1, Vector2Int pos2) : IEquatable<Cheat>
    {
        public Vector2Int Pos1 { get; } = pos1;
        
        public Vector2Int Pos2 { get; } = pos2;

        /// <inheritdoc />
        public bool Equals(Cheat other)
        {
            return 
                (Pos1.Equals(other.Pos1) && Pos2.Equals(other.Pos2)) || (Pos1.Equals(other.Pos2) && Pos2.Equals(other.Pos1));
        }

        /// <inheritdoc />
        public override bool Equals(object? obj)
        {
            return obj is Cheat other && Equals(other);
        }

        /// <inheritdoc />
        public override int GetHashCode() => HashCode.Combine(Pos1, Pos2) + HashCode.Combine(Pos2, Pos1);
    }
}
