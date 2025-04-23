using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace Manager
{
    public class MovementQueueManager : MonoBehaviour
    {
        private readonly Queue<Action> _moveQueue = new();
        private bool _isProcessing;

        public void Enqueue(Action action)
        {
            _moveQueue.Enqueue(action);
            if (!_isProcessing)
                StartCoroutine(ProcessQueue());
        }

        private IEnumerator ProcessQueue()
        {
            _isProcessing = true;

            while (_moveQueue.Count > 0) //TODO: Magic number change to field
            {
                var move = _moveQueue.Dequeue();
                move.Invoke();

                // Wait for a bit before next command
                yield return new WaitForSeconds(1.0f); // TODO: Magic float should be in a config class or something
            }

            _isProcessing = false;
        }
    }
}