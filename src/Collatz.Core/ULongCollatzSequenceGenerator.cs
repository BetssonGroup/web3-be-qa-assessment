using Collatz.Core.Contracts;

namespace Collatz.Core;

/// <summary>
/// Collatz sequence generator for <see cref="ulong"/> values.
/// </summary>
public sealed class ULongCollatzSequenceGenerator : ICollatzSequenceGenerator<ulong>
{
    public IReadOnlyList<ulong> Generate(ulong start)
    {
        if (start == 0) throw new ArgumentOutOfRangeException(nameof(start), "Start must be > 0.");
        var sequence = new List<ulong> { start };
        var current = start;
        while (current !=1)
        {
            // If even divide by two.   
            if ((current & 1) == 0)
            {
                current >>= 1;
            }
            else // If odd multiply by 3 and add 1.
            {
                checked
                {
                    current = 3 * current +1;
                }
            }
            sequence.Add(current);
        }      
        return sequence;
    }
}