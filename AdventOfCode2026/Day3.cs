namespace AdventOfCode2026;

internal static class Day3
{
    public static async Task Execute1Async()
    {
        var tasks = new List<Task<int>>();
        var input = await File.ReadAllLinesAsync("input/day3");
        for(var line = 0; line < input.Length; line++)
        {
            for(var pos = 0; pos < input[line].Length; pos++)
            {
                if(input[line][pos] == '#')
                {
                    tasks.Add(FindSquaresAsync(line, pos));
                }
            }
        }
        var result = (await Task.WhenAll(tasks)).Sum();
        Console.WriteLine(result);

        Task<int> FindSquaresAsync(int line, int pos)
        {
            var count = 0;
            for(var x = pos+1; x < input[line].Length; x++)
            {
                if(input[line][x] != '#')
                {
                    continue;
                }

                var distance = x - pos;
                if(line + distance >= input.Length)
                {
                    continue;
                }
                var compareLine = input[line + distance];
                if(compareLine[pos] != '#')
                {
                    continue;
                }
                if(compareLine[x] != '#')
                {
                    continue;
                }
                count++;
            }
            return Task.FromResult(count);
        }
    }

    public static async Task Execute2Async()
    {
        var input = await File.ReadAllLinesAsync("input/day3");
        var treePositions = input
            .Select((x, i) => new LinePosition(x, i))
            .SelectMany((x, i) => 
                x.Line.Select((y, j) => new CharPosition(y, new Position(j, i))))
            .Where(x => x.Char == '#')
            .Select(x => x.Position)
            .ToArray();
        var tasks = new List<Task<int>>();
        for (var i = 0; i < treePositions.Length; i++)
        {
            tasks.Add(CountSquaresFromA(i));
        }

        var total = (await Task.WhenAll(tasks)).Sum();

        Console.WriteLine(total / 2);
        

        Task<int> CountSquaresFromA(int aIndex)
        {
            var count = 0;
            var a = treePositions[aIndex];
            for (var i = aIndex+1; i < treePositions.Length; i++)
            {
                var b = treePositions[i];
                (var c, var d) = InvertLine(a, b);
                if (treePositions.Contains(c) && treePositions.Contains(d))
                {
                    count++;
                }
            }

            return Task.FromResult(count);

            static (Position C, Position D) InvertLine(Position a, Position b)
            {
                var dx = b.X - a.X;
                var dy = b.Y - a.Y;
                return (
                    new(a.X - dy, a.Y + dx),
                    new(b.X - dy, b.Y + dx)
                );
            }
        }
    }
}

internal record LinePosition(string Line, int Index);
internal record struct Position(int X, int Y);
internal record CharPosition(char Char, Position Position);
