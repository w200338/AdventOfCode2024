namespace AdventOfCode2024.Tools.PathFinding.Dijkstra;

using Mathematics.Vectors;

public class DijkstraNode : IComparable<DijkstraNode>
{
    private static int IdCounter = 1;

    public DijkstraNode()
    {
        Id = IdCounter++;
    }

    public int Id { get; set; }

    public virtual List<DijkstraConnection> Connections { get; } = new List<DijkstraConnection>();

    public DijkstraNode? PreviousNode { get; set; }

    public double DistanceToStart { get; set; }

    /// <inheritdoc />
    public int CompareTo(DijkstraNode other)
    {
        if (Math.Abs(DistanceToStart - other.DistanceToStart) > 0.001)
        {
            return DistanceToStart.CompareTo(other.DistanceToStart);
        }

        return Id.CompareTo(other.Id);
    }
}

public class DijkstraNodeVariableCost : DijkstraNode
{
    public List<DijkstraConnection> RealConnections = new List<DijkstraConnection>();

    public Vector2Int Position { get; set; }

    public Func<DijkstraNodeVariableCost, List<DijkstraConnection>> CalculateConnectionsFunc { get; set; }

    public void SetConnections(List<DijkstraConnection> connections)
    {
        RealConnections = connections;
    }

    public override List<DijkstraConnection> Connections => CalculateConnectionsFunc(this);

    /*
    public override List<DijkstraConnection> Connections
    {
        get
        {
            List<DijkstraConnection> copyNodes = _connections.Select(c => c.Clone())
                .Cast<DijkstraConnection>()
                .ToList();

            // check if node is third in a straight line
            if (PreviousNode != null)
            {
                Vector2Int direction = Position - ((DijkstraNodeVariableCost)PreviousNode).Position;
                if (PreviousNode.PreviousNode != null)
                {
                    Vector2Int previousDirection = ((DijkstraNodeVariableCost)PreviousNode).Position - ((DijkstraNodeVariableCost)PreviousNode.PreviousNode).Position;

                    if (direction == previousDirection)
                    {
                        DijkstraConnection? nextConnection = copyNodes.FirstOrDefault(cn => ((DijkstraNodeVariableCost)cn.Node).Position == Position + direction);

                        if (nextConnection != null)
                        {
                            nextConnection.Distance = double.PositiveInfinity;
                        }
                    }
                }

                DijkstraConnection previousConnection = copyNodes.First(cn => cn.Node.Id == PreviousNode.Id);
                copyNodes.Remove(previousConnection);
            }

            return copyNodes;
        }
    }
    */

}
