using System.Text;
using Microsoft.VisualBasic;

namespace AdventOfCode2026;

internal static class Day4
{
    private record CharGrouping(char C, int GroupId);
    public static async Task Execute1Async()
    {
        var tasks = new List<Task<int>>();
        await using (var fileReader = File.OpenRead("input/day4"))
        using (var streamReader = new StreamReader(fileReader))
        {
            string? line;
            while((line = await streamReader.ReadLineAsync()) != null)
            {
                tasks.Add(ProcessInputAsync(line));
            }
        }

        var result = (await Task.WhenAll(tasks)).Sum();
        Console.WriteLine(result);

        static Task<int> ProcessInputAsync(string input)
        {
            foreach(var k in Enumerable.Range(1, input.Length))
            {
                if(TryParseGroup(input, k, out var instructions))
                {
                    return Task.FromResult(instructions!.Length);
                }
            }

            return Task.FromException<int>(new Exception("Something went wrong"));
        }
    }

    public static async Task Execute2Async()
    {
        var input = string.Join(string.Empty, await File.ReadAllLinesAsync("input/day4"));
        foreach(var k in Enumerable.Range(1, input.Length))
        {
            // tasks.Add(ProcessGroupingAsync(k));
            if(TryParseGroup(input, k, out var instructions))
            {
                Console.WriteLine(instructions!.Length);
                break;
            }
        }
    }
    private static bool TryParseGroup(string input, int k, out string? instructions)
    {
        var instructionBuilder = new StringBuilder();
        var groups = input
            .Select((x,i) => new CharGrouping(x, i % k))
            .GroupBy(
                x => x.GroupId,
                x => x.C
            )
            .OrderBy(x => x.Key);
        foreach (var group in groups)
        {
            var charsInGroup = group.Where(x => x != '?').Distinct();
            if (charsInGroup.Count() > 1)
            {
                instructions = null;
                return false;
            }
            instructionBuilder.Append(charsInGroup.SingleOrDefault('?'));
        }
        instructions = instructionBuilder.ToString();
        return true;
    }
}
