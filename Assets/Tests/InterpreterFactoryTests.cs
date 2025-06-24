using NUnit.Framework;
using Manager;
using System;
using Factory;

namespace Tests
{
    [TestFixture]
    public class InterpreterFactoryTests
    {
        [Test]
        public void T017_CreateInterpreter_ReturnsInterpreterManager()
        {
            IInterpreter interpreter = InterpreterFactory.CreateInterpreter(Language.Lua);

            Assert.IsNotNull(interpreter);
            Assert.IsInstanceOf<InterpreterManager>(interpreter);
        }

        [Test]
        public void T018_CreateInterpreter_CallsInitializeLua()
        {
            var interpreter = (InterpreterManager)InterpreterFactory.CreateInterpreter(Language.Lua);

            // We assume that InitializeLua must have been called if script engine is non-null
            var scriptField = typeof(InterpreterManager).GetField("_scriptEngine", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var engine = scriptField.GetValue(interpreter);

            Assert.IsNotNull(engine, "_scriptEngine was not initialized. InitializeLua() may not have been called.");
        }

        [Test]
        public void T019_CreateInterpreter_UnsupportedLanguage_Throws()
        {
            // (Language)999 is a fake language not supported
            var ex = Assert.Throws<NotImplementedException>(() =>
            {
                InterpreterFactory.CreateInterpreter((Language)999);
            });

            StringAssert.Contains("not implemented", ex.Message);
        }
    }
}