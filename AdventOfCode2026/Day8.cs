using System;

namespace AdventOfCode2026;

internal static class Day8
{
    private const string _seed = "hrcqnwdf";
    private const int _start = 1454;
    private const int _length = 16;
    private const long _actualStart = 100_000_000_000_000 + _start;

    public static void Execute1()
    {
        var neededLength = _start + _length;
        var n = -1;
        var crypt = _seed;
        while (crypt.Length < neededLength)
        {
            n++;
            var c = n+n+1;
            var reverse = string.Join(string.Empty, crypt[n..c].Reverse());
            crypt = $"{crypt}{reverse}";
        }
        var start = _start-1;
        var end = _start+_length-1;
        Console.WriteLine(crypt[start..end]);
    }
    public static void Execute2()
    {
        char CharacterAt(long index)
        {
            while (index >= _seed.Length)
            {
                long StartOfAppend(long step)
                    => _seed.Length + step * (step + 1) / 2;

                var low = 0L;
                var high = 1L;
                while (StartOfAppend(high) <= index)
                {
                    high *= 2;
                }

                while (high - low > 1)
                {
                    var middle = low + (high - low) / 2;
                    if (StartOfAppend(middle) <= index)
                    {
                        low = middle;
                    }
                    else
                    {
                        high = middle;
                    }
                }

                var positionInAppend = index - StartOfAppend(low);
                index = 2 * low - positionInAppend;
            }

            return _seed[(int)index];
        }

        var result = new char[_length];
        var firstIndex = _actualStart - 1;
        for (var i = 0; i < result.Length; i++)
        {
            result[i] = CharacterAt(firstIndex + i);
        }

        Console.WriteLine(new string(result));
    }
}
