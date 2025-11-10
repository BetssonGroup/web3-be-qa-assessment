using System.Globalization;
using System.Numerics;
using Collatz.Core.Contracts;

namespace Collatz.Api.Internal;

internal sealed class CollatzService(
    ICollatzSequenceGenerator<ulong> ulongGen,
    ICollatzSequenceGenerator<BigInteger> bigGen)
    : ICollatzService
{
    public IReadOnlyList<string> Generate(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) throw new ArgumentException("Value must be provided", nameof(input));
        var trimmed = input.Trim();
        if (!IsAllDigits(trimmed)) throw new ArgumentException("Value must be a positive integer", nameof(input));
        // Strip leading zeros
        trimmed = trimmed.TrimStart('0');
        switch (trimmed.Length)
        {
            case 0:
                throw new ArgumentOutOfRangeException("Value must be greater than zero", nameof(input));
            // Decide between ulong and BigInteger
            case < 20 when ulong.TryParse(trimmed, NumberStyles.None, CultureInfo.InvariantCulture, out var ul):
            {
                var seq = ulongGen.Generate(ul);
                return Project(seq);
            }
        }

        // Fallback to BigInteger
        if (!BigInteger.TryParse(trimmed, NumberStyles.None, CultureInfo.InvariantCulture, out var big) || big <= 0)
        {
            throw new ArgumentException("Invalid positive integer value", nameof(input));
        }
        var bigSeq = bigGen.Generate(big);
        return Project(bigSeq);
    }

    private static bool IsAllDigits(string s)
    {
        foreach (var c in s)
        {
            if (c is < '0' or > '9') return false;
        }
        return true;
    }

    private static IReadOnlyList<string> Project<T>(IEnumerable<T> items)
    {
        return items.Select(i => i!.ToString()!).ToList();
    }
}