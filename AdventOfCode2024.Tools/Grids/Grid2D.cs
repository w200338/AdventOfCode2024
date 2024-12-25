namespace AdventOfCode2024.Tools.Grids;

using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mathematics._2DShapes;
using Mathematics.Vectors;

public class Grid2D<T> : IEnumerable<Grid2D<T>.EnumerationResult>
{
    private readonly List<T> _data;
    private readonly RectangleInt _bounds;

    public int Width { get; private set; }

    public int Height { get; private set; }

    public T this[int x, int y]
    {
        get => Get(x, y);
        set => Set(x, y, value);
    }

    public T this[Vector2Int pos]
    {
        get => Get(pos);
        set => Set(pos, value);
    }

    public RectangleInt Bounds => _bounds;

    public EnumerationResultItemComparer<T> ResultItemComparer { get; } = new EnumerationResultItemComparer<T>();

    public Grid2D(Vector2Int size) : this(size.X, size.Y)
    {
    }

    public Grid2D(int width, int height)
    {
        Width = width;
        Height = height;

        _data = new List<T>(Width * Height);
        for (int i = 0; i < Width * Height; i++)
        {
            _data.Add(default!);
        }

        _bounds = new RectangleInt(Vector2Int.Zero, new Vector2Int(Width, Height) - Vector2Int.One);
    }

    /// <summary>
    /// Every inner array is a row in the grid, outer array is the collection of rows
    /// </summary>
    /// <param name="data"></param>
    /// <exception cref="Exception"></exception>
    public Grid2D(T[][] data)
    {
        Width = data[0].Length;
        Height = data.Length;

        _bounds = new RectangleInt(Vector2Int.Zero, new Vector2Int(Width, Height) - Vector2Int.One);

        _data = data.SelectMany(line => line)
            .ToList();
    }

    public Grid2D(List<List<T>> data)
    {
        if (data.Max(l => l.Count) != data.Min(l => l.Count))
        {
            throw new Exception("Input must be rectangular");
        }

        Width = data[0].Count;
        Height = data.Count;

        _bounds = new RectangleInt(Vector2Int.Zero, new Vector2Int(Width, Height) - Vector2Int.One);

        _data = data.SelectMany(line => line)
            .ToList();
    }

    public static Grid2D<char> CreateFromString(string input)
    {
        char[][] data = input.Split("\r\n").Select(s => s.ToCharArray()).ToArray();
        return new Grid2D<char>(data);
    }

    public T Get(int x, int y) => _data[y * Width + x];

    public T Get(Vector2Int pos) => Get(pos.X, pos.Y);

    public void Set(int x, int y, T value)
    {
        _data[y * Width + x] = value;
    }

    public void Set(Vector2Int pos, T value) => Set(pos.X, pos.Y, value);

    /// <summary>
    /// Set all cells to the same value
    /// </summary>
    /// <param name="value"></param>
    public void SetAll(T value)
    {
        for (int i = 0; i < _data.Count; i++)
        {
            _data[i] = value;
        }
    }

    /// <summary>
    /// Get all neighboring values next to this one
    /// </summary>
    /// <param name="pos"></param>
    /// <param name="diagonals"></param>
    /// <returns></returns>
    public List<EnumerationResult> GetNeighbours(Vector2Int pos, bool diagonals = true) => GetNeighbours(pos.X, pos.Y, diagonals);

    /// <summary>
    /// Get all neighboring values next to this one
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="diagonals"></param>
    /// <returns></returns>
    public List<EnumerationResult> GetNeighbours(int x, int y, bool diagonals = true)
    {
        var surrounding = new List<EnumerationResult>(8);
        if (x > 0)
        {
            surrounding.Add(new EnumerationResult(x - 1, y, Get(x - 1, y)));

            if (diagonals)
            {
                if (y > 0)
                {
                    surrounding.Add(new EnumerationResult(x - 1, y - 1, Get(x - 1, y - 1)));
                }
                if (y < Height - 1)
                {
                    surrounding.Add(new EnumerationResult(x - 1, y + 1, Get(x - 1, y + 1)));
                }
            }
        }
        if (x < Width - 1)
        {
            surrounding.Add(new EnumerationResult(x + 1, y, Get(x + 1, y)));

            if (diagonals)
            {
                if (y > 0)
                {
                    surrounding.Add(new EnumerationResult(x + 1, y - 1, Get(x + 1, y - 1)));
                }
                if (y < Height - 1)
                {
                    surrounding.Add(new EnumerationResult(x + 1, y + 1, Get(x + 1, y + 1)));
                }
            }
        }

        if (y > 0)
        {
            surrounding.Add(new EnumerationResult(x, y - 1, Get(x, y - 1)));
        }
        if (y < Height - 1)
        {
            surrounding.Add(new EnumerationResult(x, y + 1, Get(x, y + 1)));
        }
        return surrounding;
    }

    public IEnumerable<List<EnumerationResult>> GetRows() => this.Chunk(Width).Select(chunk => chunk.ToList());

    public IEnumerable<List<EnumerationResult>> GetColumns()
    {
        List<EnumerationResult> allItems = this.ToList();

        for (int i = 0; i < Width; i++)
        {
            yield return allItems.Where((_, index) => index % Width == i).ToList();
        }
    }

    /// <summary>
    /// Get an enumerator which enumerates the entire grid row-by-row
    /// </summary>
    /// <returns></returns>
    public IEnumerator<EnumerationResult> GetEnumerator()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                yield return new EnumerationResult(x, y, Get(x, y));
            }
        }
    }

    /// <inheritdoc />
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public readonly record struct EnumerationResult
    {
        public int X { get; }

        public int Y { get; }

        public T Item { get; }

        /// <summary>
        /// Is this an actual result? otherwise it's the default result
        /// <br />
        /// Useful when doing .FirstOrDefault()
        /// </summary>
        public bool IsValid { get; }

        public Vector2Int Position => new Vector2Int(X, Y);

        public EnumerationResult(int x, int y, T item)
        {
            X = x;
            Y = y;
            Item = item;

            IsValid = true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator T(EnumerationResult res) => res.Item;

        public override string ToString()
        {
            return $"{Position} {Item}";
        }
    }

    public class EnumerationResultItemComparer<T> : IEqualityComparer<Grid2D<T>.EnumerationResult>
    {
        public bool Equals(Grid2D<T>.EnumerationResult x, Grid2D<T>.EnumerationResult y)
        {
            return Equals(x.Item, y.Item);
        }

        public int GetHashCode(Grid2D<T>.EnumerationResult obj)
        {
            return HashCode.Combine(obj.Item);
        }
    }
}