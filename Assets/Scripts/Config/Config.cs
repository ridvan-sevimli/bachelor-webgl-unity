using ObjectConnector;

namespace Config
{
    public static class GameConfig
    {
        public static class MovementQueue
        {
            public const float CommandDelaySeconds = 1.0f;
        }
        public static class Lua
        {
            public const string DumpPath = "/Scripts/Hardwire/LuaMethodSignatures.lua";
            public static class Globals
            {
                public const string Robot = "Robot";
            }
        }
        public static class Level
        {
            public const int DefaultStartLevel = 1;
            public const string BaseSceneName = "MaincScene";
        }

        public static class Avatar
        {
            public const Face DefaultFacing = Face.Front;
        }
    }
}