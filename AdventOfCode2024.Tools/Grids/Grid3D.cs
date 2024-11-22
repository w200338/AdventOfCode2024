namespace AdventOfCode2024.Tools.Grids;

using Mathematics.Vectors;

public class Grid3D<T>
{
    private readonly List<T> _data;

    public int Width { get; private set; }

    public int Height { get; private set; }

    public int Depth { get; private set; }

    public T this[int x, int y, int z]
    {
        get => Get(x, y, z);
        set => Set(x, y, z, value);
    }

    public T this[Vector3Int pos]
    {
        get => Get(pos);
        set => Set(pos, value);
    }


    public Grid3D(int width, int height, int depth, Func<int, int, int, T> constructor)
    {
        Width = width;
        Height = height;
        Depth = depth;

        _data = new List<T>(Width * Height * Depth);
        for (int i = 0; i < Width; i++)
        {
            for (int j = 0; j < Height; j++)
            {
                for (int k = 0; k < Depth; k++)
                {
                    _data.Add(constructor(i, j, k));
                }
            }
        }
    }
        
    public T Get(int x, int y, int z)
    {
        return _data[x * Height + y * Width + z];
    }

    public T Get(Vector3Int pos)
    {
        return Get(pos.X, pos.Y, pos.Z);
    }

    public void Set(int x, int y, int z, T value)
    {
        _data[x * Height + y * Width + z] = value;
    }

    public void Set(Vector3Int pos, T value)
    {
        Set(pos.X, pos.Y, pos.Z, value);
    }
}
