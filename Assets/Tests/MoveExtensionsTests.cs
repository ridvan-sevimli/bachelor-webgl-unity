using NUnit.Framework;
using Controller;

namespace Tests
{
    [TestFixture]
    public class MoveExtensionsTests
    {
        [TestCase(Move.RotateRight, "rotateRight")]
        [TestCase(Move.RotateLeft, "rotateLeft")]
        [TestCase(Move.Forward, "forward")]
        [TestCase(Move.Backward, "backward")]
        public void T008_ToStringValue_ReturnsExpectedString(Move move, string expected)
        {
            var result = move.ToStringValue();
            Assert.AreEqual(expected, result);
        }

        [Test]
        public void T008_ToStringValue_WithUnknownMove_ReturnsUnknown()
        {
            // Simulate an invalid value
            var invalidMove = (Move)(-1);
            var result = invalidMove.ToStringValue();
            Assert.AreEqual("unknown", result);
        }
    }
}
