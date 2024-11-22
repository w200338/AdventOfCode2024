namespace AdventOfCode2024.Tools.PathFinding.AStar3D;

using Mathematics.Vectors;

public class GridCell3D : IComparable<GridCell3D>
{
    public Vector3Int Position { get; set; }

    public bool Walkable { get; set; } = true;

    public double DistanceFromStart { get; set; } = double.PositiveInfinity;

    /// <summary>
    /// Cell where this one came from
    /// </summary>
    public GridCell3D? CameFrom { get; set; }

    protected bool Equals(GridCell3D other)
    {
        return Equals(Position, other.Position);
    }

    /// <inheritdoc />
    public override bool Equals(object obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != this.GetType()) return false;
        return Equals((GridCell3D)obj);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return (Position != null ? Position.GetHashCode() : 0);
    }


    /// <inheritdoc />
    public int CompareTo(GridCell3D? other)
    {
        if (ReferenceEquals(this, other)) return 0;
        if (ReferenceEquals(null, other)) return 1;
        return other.DistanceFromStart.CompareTo(DistanceFromStart);
    }
}