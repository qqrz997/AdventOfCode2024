using System.Reflection;
using System.Text.RegularExpressions;
using AdventOfCode.Common;

namespace AdventOfCode;

internal static class Program
{
    public static void Main()
    {
        Console.WriteLine("Advent of Code");
        Console.WriteLine("Displaying available solutions:");
        
        var solutionInfoMap = ProblemUtil.GetProblemSolutions();
        
        foreach (var group in solutionInfoMap.GroupBy(kvp => kvp.Key.Year))
        {
            var days = group.Select(kvp => kvp.Key.Day).Order();
            Console.WriteLine($"Year {group.Key} - Days: {string.Join(", ", days)}");
        }

        var inputSolutionInfo = GetInputRoutine();

        if (!solutionInfoMap.TryGetValue(inputSolutionInfo, out var selectedType))
        {
            Console.WriteLine("Failed to get solution info for input...");
            Console.ReadKey();
            return;
        }

        Console.WriteLine($"Running {inputSolutionInfo.Year}/12/{inputSolutionInfo.Day}...");
        var problemSolution = Activator.CreateInstance(selectedType) as IProblemSolution;

        try
        {
            problemSolution?.Run();
        }
        catch (Exception e)
        {
            Console.WriteLine($"Oops! Encountered a {e.GetType().Name}");
        }

        Console.ReadKey();
        return;

        SolutionInfo GetInputRoutine()
        {
            while (true)
            {
                Console.WriteLine("Enter the year and day to run i.e. \"2024 5\":");
                string? input = null;
                var inputRegex = new Regex(@"^(\d*)\s(\d*)$", RegexOptions.Compiled);
                while (input is null or [])
                {
                    input = Console.ReadLine();
                    if (input is not null && inputRegex.IsMatch(input))
                    {
                        break;
                    }
                    Console.WriteLine("Invalid input");
                }

                var match = inputRegex.Match(input);
                var year = int.Parse(match.Groups[1].Value);
                var day = int.Parse(match.Groups[2].Value);
                var solutionInfo = new SolutionInfo(year, day);
                if (solutionInfoMap.ContainsKey(solutionInfo))
                {
                    return solutionInfo;
                }
            }
        }
    }
}