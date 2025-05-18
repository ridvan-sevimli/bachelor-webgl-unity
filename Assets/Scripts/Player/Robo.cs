using System.Collections.Generic;
using Controller;
using UnityEngine;
using Manager;
using MoonSharp.Interpreter;
using System.Collections;

namespace Player
{
    [MoonSharpUserData]
    public class Robo : ScriptableObject
    {
        private readonly List<Move> moveQueue = new();
        private GameLogicManager gameLogicManager => GameLogicManager.Instance;
        private GameController controller => gameLogicManager.GameController;



        public void nachVorne()
        {
            if (!controller.IsCellInFrontBlocked())
                moveQueue.Add(Move.Forward);
            else
                Debug.Log("Blocked. Skipping Forward.");
        }

        public void nachHinten()
        {
            moveQueue.Add(Move.Backward);
        }

        public void imUhrzeigersinnDrehen()
        {
            moveQueue.Add(Move.RotateRight);
        }

        public void gegenUhrzeigersinnDrehen()
        {
            moveQueue.Add(Move.RotateLeft);
        }

        public bool canMoveForward()
        {
            return !controller.IsCellInFrontBlocked();
        }

        public void ExecuteQueue()
        {
            gameLogicManager.StartCoroutine(ExecuteMoves());
        }

        private IEnumerator ExecuteMoves()
        {
            foreach (var move in moveQueue)
            {
                gameLogicManager.MoveAvatar(move);
                yield return new WaitForSeconds(1.0f); // Adjust for animation timing
            }

            moveQueue.Clear();
        }
    }
}