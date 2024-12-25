namespace AdventOfCode2024.Tools.Enums;

using System;
using Mathematics.Vectors;

public static class EnumUtils
{
    public static Vector2Int Forwards(this Direction input)
    {
        return input switch
        {
            Direction.Right => Vector2Int.Right,
            Direction.Up => Vector2Int.Up,
            Direction.Left => Vector2Int.Left,
            Direction.Down => Vector2Int.Down,
            _ => throw new ArgumentOutOfRangeException(nameof(input), input, null)
        };
    }

    public static Vector2Int Backwards(this Direction input)
    {
        return input switch
        {
            Direction.Right => Vector2Int.Left,
            Direction.Up => Vector2Int.Down,
            Direction.Left => Vector2Int.Right,
            Direction.Down => Vector2Int.Up,
            _ => throw new ArgumentOutOfRangeException(nameof(input), input, null)
        };
    }

    public static Direction TurnRight(this Direction input)
    {
        return input switch
        {
            Direction.Right => Direction.Down,
            Direction.Up => Direction.Right,
            Direction.Left => Direction.Up,
            Direction.Down => Direction.Left,
            _ => throw new ArgumentOutOfRangeException(nameof(input), input, null)
        };
    }

    public static Direction TurnLeft(this Direction input)
    {
        return input switch
        {
            Direction.Right => Direction.Up,
            Direction.Up => Direction.Left,
            Direction.Left => Direction.Down,
            Direction.Down => Direction.Right,
            _ => throw new ArgumentOutOfRangeException(nameof(input), input, null)
        };
    }

    public static Compass Forwards(this Compass compass)
    {
        return compass switch
        {
            Compass.North => Compass.North,
            Compass.East => Compass.East,
            Compass.South => Compass.South,
            Compass.West => Compass.West,
            _ => throw new ArgumentOutOfRangeException(nameof(compass), compass, null)
        };
    }

    public static Compass Backwards(this Compass compass)
    {
        return compass switch
        {
            Compass.North => Compass.South,
            Compass.East => Compass.West,
            Compass.South => Compass.North,
            Compass.West => Compass.East,
            _ => throw new ArgumentOutOfRangeException(nameof(compass), compass, null)
        };
    }

    public static Compass TurnRight(this Compass compass)
    {
        return compass switch
        {
            Compass.North => Compass.East,
            Compass.East => Compass.South,
            Compass.South => Compass.West,
            Compass.West => Compass.North,
            _ => throw new ArgumentOutOfRangeException(nameof(compass), compass, null)
        };
    }

    public static Compass TurnLeft(this Compass compass)
    {
        return compass switch
        {
            Compass.North => Compass.West,
            Compass.East => Compass.North,
            Compass.South => Compass.East,
            Compass.West => Compass.South,
            _ => throw new ArgumentOutOfRangeException(nameof(compass), compass, null)
        };
    }
}