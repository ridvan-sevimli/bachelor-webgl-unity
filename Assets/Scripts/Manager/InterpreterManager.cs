using Config;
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
            UserData.RegisterAssembly();
        }

        public void InitializeLua()
        {
            _scriptEngine = new Script();
            _scriptEngine.Globals.Set(GameConfig.Lua.Globals.Robo, UserData.Create(ScriptableObject.CreateInstance(typeof(Robo))));
        }

        public void ExecuteCode(string code)
        {
            _scriptEngine.DoString(code);
        }

        #if UNITY_EDITOR
            public void CreateLuaMethodSignatures()
            {
                Table dump = UserData.GetDescriptionOfRegisteredTypes(true);
                var outpath = Application.dataPath + GameConfig.Lua.DumpPath; 
                System.IO.File.WriteAllText(outpath, dump.Serialize());
            }
        #endif
    }
}
    

