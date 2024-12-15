namespace AdventOfCode2024.Days.Day13;

public class Day13 : BaseDay
{
    /// <inheritdoc />
    public override string Part1()
    {
        var clawMachineInputs = Input.Split("\r\n\r\n", StringSplitOptions.RemoveEmptyEntries);

        int totalPresses = 0;
        foreach (string input in clawMachineInputs)
        {
            List<int> inputNumbers = input.ExtractNumbers().Select(i => (int)i).ToList();

            Vector2Int buttonA = new Vector2Int(inputNumbers[0], inputNumbers[1]);
            Vector2Int buttonB = new Vector2Int(inputNumbers[2], inputNumbers[3]);
            Vector2Int target = new Vector2Int(inputNumbers[4], inputNumbers[5]);

            int lowestTokenCost = int.MaxValue;
            for (int i = 0; i < 100; i++)
            {
                for (int j = 0; j < 100; j++)
                {
                    Vector2Int currentLocation = buttonA * i + buttonB * j;
                    if (currentLocation.X > target.X || currentLocation.Y > target.Y)
                    {
                        break;
                    }

                    if (currentLocation == target)
                    {
                        lowestTokenCost = Math.Min(lowestTokenCost, i * 3 + j * 1);
                    }
                }
            }

            if (lowestTokenCost != int.MaxValue)
            {
                totalPresses += lowestTokenCost;
            }
        }

        return totalPresses.ToString();
    }

    /// <inheritdoc />
    public override string Part2()
    {
        var clawMachineInputs = Input.Split("\r\n\r\n", StringSplitOptions.RemoveEmptyEntries);

        long totalTokens = 0;
        foreach (string input in clawMachineInputs)
        {
            List<long> numbers = input.ExtractNumbers();

            Vector2Long buttonA = new Vector2Long(numbers[0], numbers[1]);
            Vector2Long buttonB = new Vector2Long(numbers[2], numbers[3]);
            Vector2Long target = new Vector2Long(numbers[4] + 10000000000000, numbers[5] + 10000000000000);

            // tx = ax * a + bx * b
            // ty = ay * a + by * b
            // <=>
            // [tx] = [ax bx] * [a]
            // [ty] = [ay by] * [b]
            // <=>
            // a = (tx * by - ty * bx) / (ax * by - ay * bx)
            // b = (ax * ty - ay * tx) / (ax * by - ay * bx)

            long determinant = buttonA.X * buttonB.Y - buttonA.Y * buttonB.X;
            long a = (target.X * buttonB.Y - target.Y * buttonB.X) / determinant;
            long b = (buttonA.X * target.Y - buttonA.Y * target.X) / determinant;

            if (buttonA * a + buttonB * b == target)
            {
                totalTokens += a * 3 + b;
            }
        }

        return totalTokens.ToString();
    }
}
