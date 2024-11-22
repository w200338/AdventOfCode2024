namespace AdventOfCode2024.Tools.PathFinding.Dijkstra;

public class DijkstraConnection : ICloneable
{
    public DijkstraNode Node { get; set; }

    public double Distance { get; set; }

    /// <inheritdoc />
    public object Clone() =>
        new DijkstraConnection
        {
            Node = Node,
            Distance = Distance
        };
}