namespace AdventOfCode2024.Tools.Mathematics;

public static class MathUtils
{
    public static long GreatestCommonFactor(long a, long b)
    {
        while (b != 0)
        {
            long temp = b;
            b = a % b;
            a = temp;
        }

        return a;
    }

    public static long LeastCommonMultiple(long a, long b) => (a / GreatestCommonFactor(a, b)) * b;
}
