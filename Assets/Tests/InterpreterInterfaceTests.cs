using NUnit.Framework;
using Manager;

namespace Tests
{
    [TestFixture]
    public class InterpreterInterfaceTests
    {
        [Test]
        public void T026_InterfaceDefines_ExecuteCode()
        {
            // Assert method exists with correct signature
            var method = typeof(IInterpreter).GetMethod("ExecuteCode");
            Assert.NotNull(method, "ExecuteCode(string) is not defined in IInterpreter");
            Assert.AreEqual(typeof(void), method.ReturnType);
            Assert.AreEqual(1, method.GetParameters().Length);
            Assert.AreEqual(typeof(string), method.GetParameters()[0].ParameterType);
        }

        [Test]
        public void T027_InterpreterManager_ImplementsInterface()
        {
            var type = typeof(InterpreterManager);
            Assert.IsTrue(typeof(IInterpreter).IsAssignableFrom(type));
        }

        [Test]
        public void T028_InvalidInterpreter_DoesNotMatchInterface()
        {
            var fake = typeof(FakeInvalidInterpreter);
            Assert.IsFalse(typeof(IInterpreter).IsAssignableFrom(fake));
        }

        // Helper type that does not implement IInterpreter
        private class FakeInvalidInterpreter
        {
            public void RunCode(string _) {} // wrong method name
        }
    }
}