namespace AdventOfCode2024.Tools.Mathematics.Vectors;

using AdventOfCode2024.Tools.Enums;

public struct Vector2Int
{
    /// <summary>
    /// Vector with all components 0
    /// </summary>
    public static Vector2Int Zero => new Vector2Int(0, 0);

    /// <summary>
    /// Vector with all components 1
    /// </summary>
    public static Vector2Int One => new Vector2Int(1, 1);

    public static Vector2Int Up => new Vector2Int(0, -1);
    public static Vector2Int Down => new Vector2Int(0, 1);
    public static Vector2Int Left => new Vector2Int(-1, 0);
    public static Vector2Int Right => new Vector2Int(1, 0);

    public int X { get; set; }
    public int Y { get; set; }

    /// <summary>
    /// Create 2D vector
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    public Vector2Int(int x, int y)
    {
        X = x;
        Y = y;
    }

    /// <summary>
    /// Calculates distance between two Vector2Ints
    /// </summary>
    /// <param name="other"></param>
    /// <returns></returns>
    public double Distance(Vector2Int other)
    {
        return Distance(this, other);
    }

    /// <summary>
    /// Calculates distance between two Vector2Ints
    /// </summary>
    /// <param name="other"></param>
    /// <returns></returns>
    public int DistanceManhattan(Vector2Int other)
    {
        return DistanceManhattan(this, other);
    }

    /// <summary>
    /// Calculates distance between two Vector2Ints
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static double Distance(Vector2Int a, Vector2Int b)
    {
        return Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));
    }

    /// <summary>
    /// Calculates manhattan distance between two Vector2Ints
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static int DistanceManhattan(Vector2Int a, Vector2Int b)
    {
        return Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
    }

    /// <summary>
    /// Calculate dot product of two vectors
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static int DotProduct(Vector2Int a, Vector2Int b)
    {
        return a.X * b.X + a.Y * b.Y;
    }

    /// <summary>
    /// Add X and Y components of vectors
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static Vector2Int operator +(Vector2Int a, Vector2Int b)
    {
        return new Vector2Int(a.X + b.X, a.Y + b.Y);
    }

    /// <summary>
    /// Subtract X and Y components of vectors
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static Vector2Int operator -(Vector2Int a, Vector2Int b)
    {
        return new Vector2Int(a.X - b.X, a.Y - b.Y);
    }

    /// <summary>
    /// Flips sign of X and Y component of the input vector
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public static Vector2Int operator -(Vector2Int a)
    {
        return new Vector2Int(-a.X, -a.Y);
    }

    /// <summary>
    /// Multiply X and Y components with a number
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static Vector2Int operator *(Vector2Int a, int b)
    {
        return new Vector2Int(a.X * b, a.Y * b);
    }

    /// <summary>
    /// Cross product
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static int operator *(Vector2Int a, Vector2Int b)
    {
        return a.X * b.Y - a.Y * b.X;
    }

    /// <summary>
    /// Create a vector from an angle in degrees
    /// </summary>
    /// <param name="angle"></param>
    /// <returns></returns>
    public static Vector2Int FromAngle(double angle)
    {
        return new Vector2Int((int) Math.Cos(angle), (int) Math.Sin(angle));
    }

    /// <summary>
    /// Check if two Vectors are equal
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static bool operator ==(Vector2Int a, Vector2Int b)
    {
        return a.Equals(b);
    }

    /// <summary>
    /// Check if two Vectors are not equal
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static bool operator !=(Vector2Int a, Vector2Int b)
    {
        return !(a == b);
    }

    /// <summary>
    /// Modulo vector A by vector B, as a sort of wrap-around
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <returns></returns>
    public static Vector2Int operator %(Vector2Int a, Vector2Int b)
    {
        int x = (a.X % b.X + b.X) % b.X;
        int y = (a.Y % b.Y + b.Y) % b.Y;

        return new Vector2Int(x, y);
    }

    /// <summary>
    /// Add a direction to a vector
    /// </summary>
    /// <param name="a"></param>
    /// <param name="direction"></param>
    /// <returns></returns>
    public static Vector2Int operator +(Vector2Int a, Direction direction) =>
        direction switch
        {
            Direction.None => a,
            Direction.Up => a + Up,
            Direction.Down => a + Down,
            Direction.Left => a + Left,
            Direction.Right => a + Right,
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
        };

    /// <summary>
    /// Add a compass direction to a vector
    /// </summary>
    /// <param name="a"></param>
    /// <param name="direction">Compass direction</param>
    /// <returns></returns>
    public static Vector2Int operator +(Vector2Int a, Compass direction) =>
        direction switch
        {
            Compass.North => a + Up,
            Compass.South => a + Down,
            Compass.West => a + Left,
            Compass.East => a + Right,
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
        };

    public bool Equals(Vector2Int other)
    {
        return X == other.X && Y == other.Y;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        //if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Vector2Int) obj);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            return (X * 397) ^ Y;
        }
    }

    public override string ToString()
    {
        return $"{X} {Y}";
    }
}