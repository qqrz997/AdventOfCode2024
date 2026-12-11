using System.Reflection;
using System.Text.RegularExpressions;

namespace AdventOfCode.Common;

internal static partial class ProblemUtil
{
    public static Dictionary<SolutionInfo, Type> GetProblemSolutions()
    {
        var solutionBase = typeof(IProblemSolution);
        var problemSolutions = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t.IsClass && solutionBase.IsAssignableFrom(t));

        var namespaceRegex = NamespaceRegex();
        var dictionary = new Dictionary<SolutionInfo, Type>();
        
        foreach (var t in problemSolutions)
        {
            if (t.Namespace is null) continue;
            var match = namespaceRegex.Match(t.Namespace);
            if (!match.Success) continue;
            var year = int.Parse(match.Groups[1].Value);
            var day = int.Parse(match.Groups[2].Value);
            dictionary[new(year, day)] = t;
        }
        return dictionary;
    }

    [GeneratedRegex(@"Year(\d*)\.Day(\d*)", RegexOptions.Compiled)]
    private static partial Regex NamespaceRegex();
}