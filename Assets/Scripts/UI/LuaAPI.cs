namespace UI
{
// ✅ LuaAPI.cs
    using UnityEngine;
    using MoonSharp.Interpreter;

    [MoonSharpUserData]
    public class LuaAPI : ScriptableObject
    {
        public void hoch() => GameLogicManager.Instance.MoveAvatarFromJS("up");
        public void runter() => GameLogicManager.Instance.MoveAvatarFromJS("down");
        public void links() => GameLogicManager.Instance.MoveAvatarFromJS("left");
        public void rechts() => GameLogicManager.Instance.MoveAvatarFromJS("right");
        public void rechtsDrehen() => GameLogicManager.Instance.MoveAvatarFromJS("rotate_right");
        public void linksDrehen() => GameLogicManager.Instance.MoveAvatarFromJS("rotate_left");
        public void nachVorneBewegen() => GameLogicManager.Instance.MoveAvatarFromJS("forward");
        public void nachHintenBewegen() => GameLogicManager.Instance.MoveAvatarFromJS("backward");
    }

}