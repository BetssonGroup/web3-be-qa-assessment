using System.Collections.Generic;

namespace Collatz.Core
{
 /// <summary>
 /// Defines contract for generating a Collatz sequence for a given starting value.
 /// </summary>
 /// <typeparam name="T">Numeric type.</typeparam>
 public interface ICollatzSequenceGenerator<T>
 {
 /// <summary>
 /// Generates the Collatz sequence starting from the specified value.
 /// </summary>
 /// <param name="start">Starting value (must be >0).</param>
 /// <returns>Ordered sequence from start down/up to1.</returns>
 IReadOnlyList<T> Generate(T start);
 }
}
