using Collatz.Core.Contracts;
using System.Numerics;

namespace Collatz.Core;

/// <summary>
/// Collatz sequence generator for <see cref="BigInteger"/> values.
/// </summary>
public sealed class BigIntegerCollatzSequenceGenerator : ICollatzSequenceGenerator<BigInteger>
{
    public IReadOnlyList<BigInteger> Generate(BigInteger start)
    {
        if (start <= 0) throw new ArgumentOutOfRangeException(nameof(start), "Start must be > 0.");
        var sequence = new List<BigInteger> { start };
        var current = start;
        while (current != BigInteger.One)
        {
            if (current.IsEven)
            {
                current /=2;
            }
            else
            {
                current = 3 * current + 1;
            }
            sequence.Add(current);
        }
        return sequence;
    }
}