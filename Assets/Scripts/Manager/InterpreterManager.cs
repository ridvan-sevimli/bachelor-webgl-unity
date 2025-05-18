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
        private Robo robo;

        public InterpreterManager()
        {
            UserData.RegisterAssembly();
        }

        public void InitializeLua()
        {
            _scriptEngine = new Script();

            robo = ScriptableObject.CreateInstance<Robo>();

            _scriptEngine.Globals.Set(GameConfig.Lua.Globals.Robo, UserData.Create(robo));

            _scriptEngine.Globals["nachVorne"] = (System.Action)(() => robo.nachVorne());
            _scriptEngine.Globals["nachHinten"] = (System.Action)(() => robo.nachHinten());
            _scriptEngine.Globals["imUhrzeigersinnDrehen"] = (System.Action)(() => robo.imUhrzeigersinnDrehen());
            _scriptEngine.Globals["gegenUhrzeigersinnDrehen"] = (System.Action)(() => robo.gegenUhrzeigersinnDrehen());
            _scriptEngine.Globals["canMoveForward"] = (System.Func<bool>)(() => robo.canMoveForward());
        }

        public void ExecuteCode(string code)
        {
            _scriptEngine.DoString(code);
            robo.ExecuteQueue(); // ✅ this line makes Robo actually move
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
    

