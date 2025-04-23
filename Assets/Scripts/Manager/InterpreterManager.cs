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
        private Script scriptEngine;

        public InterpreterManager()
        {
            // You could defer this if needed
            UserData.RegisterAssembly();
        }

        public void InitializeLua()
        {
            scriptEngine = new Script();
            scriptEngine.Globals.Set("Robot", UserData.Create(ScriptableObject.CreateInstance(typeof(Robot))));
        }

        public void ExecuteCode(string code)
        {
            scriptEngine.DoString(code);
        }

        #if UNITY_EDITOR
            public void CreateLuaMethodSignatures()
            {
                Table dump = UserData.GetDescriptionOfRegisteredTypes(true);
                var outpath = Application.dataPath + "/Scripts/Hardwire/LuaMethodSignatures.lua";
                System.IO.File.WriteAllText(outpath, dump.Serialize());
            }
        #endif
    }
}
    

