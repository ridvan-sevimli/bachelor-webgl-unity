using Controller;
using UnityEngine;
using Manager;
using MoonSharp.Interpreter;

namespace Player
{
    [MoonSharpUserData]
    public class Robot : ScriptableObject
    {
        private MovementQueueManager Queue => GameLogicManager.Instance.MovementQueue;

        public void hoch() => Queue.Enqueue(() => GameLogicManager.Instance.MoveAvatar(Move.Up));
        public void runter() => Queue.Enqueue(() => GameLogicManager.Instance.MoveAvatar(Move.Down));
        public void links() => Queue.Enqueue(() => GameLogicManager.Instance.MoveAvatar(Move.Left));
        public void rechts() => Queue.Enqueue(() => GameLogicManager.Instance.MoveAvatar(Move.Right));
        public void rechtsDrehen() => Queue.Enqueue(() => GameLogicManager.Instance.MoveAvatar(Move.RotateRight));
        public void linksDrehen() => Queue.Enqueue(() => GameLogicManager.Instance.MoveAvatar(Move.RotateLeft));
        public void nachVorneBewegen() => Queue.Enqueue(() => GameLogicManager.Instance.MoveAvatar(Move.Forward));
        public void nachHintenBewegen() => Queue.Enqueue(() => GameLogicManager.Instance.MoveAvatar(Move.Backward));
    }
}