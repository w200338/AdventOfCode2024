namespace AdventOfCode2024.Tools.Mathematics.Vectors;

public struct Vector2Long
{
    public long X { get; set; }

    public long Y { get; set; }

    public Vector2Long(long x, long y)
    {
        X = x;
        Y = y;
    }

    public static Vector2Long Up => new Vector2Long(0, -1);

    public static Vector2Long Down => new Vector2Long(0, 1);

    public static Vector2Long Left => new Vector2Long(-1, 0);

    public static Vector2Long Right => new Vector2Long(1, 0);

    public static Vector2Long Zero => new Vector2Long(0, 0);

    public static bool operator ==(Vector2Long a, Vector2Long b)
    {
        return a.X == b.X && a.Y == b.Y;
    }

    public static bool operator !=(Vector2Long a, Vector2Long b)
    {
        return !(a == b);
    }

    public static Vector2Long operator +(Vector2Long a, Vector2Long b)
    {
        return new Vector2Long(a.X + b.X, a.Y + b.Y);
    }

    public static Vector2Long operator *(Vector2Long a, long b)
    {
        return new Vector2Long(a.X * b, a.Y * b);
    }

    public long DistanceManhattan(Vector2Long other)
    {
        return DistanceManhattan(this, other);
    }

    public static long DistanceManhattan(Vector2Long a, Vector2Long b)
    {
        return Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
    }

    /// <summary>
    /// Cross product
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static long operator *(Vector2Long a, Vector2Long b)
    {
        return a.X * b.Y - a.Y * b.X;
    }
}
