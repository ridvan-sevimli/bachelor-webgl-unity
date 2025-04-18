namespace Player
{
// RobotRobot.cs
    using UnityEngine;
    using MoonSharp.Interpreter;

    [MoonSharpUserData]
    public class Robot : ScriptableObject
    {
        public void hoch() => GameLogicManager.Instance.MoveAvatar("up");
        public void runter() => GameLogicManager.Instance.MoveAvatar("down");
        public void links() => GameLogicManager.Instance.MoveAvatar("left");
        public void rechts() => GameLogicManager.Instance.MoveAvatar("right");
        public void rechtsDrehen() => GameLogicManager.Instance.MoveAvatar("rotate_right");
        public void linksDrehen() => GameLogicManager.Instance.MoveAvatar("rotate_left");
        public void nachVorneBewegen() => GameLogicManager.Instance.MoveAvatar("forward");
        public void nachHintenBewegen() => GameLogicManager.Instance.MoveAvatar("backward");
    }
}