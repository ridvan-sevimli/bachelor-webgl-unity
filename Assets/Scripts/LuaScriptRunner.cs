using MoonSharp.Interpreter;
using MoonSharp.Interpreter.Interop;

public class LuaScriptRunner
{
    private Script luaScript;

    public LuaScriptRunner(LuaCommandManager commandManager)
    {
        luaScript = new Script();

        luaScript.Globals["hoch"] = (System.Action)(() =>
        {
            commandManager.Up();
        });

        luaScript.Globals["runter"] = (System.Action)(() =>
        {
            commandManager.Down();
        });

        luaScript.Globals["links"] = (System.Action)(() =>
        {
            commandManager.Left();
        });

        luaScript.Globals["rechts"] = (System.Action)(() =>
        {
            commandManager.Right();
        });

        luaScript.Globals["scan"] = (System.Action)(() =>
        {
            UnityEngine.Debug.Log(commandManager.Scan());
        });
    }

    public void RunScript(string luaCode)
    {
        //luaScript.DoString(luaCode);
    }
}
