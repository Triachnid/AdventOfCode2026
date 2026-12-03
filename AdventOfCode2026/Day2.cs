namespace AdventOfCode2026;

internal static class Day2
{
    public static async Task ExecuteAsync()
    {
        var input = await File.ReadAllTextAsync("input/day2");
        await CoreAsync(input);   
    }

    public static async Task Execute2Async()
    {
        var input = await File.ReadAllTextAsync("input/day2");
        var ranks = input.Trim().Select(x => Enum.Parse<ColorRank>([x])).OrderBy(x => x);
        await CoreAsync(string.Join(string.Empty, ranks.Select(x => x.ToString())));
    }

    public static async Task CoreAsync(string input)
    {
        Console.WriteLine(input);
        var currentPosition = ColorPath.r;
        var distance = 0;
        foreach(var c in input)
        {
            if (!Enum.TryParse<ColorPath>([c], out var instruction))
            {
                break;
            }
            if(instruction == currentPosition)
            {
                distance += 6;
            }
            else if(instruction > currentPosition)
            {
                distance += (int)instruction - (int)currentPosition;
            }
            else
            {
                distance += 6 - ((int)currentPosition - (int)instruction);
            }
            currentPosition = instruction;
        }
        Console.WriteLine(distance);
    }
}

internal enum ColorPath
{
    r,
    o,
    y,
    g,
    b,
    v,
}

internal enum ColorRank
{
    r,
    v,
    b,
    g,
    y,
    o,
}
