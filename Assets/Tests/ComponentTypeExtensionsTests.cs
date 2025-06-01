using NUnit.Framework;
using Factory;

namespace Tests
{
    [TestFixture]
    public class ComponentTypeExtensionsTests
    {
        [Test]
        public void T014_GameController_ToStringValue_ReturnsExpected()
        {
            string result = ComponentType.GameController.ToStringValue();
            Assert.AreEqual("GameController", result);
        }

        [Test]
        public void T015_MovementQueueManager_ToStringValue_ReturnsExpected()
        {
            string result = ComponentType.MovementQueueManager.ToStringValue();
            Assert.AreEqual("MovementQueueManager", result);
        }

        [Test]
        public void T016_InvalidComponentType_ReturnsUnknown()
        {
            var invalid = (ComponentType)(-1); // not in enum
            string result = invalid.ToStringValue();
            Assert.AreEqual("unknown", result);
        }
    }
}