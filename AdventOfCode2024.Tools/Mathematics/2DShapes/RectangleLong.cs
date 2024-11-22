namespace AdventOfCode2024.Tools.Mathematics._2DShapes;

using Vectors;

public class RectangleLong
{
    /// <summary>
    /// Position of Rectangle
    /// </summary>
    public Vector2Long Position { get; set; }

    /// <summary>
    /// Size of rectangle
    /// </summary>
    public Vector2Long Size { get; set; }

    /// <summary>
    /// Create a rectangle
    /// </summary>
    /// <param name="position"></param>
    /// <param name="size"></param>
    public RectangleLong(Vector2Long position, Vector2Long size)
    {
        Position = position;
        Size = size;
    }

    /// <summary>
    /// Check if point is in rectangle
    /// </summary>
    /// <param name="point"></param>
    /// <returns></returns>
    public bool IsInRectangle(Vector2Long point)
    {
        return point.X >= Position.X && point.X <= Position.X + Size.X && point.Y >= Position.Y && point.Y <= Position.Y + Size.Y;
    }
}
