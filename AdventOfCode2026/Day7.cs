namespace AdventOfCode2026;

internal static class Day7
{
    private enum ClueKind
    {
        At,
        From,
        Between
    }

    private sealed record Clue(
        string Target,
        ClueKind Kind,
        string? First,
        string? Second,
        int X,
        int Y);

    private static async Task CoreAsync(string target)
    {
        var clues = new List<Clue>();
        foreach (var line in await File.ReadAllLinesAsync("input/day7"))
        {
            var split = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (split[2] is "at")
            {
                var coordinates = split[3].Split(',');
                clues.Add(new Clue(
                    split[0],
                    ClueKind.At,
                    null,
                    null,
                    int.Parse(coordinates[0]),
                    int.Parse(coordinates[1])));
            }
            else if (split[2] is "between")
            {
                clues.Add(new Clue(
                    split[0],
                    ClueKind.Between,
                    split[3],
                    split[5],
                    0,
                    0));
            }
            else if (split[3] is "from")
            {
                var offset = split[2].Split(',');
                clues.Add(new Clue(
                    split[0],
                    ClueKind.From,
                    split[4],
                    null,
                    int.Parse(offset[0]),
                    int.Parse(offset[1])));
            }
            else
            {
                throw new FormatException($"Unrecognized instruction: {line}");
            }
        }

        var nodeNameSet = new HashSet<string>();
        foreach (var clue in clues)
        {
            nodeNameSet.Add(clue.Target);
            if (clue.First is not null)
            {
                nodeNameSet.Add(clue.First);
            }
            if (clue.Second is not null)
            {
                nodeNameSet.Add(clue.Second);
            }
        }
        var nodeNames = nodeNameSet.Order().ToArray();
        var nodeIndices = nodeNames
            .Select((name, index) => (name, index))
            .ToDictionary(item => item.name, item => item.index);

        var equations = new List<Dictionary<int, double>>(clues.Count);
        var xValues = new List<double>(clues.Count);
        var yValues = new List<double>(clues.Count);
        foreach (var clue in clues)
        {
            var coefficients = new Dictionary<int, double>();
            switch (clue.Kind)
            {
                case ClueKind.At:
                    AddCoefficient(coefficients, nodeIndices[clue.Target], 1);
                    xValues.Add(clue.X);
                    yValues.Add(clue.Y);
                    break;
                case ClueKind.From:
                    AddCoefficient(coefficients, nodeIndices[clue.Target], 1);
                    AddCoefficient(coefficients, nodeIndices[clue.First!], -1);
                    xValues.Add(clue.X);
                    yValues.Add(clue.Y);
                    break;
                case ClueKind.Between:
                    AddCoefficient(coefficients, nodeIndices[clue.Target], 2);
                    AddCoefficient(coefficients, nodeIndices[clue.First!], -1);
                    AddCoefficient(coefficients, nodeIndices[clue.Second!], -1);
                    xValues.Add(0);
                    yValues.Add(0);
                    break;
            }
            equations.Add(coefficients);
        }

        var (xCoordinates, yCoordinates, isUnique) = Solve(equations, xValues, yValues, nodeNames.Length);
        var targetIndex = nodeIndices[target];
        if (!isUnique[targetIndex])
        {
            throw new InvalidOperationException($"The clues do not uniquely determine {target}.");
        }

        Console.WriteLine($"{ToCoordinate(xCoordinates[targetIndex])},{ToCoordinate(yCoordinates[targetIndex])}");
    }

    private static void AddCoefficient(Dictionary<int, double> coefficients, int index, double value)
    {
        var updated = coefficients.GetValueOrDefault(index) + value;
        if (updated == 0)
        {
            coefficients.Remove(index);
        }
        else
        {
            coefficients[index] = updated;
        }
    }

    private static (double[] X, double[] Y, bool[] IsUnique) Solve(
        List<Dictionary<int, double>> equations,
        List<double> xValues,
        List<double> yValues,
        int variableCount)
    {
        const double epsilon = 1e-10;
        var pivotColumns = new List<int>();
        var pivotRow = 0;

        for (var column = 0; column < variableCount && pivotRow < equations.Count; column++)
        {
            var bestRow = -1;
            var bestMagnitude = epsilon;
            for (var row = pivotRow; row < equations.Count; row++)
            {
                var magnitude = Math.Abs(equations[row].GetValueOrDefault(column));
                if (magnitude > bestMagnitude)
                {
                    bestMagnitude = magnitude;
                    bestRow = row;
                }
            }

            if (bestRow < 0)
            {
                continue;
            }

            (equations[pivotRow], equations[bestRow]) = (equations[bestRow], equations[pivotRow]);
            (xValues[pivotRow], xValues[bestRow]) = (xValues[bestRow], xValues[pivotRow]);
            (yValues[pivotRow], yValues[bestRow]) = (yValues[bestRow], yValues[pivotRow]);

            var pivot = equations[pivotRow];
            var pivotValue = pivot[column];
            for (var row = pivotRow + 1; row < equations.Count; row++)
            {
                var current = equations[row];
                var factor = current.GetValueOrDefault(column) / pivotValue;
                if (Math.Abs(factor) <= epsilon)
                {
                    current.Remove(column);
                    continue;
                }

                current.Remove(column);
                foreach (var (index, coefficient) in pivot)
                {
                    if (index <= column)
                    {
                        continue;
                    }

                    var updated = current.GetValueOrDefault(index) - factor * coefficient;
                    if (Math.Abs(updated) <= epsilon)
                    {
                        current.Remove(index);
                    }
                    else
                    {
                        current[index] = updated;
                    }
                }
                xValues[row] -= factor * xValues[pivotRow];
                yValues[row] -= factor * yValues[pivotRow];
            }

            pivotColumns.Add(column);
            pivotRow++;
        }

        for (var row = pivotRow; row < equations.Count; row++)
        {
            if (equations[row].Count == 0
                && (Math.Abs(xValues[row]) > epsilon || Math.Abs(yValues[row]) > epsilon))
            {
                throw new InvalidOperationException("The location clues are inconsistent.");
            }
        }

        var isPivot = new bool[variableCount];
        var isUnique = new bool[variableCount];
        foreach (var column in pivotColumns)
        {
            isPivot[column] = true;
        }

        var xSolution = new double[variableCount];
        var ySolution = new double[variableCount];
        for (var row = pivotColumns.Count - 1; row >= 0; row--)
        {
            var column = pivotColumns[row];
            var equation = equations[row];
            var unique = true;
            var x = xValues[row];
            var y = yValues[row];
            foreach (var (index, coefficient) in equation)
            {
                if (index <= column)
                {
                    continue;
                }

                x -= coefficient * xSolution[index];
                y -= coefficient * ySolution[index];
                if (!isPivot[index] || !isUnique[index])
                {
                    unique = false;
                }
            }

            var pivot = equation[column];
            xSolution[column] = x / pivot;
            ySolution[column] = y / pivot;
            isUnique[column] = unique;
        }

        return (xSolution, ySolution, isUnique);
    }

    private static int ToCoordinate(double value)
    {
        var rounded = Math.Round(value);
        if (Math.Abs(value - rounded) > 1e-6 || rounded < int.MinValue || rounded > int.MaxValue)
        {
            throw new InvalidOperationException($"A resolved coordinate is not an integer: {value}.");
        }

        return (int)rounded;
    }

    public static Task Execute1Async()
        => CoreAsync("SHOVEL");

    public static Task Execute2Async()
        => CoreAsync("X");
}
