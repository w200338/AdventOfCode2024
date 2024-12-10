namespace AdventOfCode2024.Days.Day10;

public class Day10 : BaseDay
{
    private static readonly List<Vector2Int> Directions = [Vector2Int.Up, Vector2Int.Down, Vector2Int.Left, Vector2Int.Right];

    /// <inheritdoc />
    public override string Part1()
    {
        List<Grid2D<char>.EnumerationResult> startPositions = InputAsGrid
            .Where(c => c == '0')
            .ToList();

        int total = 0;
        foreach (Grid2D<char>.EnumerationResult startPosition in startPositions)
        {
            HashSet<Vector2Int> currentHeads = [startPosition.Position];
            HashSet<Vector2Int> newHeads = [];

            for (int i = 1; i <= 9; i++)
            {
                foreach (Vector2Int head in currentHeads)
                {
                    foreach (Vector2Int direction in Directions)
                    {
                        Vector2Int newPosition = head + direction;
                        if (InputAsGrid.Bounds.IsInRectangle(newPosition) && InputAsGrid[newPosition] == i + '0')
                        {
                            newHeads.Add(newPosition);
                        }
                    }
                }

                currentHeads = newHeads;
                newHeads = [];
            }

            total += currentHeads.Count;
        }

        return total.ToString();
    }

    /// <inheritdoc />
    public override string Part2()
    {
        List<Grid2D<char>.EnumerationResult> startPositions = InputAsGrid
            .Where(c => c == '0')
            .ToList();

        int total = 0;
        foreach (Grid2D<char>.EnumerationResult startPosition in startPositions)
        {
            List<Vector2Int> currentHeads = [startPosition.Position];
            List<Vector2Int> newHeads = [];

            for (int i = 1; i <= 9; i++)
            {
                foreach (Vector2Int head in currentHeads)
                {
                    foreach (Vector2Int direction in Directions)
                    {
                        Vector2Int newPosition = head + direction;
                        if (InputAsGrid.Bounds.IsInRectangle(newPosition) && InputAsGrid[newPosition] == i + '0')
                        {
                            newHeads.Add(newPosition);
                        }
                    }
                }

                currentHeads = newHeads;
                newHeads = [];
            }

            total += currentHeads.Count;
        }

        return total.ToString();
    }
}
