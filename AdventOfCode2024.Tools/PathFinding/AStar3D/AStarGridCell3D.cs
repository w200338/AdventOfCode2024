namespace AdventOfCode2024.Tools.PathFinding.AStar3D;

public class AStarGridCell3D : GridCell3D
{
    public double GScore { get; set; } = double.PositiveInfinity;
    public double FScore { get; set; } = double.PositiveInfinity;
}
