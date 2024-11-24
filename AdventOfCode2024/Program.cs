namespace AdventOfCode2024;

using System.Diagnostics;
using Days;

internal class Program
{
    static void Main(string[] args)
    {
        int day;

        // auto select day in december 2023
        DateTime today = DateTime.Now;
        if (today.Year == 2024 && today.Month == 12 && today.Day <= 25)
        {
            day = today.Day;
        }
        else
        {
            Console.WriteLine("Select a day:");
            day = int.Parse(Console.ReadLine() ?? throw new ArgumentException("Expected an input"));
        }

        string dayName = $"Day{(day < 10 ? "0" + day : day.ToString())}";
        Type type = Type.GetType($"AdventOfCode2024.Days.{dayName}.{dayName}") ?? throw new Exception("Could not find type for selected day");
        BaseDay currentDay = Activator.CreateInstance(type) as BaseDay ?? throw new Exception("Could not create instance of day type");

        // execute day
        currentDay.ReadInput().Wait();

        long part1StartTime = Stopwatch.GetTimestamp();
        Console.WriteLine("Part 1");
        Console.WriteLine(currentDay.Part1());
        Console.WriteLine($"took {Stopwatch.GetElapsedTime(part1StartTime).TotalMilliseconds} ms");

        Console.WriteLine();

        long part2StartTime = Stopwatch.GetTimestamp();
        Console.WriteLine("Part 2");
        Console.WriteLine(currentDay.Part2());
        Console.WriteLine($"took {Stopwatch.GetElapsedTime(part2StartTime).TotalMilliseconds} ms");

        Console.Write("\nPress any key to quit");
        Console.ReadKey();

    }
}