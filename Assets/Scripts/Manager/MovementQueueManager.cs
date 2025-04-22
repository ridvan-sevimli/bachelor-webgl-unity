namespace Manager
{
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;
    using System;

    public class MovementQueueManager : MonoBehaviour
    {
        private Queue<Action> moveQueue = new();
        private bool isProcessing = false;

        public void Enqueue(Action action)
        {
            moveQueue.Enqueue(action);
            if (!isProcessing)
                StartCoroutine(ProcessQueue());
        }

        private IEnumerator ProcessQueue()
        {
            isProcessing = true;

            while (moveQueue.Count > 0)
            {
                var move = moveQueue.Dequeue();
                move.Invoke();

                // Wait for a bit before next command
                yield return new WaitForSeconds(1.0f);
            }

            isProcessing = false;
        }
    }
}