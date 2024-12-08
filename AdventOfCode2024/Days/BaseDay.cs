namespace AdventOfCode2024.Days;

using Tools.Grids;
using Tools.Mathematics.Vectors;

public abstract class BaseDay
{
    private List<string>? _inputLines;

    private List<long>? _inputLinesAsNumbers;

    private List<Vector2Int>? _inputLinesAsVector2;

    private char[][]? _inputAsChars;
    private List<List<char>>? _inputAsLists;

    private Grid2D<char>? _inputAsGrid;

    protected string Input = null!;

    public async Task ReadInput()
    {
        using StreamReader reader = new StreamReader($"Days/{GetType().Name}/input.txt");

        Input = await reader.ReadToEndAsync();
    }

    public List<string> InputLines => InputAsStrings;

    public List<string> InputAsStrings
    {
        get
        {
            if (_inputLines is not null)
            {
                return _inputLines;
            }

            _inputLines ??= Input.Split(Environment.NewLine).ToList();
            if (_inputLines.Last() == string.Empty)
            {
                _inputLines.RemoveAt(_inputLines.Count - 1);
            }

            return _inputLines;
        }
    }

    public List<long> InputAsNumbers => _inputLinesAsNumbers ??= InputAsStrings.Select(long.Parse).ToList();

    public List<Vector2Int> InputAsVector2 => _inputLinesAsVector2 ??= InputAsStrings.Select(line =>
    {
        string[] values = line.Split(',');
        return new Vector2Int(int.Parse(values[0]), int.Parse(values[1]));
    })
        .ToList();

    /// <summary>
    /// 2D array
    /// </summary>
    public char[][] InputAsCharArray
    {
        get
        {
            if (_inputAsChars is not null)
            {
                return _inputAsChars;
            }

            List<string> allLines = InputAsStrings;
            _inputAsChars = new char[allLines.Count][];

            for (var i = 0; i < allLines.Count; i++)
            {
                _inputAsChars[i] = allLines[i].ToCharArray();
            }

            return _inputAsChars;
        }
    }

    public List<List<char>> InputAsLists
    {
        get
        {
            if (_inputAsLists is not null)
            {
                return _inputAsLists;
            }

            _inputAsLists = InputAsStrings.Select(l => l.ToCharArray().ToList()).ToList();

            return _inputAsLists;
        }
    }

    /// <summary>
    /// Convert input into a grid of characters
    /// </summary>
    public Grid2D<char> InputAsGrid => _inputAsGrid ??= new Grid2D<char>(InputAsCharArray);

    public abstract string Part1();

    public abstract string Part2();
}

