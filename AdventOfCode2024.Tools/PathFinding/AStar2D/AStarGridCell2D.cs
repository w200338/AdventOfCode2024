namespace AdventOfCode2024.Tools.PathFinding.AStar2D;

public class AStarGridCell2D : GridCell2D
{
    public double GScore { get; set; } = double.PositiveInfinity;

    public double FScore { get; set; } = double.PositiveInfinity;
}