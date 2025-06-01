using System.Linq;
using Config;
using Manager;
using MoonSharp.Interpreter;
using NUnit.Framework;
using UnityEngine;

namespace Tests
{
    [TestFixture]
    public class InterpreterManagerTests
    {
        [SetUp]
        public void Setup()
        {
            Script.DefaultOptions.DebugPrint = Debug.Log;
        }

        [Test]
        public void T029_Constructor_RegistersAssembly()
        {
            // If UserData.RegisterAssembly() fails, interpreter throws — so just assert no exception
            Assert.DoesNotThrow(() => new InterpreterManager());
        }

    }
}