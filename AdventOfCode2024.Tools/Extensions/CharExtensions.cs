namespace AdventOfCode2024.Tools.Extensions;

public static class CharExtensions
{
    public static int ExtractNumber(this char c)
    {
        if (!char.IsDigit(c))
        {
            throw new ArgumentException(nameof(c));
        }

        return c - '0';
    }
}
