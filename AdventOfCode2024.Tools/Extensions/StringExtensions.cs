namespace AdventOfCode2024.Tools.Extensions;

public static class StringExtensions
{
    /// <summary>
    /// Get all numbers in a string.
    /// <br />
    /// E.g.: "x=12,y=16" returns 12 and 16
    /// </summary>
    /// <param name="input"></param>
    /// <param name="includeNegatives"></param>
    /// <returns></returns>
    public static List<int> ExtractInts(this string input, bool includeNegatives = false) =>
        ExtractNumbers(input, includeNegatives).Select(i => (int)i).ToList();

    /// <summary>
    /// Get all numbers in a string.
    /// <br />
    /// E.g.: "x=12,y=16" returns 12 and 16
    /// </summary>
    /// <param name="input"></param>
    /// <param name="includeNegatives"></param>
    /// <returns></returns>
    public static List<long> ExtractNumbers(this string input, bool includeNegatives = false)
    {
        List<long> numbers = new List<long>();

        long currentNumber = 0;
        bool hadNumber = false;
        for (var i = 0; i < input.Length; i++)
        {
            if (char.IsDigit(input[i]))
            {
                currentNumber *= 10;
                if (currentNumber >= 0)
                {
                    currentNumber += Convert.ToInt32(input[i].ToString());
                }
                else
                {
                    currentNumber -= Convert.ToInt32(input[i].ToString());
                }

                if (includeNegatives && !hadNumber && i > 0 && input[i - 1] == '-')
                {
                    currentNumber = -currentNumber;
                }

                hadNumber = true;
            }
            else if (hadNumber)
            {
                numbers.Add(currentNumber);
                currentNumber = 0;
                hadNumber = false;
            }
        }

        if (hadNumber)
        {
            numbers.Add(currentNumber);
        }

        return numbers;
    }

    public static List<string> ExtractLetters(this string input)
    {
        List<string> foundWords = new List<string>();

        string currentWord = "";
        bool hadLetter = false;
        for (var i = 0; i < input.Length; i++)
        {
            if (char.IsLetter(input[i]))
            {
                currentWord += input[i];

                hadLetter = true;
            }
            else if (hadLetter)
            {
                foundWords.Add(currentWord);
                currentWord = "";
                hadLetter = false;
            }
        }

        if (hadLetter)
        {
            foundWords.Add(currentWord);
        }

        return foundWords;
    }

    public static List<string> ExtractLettersAndNumbers(this string input)
    {
        List<string> foundWords = new List<string>();

        string currentWord = "";
        bool hadLetter = false;
        for (var i = 0; i < input.Length; i++)
        {
            if (char.IsLetterOrDigit(input[i]))
            {
                currentWord += input[i];

                hadLetter = true;
            }
            else if (hadLetter)
            {
                foundWords.Add(currentWord);
                currentWord = "";
                hadLetter = false;
            }
        }

        if (hadLetter)
        {
            foundWords.Add(currentWord);
        }

        return foundWords;
    }
}
