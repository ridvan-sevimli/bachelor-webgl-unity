using Controller;
using UnityEngine;
using Manager;
using MoonSharp.Interpreter;

namespace Player
{
    [MoonSharpUserData]
    public class Robo : ScriptableObject
    {
        GameLogicManager gameLogicManager = GameLogicManager.Instance;

        private MovementQueueManager Queue => gameLogicManager.MovementQueue;

        // public void hoch() => Queue.Enqueue(() => gameLogicManager.MoveAvatar(Move.Up));
        // public void runter() => Queue.Enqueue(() => gameLogicManager.MoveAvatar(Move.Down));
        // public void links() => Queue.Enqueue(() => gameLogicManager.MoveAvatar(Move.Left));
        // public void rechts() => Queue.Enqueue(() => gameLogicManager.MoveAvatar(Move.Right));

        public void imUhrzeigersinnDrehen() => Queue.Enqueue(() => gameLogicManager.MoveAvatar(Move.RotateRight));
        public void gegenUhrzeigersinnDrehen() => Queue.Enqueue(() => gameLogicManager.MoveAvatar(Move.RotateLeft));
        public void nachVorne() => Queue.Enqueue(() => gameLogicManager.MoveAvatar(Move.Forward));
        public void nachHinten() => Queue.Enqueue(() => gameLogicManager.MoveAvatar(Move.Backward));
        public void istWegFrei() => Queue.Enqueue(() => gameLogicManager.ScanFront());
    }
}