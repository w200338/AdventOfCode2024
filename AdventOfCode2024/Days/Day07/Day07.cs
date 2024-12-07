namespace AdventOfCode2024.Days.Day07;

public class Day07 : BaseDay
{
    /// <inheritdoc />
    public override string Part1()
    {
        List<InputLine> lines = new List<InputLine>();

        foreach (string line in InputAsStrings)
        {
            var parts = line.Split(':', StringSplitOptions.TrimEntries);
            var result = long.Parse(parts[0]);
            var inputs = parts[1].Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(long.Parse).ToList();

            lines.Add(new InputLine(result, inputs));
        }

        long totalCalibrationAmount = 0;

        foreach (InputLine inputLine in lines)
        {
            int validCombinations = FindValidCombinations(inputLine.Result, inputLine.Inputs[0], inputLine.Inputs, 1);
            if (validCombinations > 0)
            {
                totalCalibrationAmount += inputLine.Result;
            }
        }

        return totalCalibrationAmount.ToString();
    }

    private int FindValidCombinations(long expectedResult, long currentAmount, List<long> inputs, int currentIndex)
    {
        if (currentAmount > expectedResult)
        {
            return 0;
        }

        if (currentIndex == inputs.Count)
        {
            return currentAmount == expectedResult
                ? 1
                : 0;
        }

        int totalCombinations = 0;
        totalCombinations += FindValidCombinations(expectedResult, currentAmount + inputs[currentIndex], inputs, currentIndex + 1);
        totalCombinations += FindValidCombinations(expectedResult, currentAmount * inputs[currentIndex], inputs, currentIndex + 1);

        return totalCombinations;
    }

    /// <inheritdoc />
    public override string Part2()
    {
        List<InputLine> lines = new List<InputLine>();

        foreach (string line in InputAsStrings)
        {
            var parts = line.Split(':', StringSplitOptions.TrimEntries);
            var result = long.Parse(parts[0]);
            var inputs = parts[1].Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(long.Parse).ToList();

            lines.Add(new InputLine(result, inputs));
        }

        long totalCalibrationAmount = 0;

        foreach (InputLine inputLine in lines)
        {
            int validCombinations = FindValidCombinationsPart2(inputLine.Result, inputLine.Inputs[0], inputLine.Inputs, 1);
            if (validCombinations > 0)
            {
                totalCalibrationAmount += inputLine.Result;
            }
        }

        return totalCalibrationAmount.ToString();
    }


    private int FindValidCombinationsPart2(long expectedResult, long currentAmount, List<long> inputs, int currentIndex)
    {
        if (currentAmount > expectedResult)
        {
            return 0;
        }

        if (currentIndex == inputs.Count)
        {
            return currentAmount == expectedResult
                ? 1
                : 0;
        }

        int totalCombinations = 0;
        totalCombinations += FindValidCombinationsPart2(expectedResult, currentAmount + inputs[currentIndex], inputs, currentIndex + 1);
        totalCombinations += FindValidCombinationsPart2(expectedResult, currentAmount * inputs[currentIndex], inputs, currentIndex + 1);

        long concatResult = long.Parse($"{currentAmount}{inputs[currentIndex]}");
        totalCombinations += FindValidCombinationsPart2(expectedResult, concatResult, inputs, currentIndex + 1);

        return totalCombinations;
    }

    private record InputLine(long Result, List<long> Inputs);
}
