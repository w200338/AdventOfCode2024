namespace AdventOfCode2024.Days.Day11;

public class Day11 : BaseDay
{
    /// <inheritdoc />
    public override string Part1()
    {
        List<long> inputNumbers = Input.Split(' ')
            .Select(long.Parse)
            .ToList();

        for (int i = 0; i < 25; i++)
        {
            List<long> output = new List<long>();

            foreach (long number in inputNumbers)
            {
                if (number == 0)
                {
                    output.Add(1);
                }
				else if (number.ToString().Length % 2 == 0) // even digits
				{
                    var totalNumber = number.ToString();
                    var half = totalNumber.Length / 2;

                    var firstHalf = long.Parse(totalNumber.Substring(0, half));
                    var secondHalf = long.Parse(totalNumber.Substring(half));

                    output.Add(firstHalf);
                    output.Add(secondHalf);
                }
                else
                {
                    output.Add(number * 2024);
                }
            }

            inputNumbers = output;
        }

        return inputNumbers.Count.ToString();
    }

    /// <inheritdoc />
    public override string Part2()
    {
        Dictionary<long, long> inputNumbers = Input.Split(' ')
            .Select(long.Parse)
            .GroupBy(i => i)
            .ToDictionary(g => g.Key, g => (long)g.Count());

        for (int i = 0; i < 75; i++)
        {
            var output = new Dictionary<long, long>();

            foreach (KeyValuePair<long, long> number in inputNumbers)
            {
                if (number.Key == 0)
                {
                    if (output.ContainsKey(1))
                    {
                        output[1] += number.Value;
                    }
                    else
                    {
                        output.Add(1, number.Value);
                    }
                }
                else if (number.Key.ToString().Length % 2 == 0) // even digits
                {
                    var totalNumber = number.Key.ToString();
                    var half = totalNumber.Length / 2;

                    var firstHalf = long.Parse(totalNumber.Substring(0, half));
                    var secondHalf = long.Parse(totalNumber.Substring(half));

                    if (output.ContainsKey(firstHalf))
                    {
                        output[firstHalf] += number.Value;
                    }
                    else
                    {
                        output.Add(firstHalf, number.Value);
                    }

                    if (output.ContainsKey(secondHalf))
                    {
                        output[secondHalf] += number.Value;
                    }
                    else
                    {
                        output.Add(secondHalf, number.Value);
                    }
                    
                }
                else
                {
                    if (output.ContainsKey(number.Key * 2024))
                    {
                        output[number.Key * 2024] += number.Value;
                    }
                    else
                    {
                        output.Add(number.Key * 2024, number.Value);
                    }
                }
            }

            Console.WriteLine(inputNumbers.Count);
            inputNumbers = output;
        }

        return inputNumbers.Values.Sum().ToString();
    }
}
