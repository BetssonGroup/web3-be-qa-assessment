using System.Numerics;

namespace Collatz.Core.UnitTests
{
    public class CollatzSequenceGeneratorTests
    {
        private readonly ULongCollatzSequenceGenerator _ulongGen = new();
        private readonly BigIntegerCollatzSequenceGenerator _bigGen = new();

        [Fact]
        public void ULong_Generate_Sequence_For_Starting_Value_One()
        {
            var seq = _ulongGen.Generate(1);
            Assert.Equal(new ulong[] { 1 }, seq);
        }

        [Fact]
        public void ULong_Generate_Known_Small_Sequence()
        {
            var seq = _ulongGen.Generate(6);
            Assert.Equal(new ulong[] { 6, 3, 10, 5, 16, 8, 4, 2, 1 }, seq);
        }

    }
}