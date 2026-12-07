namespace AdventOfCode2026;

internal static class Day5
{
    private enum Operation
    {
        Append,
        Backspace,
        Octal,
        Multiply,
        Divide,
        Replace
    }
    private record Button(Operation Operation)
    {
        public int? Left { get; init; }
        public int? Right { get; init; }
    }
    public static async Task Execute1Async()
    {
        var buttons = await GetButtonsAsync();
        var sequences = buttons.GetSequencesWithRepetition(3);
        var resultSet = new HashSet<int>();
        foreach(var sequence in sequences)
        {
            resultSet.Add(ProcessButtons(sequence));
        }

        Console.WriteLine(resultSet.Sum());
    }

    public static async Task Execute2Async()
    {
        var buttons = (await GetButtonsAsync()).ToArray();
        var reachable = new HashSet<int> { 0 };
        var pending = new Queue<int>();
        pending.Enqueue(0);

        while (pending.TryDequeue(out var value))
        {
            foreach (var button in buttons)
            {
                var result = ApplyButton(value, button, true);
                if (reachable.Add(result))
                {
                    pending.Enqueue(result);
                }
            }
        }

        Console.WriteLine(reachable.Sum());
    }

    private static async Task<IEnumerable<Button>> GetButtonsAsync()
        => (await File.ReadAllTextAsync("input/day5")).Split(' ').Select(ParseButton);

    private static Button ParseButton(string button)
    {
        button = button.Trim('[', ']');
        switch (button[0])
        {
            case 'b':
                return new(Operation.Backspace);
            case 'o':
                return new(Operation.Octal);
            case '*':
                return new(Operation.Multiply){ Right = int.Parse(button[1..]) };
            case '/':
                return new(Operation.Divide){ Right = int.Parse(button[1..]) };
            default:
                if (button.Contains("->"))
                {
                    var operands = button.Split("->");
                    return new(Operation.Replace)
                    { 
                        Left = int.Parse(operands[0]),
                        Right = int.Parse(operands[1]),
                    };
                }
                else
                {
                    return new(Operation.Append)
                    {
                        Left = int.Parse(button),
                    };
                }
        }
    }
    private static int ProcessButtons(IEnumerable<Button> buttons, bool enforceMaxLength = false)
    {
        var result = 0;
        foreach(var button in buttons)
        {
            result = ApplyButton(result, button, enforceMaxLength);
        }
        return result;
    }

    private static int ApplyButton(int result, Button button, bool enforceMaxLength = false)
    {
        var candidate = result;
        switch (button.Operation)
        {
            case Operation.Append:
                candidate = int.Parse($"{result}{button.Left}");
                break;
            case Operation.Backspace:
                var resultString = result.ToString();
                candidate = resultString.Length == 1 ? 0 : int.Parse(resultString[..^1]);
                break;
            case Operation.Octal:
                candidate = int.Parse(Convert.ToString(result, 8));
                break;
            case Operation.Divide:
                candidate /= button.Right!.Value;
                break;
            case Operation.Multiply:
                candidate *= button.Right!.Value;
                break;
            case Operation.Replace:
                candidate = int.Parse(result.ToString().Replace(button.Left.ToString()![0], button.Right.ToString()![0]));
                break;
        }

        return !enforceMaxLength || candidate.ToString().Length <= 4 ? candidate : result;
    }
}

public static class EnumerableExtensions
{
    public static IEnumerable<IEnumerable<T>> GetSequencesWithRepetition<T>(this IEnumerable<T> list, int length)
    {
        ArgumentNullException.ThrowIfNull(list);
        ArgumentOutOfRangeException.ThrowIfNegative(length);

        var items = list.ToArray();
        var sequence = new T[length];

        foreach (var result in Generate(0))
        {
            yield return result;
        }

        IEnumerable<IEnumerable<T>> Generate(int position)
        {
            if (position == length)
            {
                yield return sequence.ToArray();
                yield break;
            }

            for (var i = 0; i < items.Length; i++)
            {
                sequence[position] = items[i];
                foreach (var result in Generate(position + 1))
                {
                    yield return result;
                }
            }
        }
    }
}
