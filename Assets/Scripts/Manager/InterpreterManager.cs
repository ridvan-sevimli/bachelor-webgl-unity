using UnityEngine;
using MoonSharp.Interpreter;
using Player;
#if UNITY_EDITOR
using MoonSharp.Interpreter.Serialization; // needed for DUMP
#endif

namespace Manager
{
    public class InterpreterManager : IInterpreter
    {
        private Script _scriptEngine;

        public InterpreterManager()
        {
            // You could defer this if needed
            UserData.RegisterAssembly();
        }

        public void InitializeLua()
        {
            _scriptEngine = new Script();
            _scriptEngine.Globals.Set("Robot", UserData.Create(ScriptableObject.CreateInstance(typeof(Robot)))); //TODO: Robot should not be a string
        }

        public void ExecuteCode(string code)
        {
            _scriptEngine.DoString(code);
        }

        #if UNITY_EDITOR
            public void CreateLuaMethodSignatures()
            {
                Table dump = UserData.GetDescriptionOfRegisteredTypes(true);
                var outpath = Application.dataPath + "/Scripts/Hardwire/LuaMethodSignatures.lua"; //TODO: should be in a config class or something
                System.IO.File.WriteAllText(outpath, dump.Serialize());
            }
        #endif
    }
}
    

