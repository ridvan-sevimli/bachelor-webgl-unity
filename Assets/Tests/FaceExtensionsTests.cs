using NUnit.Framework;
using ObjectConnector;

namespace Tests
{
    [TestFixture]
    public class FaceExtensionsTests
    {
        [TestCase(Face.Front, "front", TestName = "T037_Front_ReturnsFront")]
        [TestCase(Face.Back, "back", TestName = "T038_Back_ReturnsBack")]
        [TestCase(Face.Left, "left", TestName = "T039_Left_ReturnsLeft")]
        [TestCase(Face.Right, "right", TestName = "T040_Right_ReturnsRight")]
        public void ToStringValue_ReturnsExpected(Face face, string expected)
        {
            Assert.AreEqual(expected, face.ToStringValue());
        }

        [Test]
        public void T041_InvalidFace_ReturnsUnknown()
        {
            var invalid = (Face)(-1); // not defined in enum
            Assert.AreEqual("unknown", invalid.ToStringValue());
        }
    }
}