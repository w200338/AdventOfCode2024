namespace AdventOfCode2024.Days.Day24;

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;

public class Day24 : BaseDay
{
    /// <inheritdoc />
    public override string Part1()
    {
        var inputParts = Input.Split("\r\n\r\n");

        Dictionary<string, bool?> initialValues = inputParts[0].Split("\r\n").Select(x => x.Split(": ")).ToDictionary(x => x[0], x => (bool?)(x[1] == "1"));

        var operations = inputParts[1].Split("\r\n").Select(x => x.Split(" ")).Select(x => new Operation
        {
            Input1 = x[0],
            Operand = x[1],
            Input2 = x[2],
            
            Output = x[4]
        }).ToList();

        operations
            .SelectMany(op => new[] { op.Input1, op.Input2, op.Output })
            .Distinct()
            .ToList()
            .ForEach(x => { initialValues.TryAdd(x, null); });

        while (operations.Any(op => !op.Completed))
        {
            foreach (Operation operation in operations.Where(op => !op.Completed))
            {
                if (initialValues[operation.Input1] is null || initialValues[operation.Input2] is null)
                {
                    continue;
                }

                switch (operation.Operand)
                {
                    case "AND":
                        initialValues[operation.Output] = initialValues[operation.Input1] & initialValues[operation.Input2];
                        operation.Completed = true;
                        break;

                    case "OR":
                        initialValues[operation.Output] = initialValues[operation.Input1] | initialValues[operation.Input2];
                        operation.Completed = true;
                        break;

                    case "XOR":
                        initialValues[operation.Output] = initialValues[operation.Input1] ^ initialValues[operation.Input2];
                        operation.Completed = true;
                        break;
                }
            }
        }

        long output = 0;
        foreach (bool? b in initialValues.Where(iv => iv.Key.StartsWith('z')).OrderByDescending(iv => iv.Key).Select(iv => iv.Value))
        {
            output <<= 1;
            if (b == true)
            {
                output += 1;
            }
        }

        return output.ToString();
    }

    /// <inheritdoc />
    public override string Part2()
    {
        var inputParts = Input.Split("\r\n\r\n");

        Dictionary<string, bool?> initialValues = inputParts[0].Split("\r\n").Select(x => x.Split(": ")).ToDictionary(x => x[0], x => (bool?)(x[1] == "1"));

        int operandLength = initialValues.Count / 2;

        var operations = inputParts[1].Split("\r\n").Select(x => x.Split(" ")).Select(x => new Operation
        {
            Input1 = x[0],
            Operand = x[1],
            Input2 = x[2],

            Output = x[4]
        }).ToList();

        operations
            .SelectMany(op => new[] { op.Input1, op.Input2, op.Output })
            .Distinct()
            .ToList()
            .ForEach(x => { initialValues.TryAdd(x, null); });

        // Full adder logic
        // A XOR B XOR C0 => Z1
        // A1 XOR B1 => P1
        // C0 XOR P1 => Z1

        // ((A XOR B) AND C0) OR (A AND B) => C1
        // P1 AND C0 => R1
        // A1 AND B1 => G1
        // R1 OR  G1 => C1

        List<string> swappedOutputs = new List<string>();
        
        string? c0 = null; // carry from previous addition (C in)
        for (int i = 0; i < operandLength; i++)
        {
            var a1 = $"x{i:D2}"; // input A
            var a2 = $"y{i:D2}"; // input B

            string? p1 = FindOperation(operations, a1, a2, "XOR")?.Output; // Carry Propagate
            string? g1 = FindOperation(operations, a1, a2, "AND")?.Output; // Carry Generate

            string? z1 = null; // output (Sum)
            string? c1 = null; // next carry (C out)

            if (c0 is not null)
            {
                string? r1 = FindOperation(operations, c0, p1, "AND")?.Output; // intermediate value
                if (r1 is null)
                {
                    swappedOutputs.Add(p1);
                    swappedOutputs.Add(g1);
                    Console.WriteLine($"issue found: swap {p1} with {g1}");

                    (p1, g1) = (g1, p1);
                    r1 = FindOperation(operations, c0, p1, "AND")!.Output;
                }

                z1 = FindOperation(operations, c0, p1, "XOR")!.Output;
                if (p1?.StartsWith('z') ?? false)
                {
                    swappedOutputs.Add(p1);
                    swappedOutputs.Add(z1);
                    Console.WriteLine($"issue found: swap {p1} with {z1}");

                    (p1, z1) = (z1, p1);
                }

                if (g1?.StartsWith('z') ?? false)
                {
                    swappedOutputs.Add(g1);
                    swappedOutputs.Add(z1);
                    Console.WriteLine($"issue found: swap {g1} with {z1}");

                    (g1, z1) = (z1, g1);
                }

                if (r1.StartsWith('z'))
                {
                    swappedOutputs.Add(r1);
                    swappedOutputs.Add(z1);
                    Console.WriteLine($"issue found: swap {r1} with {z1}");

                    (r1, z1) = (z1, r1);
                }

                c1 = FindOperation(operations, r1, g1, "OR")?.Output;
            }

            // check for wrong carry
            if (c1 is not null && c1.StartsWith('z') && c1 != $"z{operandLength:D2}") // ignore Z44 and Z45 needing to be swapped
            {
                swappedOutputs.Add(c1);
                swappedOutputs.Add(z1!);
                Console.WriteLine($"issue found: swap {z1} with {c1}");

                (c1, z1) = (z1, c1);
            }

            // shift the carry
            if (c0 is not null)
            {
                c0 = c1;
            }
            else
            {
                c0 = g1;
            }
        }

        // not z10,vcf,z17,fhg,fsq,dvb,z39,tnc
        Console.WriteLine(string.Join(',', swappedOutputs.Order()));


        /*
        var copiedValues = initialValues.ToDictionary(x => x.Key, x => x.Value);

        var input1 = GetNumber(copiedValues, 'x');
        var input2 = GetNumber(copiedValues, 'y');

        RunOperations(operations, copiedValues);
        var output = GetNumber(copiedValues, 'z');

        // find all values attached to the outputs which are different
        long mask = (1L << (operandLength + 2)) - 1;
        //var differentBitsToCheck = output & mask;

        var diff = (output & mask) ^ (input1 + input2);
        //var diff = Math.Max(input1 + input2, output) - Math.Min(input1 + input2, output);
        //diff &= mask;
        Console.WriteLine(Convert.ToString(diff, 2));
        */

        /*
        //HashSet<Operation> allSwappableOperations = new HashSet<Operation>();
        for (int i = 0; i <= operandLength + 1; i++)
        {
            // find first bits which are different
            if (((1 << i) & diff) == 0)
            {
                continue;
            }

            var linkedOperations = GetAllLinkedOperations(operations, $"z{i - 1:D2}");
            linkedOperations.AddRange(GetAllLinkedOperations(operations, $"z{i:D2}"));

            foreach (Operation linkedOperation in linkedOperations)
            {
                
            }

            //Console.WriteLine(i);
            //
            //var linkedOperations = GetAllLinkedOperations(operations, $"z{i-1:D2}");
            //foreach (Operation linkedOperation in linkedOperations)
            //{
            //    Console.WriteLine(linkedOperation.ToString());
            //}
            //
            //Console.WriteLine();
            //Console.WriteLine();
            //
            //linkedOperations = GetAllLinkedOperations(operations, $"z{i:D2}");
            //foreach (Operation linkedOperation in linkedOperations)
            //{
            //    Console.WriteLine(linkedOperation.ToString());
            //}
            //
            //Console.WriteLine();
            //Console.WriteLine();
            ////allSwappableOperations.AddRange(GetAllLinkedOperations(operations, $"z{i:D2}"));
            //// find all operations linked to the output
        }
        */

        //SwapGates(operations, allSwappableOperations.ToList(), copiedValues);

        //var diff = (output & differentBitsToCheck) ^ (input1 + input2);
        //Console.WriteLine(Convert.ToString(diff, 2));

        //return output.ToString();
        return "";
    }

    private Operation? FindOperation(List<Operation> operations, string input1, string input2, string operand)
    {
        return operations.FirstOrDefault(op => op.Operand == operand && ((op.Input1 == input1 && op.Input2 == input2) || (op.Input1 == input2 && op.Input2 == input1)));
    }

    private static List<Operation> GetAllLinkedOperations(List<Operation> allOperations, string finalOutputName, int maxDepth = 4)
    {
        List<Operation> filteredOperations = new List<Operation>();

        Queue<QueueItem> outputNamesToCheck = new Queue<QueueItem>();
        outputNamesToCheck.Enqueue(new QueueItem(finalOutputName, 0));

        while (outputNamesToCheck.Any())
        {
            var item = outputNamesToCheck.Dequeue();
            // find all operations linked to the output

            Operation? operation = allOperations.FirstOrDefault(op => op.Output == item.OutputName);
            if (operation is not null)
            {
                filteredOperations.Add(operation);

                if (item.Depth >= maxDepth)
                {
                    continue;
                }

                outputNamesToCheck.Enqueue(new QueueItem(operation.Input1, item.Depth + 1));
                outputNamesToCheck.Enqueue(new QueueItem(operation.Input2, item.Depth + 1));
            }
        }

        return filteredOperations;
    }

    private record struct QueueItem(string OutputName, int Depth);

    private static void RunOperations(List<Operation> operations, Dictionary<string, bool?> copiedValues)
    {
        foreach (Operation operation in operations)
        {
            operation.Completed = false;
        }

        while (operations.Any(op => !op.Completed))
        {
            foreach (Operation operation in operations.Where(op => !op.Completed))
            {
                if (copiedValues[operation.Input1] is null || copiedValues[operation.Input2] is null)
                {
                    continue;
                }

                switch (operation.Operand)
                {
                    case "AND":
                        copiedValues[operation.Output] = copiedValues[operation.Input1] & copiedValues[operation.Input2];
                        operation.Completed = true;
                        break;

                    case "OR":
                        copiedValues[operation.Output] = copiedValues[operation.Input1] | copiedValues[operation.Input2];
                        operation.Completed = true;
                        break;

                    case "XOR":
                        copiedValues[operation.Output] = copiedValues[operation.Input1] ^ copiedValues[operation.Input2];
                        operation.Completed = true;
                        break;
                }
            }
        }
    }

    private static long GetNumber(Dictionary<string, bool?> copiedValues, char startingChar)
    {
        long output = 0;
        foreach (bool? b in copiedValues.Where(iv => iv.Key.StartsWith(startingChar)).OrderByDescending(iv => iv.Key).Select(iv => iv.Value))
        {
            output <<= 1;
            if (b == true)
            {
                output += 1;
            }
        }

        return output;
    }

    private static void SwapGates(List<Operation> allOperations, List<Operation> operationsToSwap, Dictionary<string, bool?> initialValues)
    {
        var input1 = GetNumber(initialValues, 'x');
        var input2 = GetNumber(initialValues, 'y');

        // combination(222, 2) ^ 4 = 24531 ^ 4 = 362 127 085 961 941 521 possibilities to check
        HashSet<Operation> currentOptions = new HashSet<Operation>();
        foreach ((Operation First, Operation Second) pair1 in operationsToSwap.CreatePairs())
        {
            Console.WriteLine($"{pair1.First}, {pair1.Second}");

            currentOptions.Add(pair1.First);
            currentOptions.Add(pair1.Second);

            foreach ((Operation First, Operation Second) pair2 in operationsToSwap.CreatePairs())
            {
                if (currentOptions.Contains(pair2.First) || currentOptions.Contains(pair2.Second))
                {
                    continue;
                }

                currentOptions.Add(pair2.First);
                currentOptions.Add(pair2.Second);

                foreach ((Operation First, Operation Second) pair3 in operationsToSwap.CreatePairs())
                {
                    if (currentOptions.Contains(pair3.First) || currentOptions.Contains(pair3.Second))
                    {
                        continue;
                    }

                    currentOptions.Add(pair3.First);
                    currentOptions.Add(pair3.Second);

                    foreach ((Operation First, Operation Second) pair4 in operationsToSwap.CreatePairs())
                    {
                        if (currentOptions.Contains(pair4.First) || currentOptions.Contains(pair4.Second))
                        {
                            continue;
                        }

                        // swap the gates
                        SwapOutputs(pair1.First, pair1.Second);
                        SwapOutputs(pair2.First, pair2.Second);
                        SwapOutputs(pair3.First, pair3.Second);
                        SwapOutputs(pair4.First, pair4.Second);

                        // run the operations and check output
                        var copiedValues = initialValues.ToDictionary(x => x.Key, x => x.Value);
                        RunOperations(allOperations, copiedValues);
                        var output = GetNumber(copiedValues, 'z');

                        if (output == input1 + input2)
                        {
                            Console.WriteLine("Swapped successfully");
                            List<string> outputs = [pair1.First.Output, pair1.Second.Output, pair2.First.Output, pair2.Second.Output, pair3.First.Output, pair3.Second.Output, pair4.First.Output, pair4.Second.Output];
                            Console.WriteLine(string.Join(',', outputs.Order()));
                            return;
                        }

                        // swap the gates back
                        SwapOutputs(pair1.First, pair1.Second);
                        SwapOutputs(pair2.First, pair2.Second);
                        SwapOutputs(pair3.First, pair3.Second);
                        SwapOutputs(pair4.First, pair4.Second);
                    }

                    currentOptions.Remove(pair3.First);
                    currentOptions.Remove(pair3.Second);
                }

                currentOptions.Remove(pair2.First);
                currentOptions.Remove(pair2.Second);

                /*
                // swap the gates
                SwapOutputs(pair1.First, pair1.Second);
                SwapOutputs(pair2.First, pair2.Second);

                // run the operations and check output
                var copiedValues = initialValues.ToDictionary(x => x.Key, x => x.Value);
                RunOperations(allOperations, copiedValues);
                var output = GetNumber(copiedValues, 'z');

                if (output == input1 & input2)
                {
                    Console.WriteLine("Swapped successfully");
                    List<string> outputs = [pair1.First.Output, pair1.Second.Output, pair2.First.Output, pair2.Second.Output];
                    Console.WriteLine(string.Join(',', outputs.Order()));
                    return;
                }

                // swap the gates back
                SwapOutputs(pair1.First, pair1.Second);
                SwapOutputs(pair2.First, pair2.Second);
                *//////
            }

            currentOptions.Remove(pair1.First);
            currentOptions.Remove(pair1.Second);
        }
    }

    private static void SwapOutputs(Operation first, Operation second)
    {
        var temp = first.Output;
        first.Output = second.Output;
        second.Output = temp;
    }

    [DebuggerDisplay("{ToString()}")]
    private class Operation
    {
        public required string Input1 { get; set; }

        public required string Input2 { get; set; }

        public required string Operand { get; set; }

        public required string Output { get; set; }

        public bool Completed { get; set; } = false;

        protected bool Equals(Operation other)
        {
            return Input1 == other.Input1 && Input2 == other.Input2 && Operand == other.Operand && Output == other.Output;
        }

        /// <inheritdoc />
        public override bool Equals(object? obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((Operation) obj);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return HashCode.Combine(Input1, Input2, Operand, Output);
        }

        public override string ToString()
        {
            return $"{Input1} {Operand} {Input2} -> {Output}";
        }
    }
}
