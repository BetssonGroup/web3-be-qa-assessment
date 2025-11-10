using System.Collections.Generic;

namespace Collatz.Api.Internal
{
 /// <summary>
 /// Application service boundary for Collatz sequence generation based on dynamic numeric input.
 /// </summary>
 public interface ICollatzService
 {
 /// <summary>
 /// Parses and validates an input numeric string, chooses appropriate generator, and returns sequence.
 /// </summary>
 /// <param name="input">Positive integer as string.</param>
 /// <returns>Data of numbers as strings (to avoid loss for very large values).</returns>
 IReadOnlyList<string> Generate(string input);
 }
}