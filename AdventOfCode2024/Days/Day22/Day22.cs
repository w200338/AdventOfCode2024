namespace AdventOfCode2024.Days.Day22;

public class Day22 : BaseDay
{
    /// <inheritdoc />
    public override string Part1()
    {
        long result = 0;

        List<long> inputNumbers = InputAsNumbers;
        foreach (long inputNumber in inputNumbers)
        {
            long secretNumber = inputNumber;
            for (int i = 0; i < 2000; i++)
            {
                secretNumber = ((secretNumber * 64) ^ secretNumber) % 16777216;
                secretNumber = ((secretNumber / 32) ^ secretNumber) % 16777216;
                secretNumber = ((secretNumber * 2048) ^ secretNumber) % 16777216;
                //Console.WriteLine(secretNumber);
            }

            result += secretNumber;
        }

        return result.ToString();
    }

    /// <inheritdoc />
    public override string Part2()
    {
        long highestResult = 0;

        Dictionary<Pattern, long> totals = new Dictionary<Pattern, long>();
        List<Value> currentPatternSequence = new List<Value>(2000);
        HashSet<Pattern> seenPatterns = new HashSet<Pattern>(2000);

        foreach (long inputNumber in InputAsNumbers)
        {
            currentPatternSequence.Clear();
            long secretNumber = inputNumber;
            sbyte lastBananas = (sbyte)(secretNumber % 10);
            
            for (int i = 0; i < 2000; i++)
            {
                secretNumber = ((secretNumber * 64) ^ secretNumber) % 16777216;
                secretNumber = ((secretNumber / 32) ^ secretNumber) % 16777216;
                secretNumber = ((secretNumber * 2048) ^ secretNumber) % 16777216;

                var currentBananas = (sbyte) (secretNumber % 10);
                currentPatternSequence.Add(new Value((sbyte) (currentBananas - lastBananas), currentBananas));
                lastBananas = currentBananas;
            }

            seenPatterns.Clear();
            for (int i = 0; i < currentPatternSequence.Count - 3; i++)
            {
                Pattern currentPattern = new Pattern(currentPatternSequence[i].Change, currentPatternSequence[i + 1].Change, currentPatternSequence[i + 2].Change, currentPatternSequence[i + 3].Change);
                if (!seenPatterns.Add(currentPattern))
                {
                    continue;
                }

                sbyte bananas = currentPatternSequence[i + 3].Bananas;
                if (!totals.TryAdd(currentPattern, bananas))
                {
                    totals[currentPattern] += bananas;
                }
            }
        }
        

        // 2410?
        // higher than 2185
        return totals.Values.Max().ToString();

        
        Parallel.ForEach(GenerateTargetSequence(), targetSequence =>
        //foreach (List<long> targetSequence in GenerateTargetSequence())
        {
            long currentTotal = 0;

            foreach (long buyerNumber in InputAsNumbers)
            {
                long secretNumber = buyerNumber;
                long lastPrice = 0;
                long priceDiff = 0;
                Queue<long> priceDiffs = new Queue<long>();

                for (int i = 0; i < 2000; i++)
                {
                    secretNumber = ((secretNumber * 64) ^ secretNumber) % 16777216;
                    secretNumber = ((secretNumber / 32) ^ secretNumber) % 16777216;
                    secretNumber = ((secretNumber * 2048) ^ secretNumber) % 16777216;

                    if (i > 0)
                    {
                        priceDiff = (secretNumber % 10) - lastPrice;
                        priceDiffs.Enqueue(priceDiff);

                        if (priceDiffs.Count > 4)
                        {
                            priceDiffs.Dequeue();
                        }

                        if (priceDiffs.Count == 4)
                        {
                            List<long> currentDiffs = priceDiffs.ToList();
                            bool allSame = true;
                            for (var j = 0; j < currentDiffs.Count; j++)
                            {
                                if (currentDiffs[j] != targetSequence[j])
                                {
                                    allSame = false;
                                    break;
                                }
                            }

                            if (allSame)
                            {
                                currentTotal += secretNumber % 10;
                                break;
                            }
                        }
                    }

                    lastPrice = secretNumber % 10;
                }
            }

            if (currentTotal > highestResult)
            {
                Console.WriteLine($"New highest result: ({targetSequence[0]}, {targetSequence[1]}, {targetSequence[2]}, {targetSequence[3]}) : {currentTotal}");
                highestResult = currentTotal;
            }
        });
        
        // not 2149
        // 2191
        return highestResult.ToString();
    }

    private readonly record struct Pattern(sbyte A, sbyte B, sbyte C, sbyte D);

    private readonly record struct Value(sbyte Change, sbyte Bananas);

    private IEnumerable<List<long>> GenerateTargetSequence()
    {
        for (int i = -9; i <= 9; i++)
        {
            for (int j = -9; j <= 9; j++)
            {
                for (int k = -9; k <= 9; k++)
                {
                    for (int l = -9; l <= 9; l++)
                    {
                        yield return [i, j, k, l];
                    }
                }
            }
        }
    }
}
