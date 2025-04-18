using UnityEngine;
using MoonSharp.Interpreter;
using Player;
#if UNITY_EDITOR
using MoonSharp.Interpreter.Serialization; // needed for DUMP
#endif

namespace Manager
{
    public class InterpreterManager
    {
        private Script scriptEngine;

        public void RegisterInterpreter(string interpreter)
        {
            switch (interpreter)
            {
                case "lua":
                    InitializeLuaInterpreter();
                    break;
                default:
                    InitializeLuaInterpreter();
                    break;
            }

        }

#if UNITY_EDITOR
        public void CreateLuaMethodSignatures()
        {
            Table dump = UserData.GetDescriptionOfRegisteredTypes(true);
            var outpath = Application.dataPath + "/Scripts/Hardwire/LuaMethodSignatures.lua";
            System.IO.File.WriteAllText(outpath, dump.Serialize());
        }
#endif

        private void InitializeLuaInterpreter()
        {
            UserData.RegisterAssembly();
            scriptEngine = new Script();
            //This here is the function we need to set the type to be able to instantiate. I know, it's global, but it lets us use
            //the methods and UnityEngine functions with ease from Lua.
            scriptEngine.Globals.Set("Robot", UserData.Create(ScriptableObject.CreateInstance(typeof(Robot))));

            // make hardwire dump (otherwise stuff get stripped on build)
            // then call moonsharp to generate c# class https://www.moonsharp.org/hardwire.html
        }

        public void ExecuteCode(string code)
        {
            scriptEngine.DoString(code);
        }
    }
}
