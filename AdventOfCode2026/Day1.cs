using System;

namespace AdventOfCode2026;

public static class Day1
{
    public static async Task ExecuteAsync(bool most = true)
    {
        var items = new Dictionary<int, int>();
        await using (var fileReader = File.OpenRead("input/day1"))
        using (var streamReader = new StreamReader(fileReader))
        {
            string? line;
            while((line = await streamReader.ReadLineAsync()) != null)
            {
                var id = int.Parse(line);
                if(!items.TryAdd(id, 1))
                {
                    items[id]++;
                }
            }
        }

        Console.WriteLine(OrderItems().Select(x => x.Key).Take(3).Aggregate((x,y) => x*y));

        IEnumerable<KeyValuePair<int,int>> OrderItems()
            => most
                ? items.OrderByDescending(x => x.Value)
                : items.OrderBy(x => x.Value);
    }
}
