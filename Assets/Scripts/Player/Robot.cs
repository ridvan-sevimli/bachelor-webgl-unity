using Controller;

namespace Player
{
    // RobotRobot.cs
    using UnityEngine;
    using MoonSharp.Interpreter;


    [MoonSharpUserData]
    public class Robot : ScriptableObject
    {
        public void hoch() => GameLogicManager.Instance.MoveAvatar(Move.Up);
        public void runter() => GameLogicManager.Instance.MoveAvatar(Move.Down);
        public void links() => GameLogicManager.Instance.MoveAvatar(Move.Left);
        public void rechts() => GameLogicManager.Instance.MoveAvatar(Move.Right);
        public void rechtsDrehen() => GameLogicManager.Instance.MoveAvatar(Move.RotateRight);
        public void linksDrehen() => GameLogicManager.Instance.MoveAvatar(Move.RotateLeft);
        public void nachVorneBewegen() => GameLogicManager.Instance.MoveAvatar(Move.Forward);
        public void nachHintenBewegen() => GameLogicManager.Instance.MoveAvatar(Move.Backward);
    }
}