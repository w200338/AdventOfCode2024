namespace AdventOfCode2024.Days.Day17;

public class Day17 : BaseDay
{
    private long _registerA;
    private long _registerB;
    private long _registerC;

    /// <inheritdoc />
    public override string Part1()
    {
        List<int> inputNumbers = Input.ExtractInts();

        _registerA = inputNumbers[0];
        _registerB = inputNumbers[1];
        _registerC = inputNumbers[2];

        int instructionPointer = 0;

        inputNumbers = inputNumbers.Skip(3).ToList();

        while (true)
        {
            if (instructionPointer >= inputNumbers.Count)
            {
                break;
            }

            var instruction = inputNumbers[instructionPointer];
            instructionPointer++;
            
            switch (instruction)
            {
                // adv
                case 0:
                    // avoid crash
                    if (instructionPointer >= inputNumbers.Count)
                    {
                        break;
                    }

                    long advOperand = GetComboOperand(inputNumbers[instructionPointer]);
                    instructionPointer++;

                    _registerA = (int)(_registerA / Math.Pow(2, advOperand));
                    break;

                // bxl
                case 1:
                    _registerB = _registerB ^ inputNumbers[instructionPointer];
                    instructionPointer++;
                    break;

                // bst
                case 2:
                    _registerB = GetComboOperand(inputNumbers[instructionPointer]) % 8;
                    instructionPointer++;
                    break;

                // jnz
                case 3:
                    if (_registerA == 0)
                    {
                        break;
                    }
                    
                    instructionPointer = inputNumbers[instructionPointer];
                    break;

                // bcx
                case 4:
                    instructionPointer++; // ignore operand

                    _registerB ^= _registerC;
                    break;

                // out
                case 5:
                    long outOperand = GetComboOperand(inputNumbers[instructionPointer]) % 8;
                    instructionPointer++;

                    Console.Write(outOperand + ",");
                    break;

                // bdv
                case 6:
                    long bdvOperand = GetComboOperand(inputNumbers[instructionPointer]);
                    instructionPointer++;
                    _registerB = (int)(_registerA / Math.Pow(2, bdvOperand));
                    break;

                // cdv
                case 7:
                    long cdvOperand = GetComboOperand(inputNumbers[instructionPointer]);
                    instructionPointer++;
                    _registerC = (int)(_registerA / Math.Pow(2, cdvOperand));
                    break;
            }
        }

        return "";
    }

    private long GetComboOperand(int operandInstruction)
    {
        long operand;
        if (operandInstruction <= 3)
        {
            operand = operandInstruction;
        }
        else if (operandInstruction == 4)
        {
            operand = _registerA;
        }
        else if (operandInstruction == 5)
        {
            operand = _registerB;
        }
        else if (operandInstruction == 6)
        {
            operand = _registerC;
        }
        else
        {
            throw new Exception("Invalid operand in program");
        }

        return operand;
    }

    /// <inheritdoc />
    public override string Part2()
    {
        List<int> inputNumbers = Input.ExtractInts();

        _registerA = inputNumbers[0];
        _registerB = inputNumbers[1];
        _registerC = inputNumbers[2];

        inputNumbers = inputNumbers.Skip(3).ToList();
        //Span<long> inputOnStack = stackalloc long[inputNumbers.Count];

        long aRegisterValue = 35184389596059; // first output with some matching number
        //long aRegisterValue = 35184389596061; // second output with some matching number

        //long aRegisterValue = 38910345028507; // third output with some matching number
        int bestMatch = 0;

        Span<long> collectedNumbers = stackalloc long[inputNumbers.Count];
        while (true)
        {
            _registerA = aRegisterValue;
            _registerB = 0;
            _registerC = 0;

            collectedNumbers.Clear();
            bool success = RunProgram(inputNumbers, collectedNumbers);
            if (success)
            {
                /*
                for (int i = 0; i <= inputNumbers.Count - 10; i++)
                {
                    if (inputNumbers[i] != collectedNumbers[i])
                    {
                        success = false;
                        break;
                    }
                }
                */

                
                for (int i = 0; i < inputNumbers.Count; i++)
                {
                    if (collectedNumbers[i] != inputNumbers[i])
                    {
                        //if (i > bestMatch || (bestMatch > 12 && bestMatch == i))
                        if (i > bestMatch)
                        {
                            bestMatch = i;
                            Console.WriteLine($"Best match: {bestMatch} at {aRegisterValue}");
                        }

                        success = false;
                        break;
                    }
                }
                
            }
            
            if (success)
            {
                Console.WriteLine("Found it: " + aRegisterValue);
                //return aRegisterValue.ToString();
            }

            /*
            if (aRegisterValue % 1_000_000 == 0)
            {
                Console.WriteLine("Made it to " + aRegisterValue);
            }
            */

            //aRegisterValue <<= 1;
            //aRegisterValue++;
            aRegisterValue += 2097152; // at 6 matching digits
        }

        // lower than 258394985014173
        // 258394985014171
        return "";
    }

    private bool RunProgram(List<int> inputNumbers, Span<long> collectedNumbers)
    {
        int instructionPointer = 0;
        int currentOutputNumber = 0;

        while (true)
        {
            if (instructionPointer >= inputNumbers.Count)
            {
                break;
            }

            var instruction = inputNumbers[instructionPointer];
            instructionPointer++;

            switch (instruction)
            {
                // adv
                case 0:
                    // avoid crash
                    if (instructionPointer >= inputNumbers.Count)
                    {
                        break;
                    }

                    long advOperand = GetComboOperand(inputNumbers[instructionPointer]);
                    instructionPointer++;

                    _registerA = (long)(_registerA / Math.Pow(2, advOperand));
                    break;

                // bxl
                case 1:
                    _registerB = _registerB ^ inputNumbers[instructionPointer];
                    instructionPointer++;
                    break;

                // bst
                case 2:
                    _registerB = GetComboOperand(inputNumbers[instructionPointer]) % 8;
                    instructionPointer++;
                    break;

                // jnz
                case 3:
                    if (_registerA == 0)
                    {
                        break;
                    }

                    instructionPointer = inputNumbers[instructionPointer];
                    break;

                // bcx
                case 4:
                    instructionPointer++; // ignore operand

                    _registerB ^= _registerC;
                    break;

                // out
                case 5:
                    long outOperand = GetComboOperand(inputNumbers[instructionPointer]) % 8;
                    instructionPointer++;

                    if (currentOutputNumber >= inputNumbers.Count)
                    {
                        return false;
                    }

                    collectedNumbers[currentOutputNumber++] = outOperand;
                    break;

                // bdv
                case 6:
                    long bdvOperand = GetComboOperand(inputNumbers[instructionPointer]);
                    instructionPointer++;
                    _registerB = (long)(_registerA / Math.Pow(2, bdvOperand));
                    break;

                // cdv
                case 7:
                    long cdvOperand = GetComboOperand(inputNumbers[instructionPointer]);
                    instructionPointer++;
                    _registerC = (long)(_registerA / Math.Pow(2, cdvOperand));
                    break;
            }
        }

        return currentOutputNumber == inputNumbers.Count;
    }
}
