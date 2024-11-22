namespace AdventOfCode2024.Tools.PathFinding.AStar2D;

using System;
using Mathematics.Vectors;

public class GridCell2D : IComparable<GridCell2D>
{
    public Vector2Int Position { get; set; }
    public bool Walkable { get; set; }
    public double DistanceFromStart { get; set; } = double.PositiveInfinity;

    /// <summary>
    /// Cell where this one came from
    /// </summary>
    public GridCell2D? CameFrom { get; set; }

    protected bool Equals(GridCell2D other)
    {
        return Equals(Position, other.Position);
    }

    /// <inheritdoc />
    public override bool Equals(object obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((GridCell2D)obj);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return Position != null ? Position.GetHashCode() : 0;
    }

    /// <inheritdoc />
    public int CompareTo(GridCell2D other)
    {
        if (ReferenceEquals(this, other)) return 0;
        if (ReferenceEquals(null, other)) return 1;
        return DistanceFromStart.CompareTo(other.DistanceFromStart);
    }
}