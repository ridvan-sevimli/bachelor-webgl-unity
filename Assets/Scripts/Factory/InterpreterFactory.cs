using Manager;

namespace Factory
{
    public static class InterpreterFactory
    {
        public static IInterpreter CreateInterpreter(Language language)
        {
            switch (language)
            {
                case Language.Lua:
                    var lua = new InterpreterManager();
                    lua.InitializeLua();
                    return lua;

                // case Language.Python:
                //     return new PythonInterpreter();

                default:
                    throw new System.NotImplementedException($"Interpreter for {language} is not implemented.");
            }
        }
    }
}