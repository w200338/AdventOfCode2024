namespace AdventOfCode2024.Tools.Mathematics.Vectors;

using System.Diagnostics;

[DebuggerDisplay("{X} {Y} {Z}")]
public class Vector3Long : IComparable<Vector3Long>
{
    /// <summary>
    /// Vector with all components 0
    /// </summary>
    public static Vector3Long Zero => new Vector3Long(0, 0, 0);

    /// <summary>
    /// Vector with all components 1
    /// </summary>
    public static Vector3Long One => new Vector3Long(1, 1, 1);

    /// <summary>
    /// Down direction (-Z)
    /// </summary>
    public static Vector3Long Down => new Vector3Long(0, 0, -1);

    public long X { get; set; }
    public long Y { get; set; }
    public long Z { get; set; }

    /// <summary>
    /// Creates a vector with values 0
    /// </summary>
    public Vector3Long()
    {
        X = 0;
        Y = 0;
        Z = 0;
    }

    /// <summary>
    /// Create 3D long vector
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="z"></param>
    public Vector3Long(long x, long y, long z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    /// <summary>
    /// Copy constructor
    /// </summary>
    public Vector3Long(Vector3Long original)
    {
        X = original.X;
        Y = original.Y;
        Z = original.Z;
    }

    /// <summary>
    /// Calculates distance between two Vector2
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static double Distance(Vector3Long a, Vector3Long b)
    {
        return System.Math.Sqrt(System.Math.Pow(a.X - b.X, 2) + System.Math.Pow(a.Y - b.Y, 2) + System.Math.Pow(a.Z - b.Z, 2));
    }

    /// <summary>
    /// Calculates manhattan distance between two Vector3Longs
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static long DistanceManhattan(Vector3Long a, Vector3Long b)
    {
        return System.Math.Abs(a.X - b.X) + System.Math.Abs(a.Y - b.Y) + System.Math.Abs(a.Z - b.Z);
    }

    /// <summary>
    /// Calculate dot product of two vectors
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static long DotProduct(Vector3Long a, Vector3Long b)
    {
        return a.X * b.X + a.Y * b.Y + a.Z * b.Z;
    }

    /// <summary>
    /// Add X and Y components of vectors
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static Vector3Long operator +(Vector3Long a, Vector3Long b)
    {
        checked
        {
            return new Vector3Long(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }
    }

    /// <summary>
    /// Subtract X and Y components of vectors
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static Vector3Long operator -(Vector3Long a, Vector3Long b)
    {
        return new Vector3Long(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    }

    /// <summary>
    /// Multiply X, Y and Z components with a number
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static Vector3Long operator *(Vector3Long a, long b)
    {
        checked
        {
            return new Vector3Long(a.X * b, a.Y * b, a.Z * b);
        }
    }

    /// <summary>
    /// Cross product of two vectors
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static Vector3Long operator *(Vector3Long a, Vector3Long b)
    {
        return new Vector3Long()
        {
            X = a.Y * b.Z - a.Z * b.Y,
            Y = a.Z * b.X - a.X * b.Z,
            Z = a.X * b.Y - a.Y - b.X
        };
    }

    /// <summary>
    /// Check if two Vectors are equal
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static bool operator ==(Vector3Long a, Vector3Long b)
    {
        return a.Equals(b);
    }

    /// <summary>
    /// Check if two Vectors are not equal
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static bool operator !=(Vector3Long a, Vector3Long b)
    {
        return !(a == b);
    }

    protected bool Equals(Vector3Long other)
    {
        return X == other.X && Y == other.Y && Z == other.Z;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != this.GetType()) return false;
        return Equals((Vector3Long) obj);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y, Z);
    }

    /// <inheritdoc />
    public int CompareTo(Vector3Long? other)
    {
        if (ReferenceEquals(this, other)) return 0;
        if (ReferenceEquals(null, other)) return 1;
        int xComparison = X.CompareTo(other.X);
        if (xComparison != 0) return xComparison;
        int yComparison = Y.CompareTo(other.Y);
        if (yComparison != 0) return yComparison;
        return Z.CompareTo(other.Z);
    }
}
