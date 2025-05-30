using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Config;

namespace Manager
{
    public class MovementQueueManager : MonoBehaviour
    {
        private bool _isProcessing;
        private const int QueueNotEmptyThreshold = 0;
        private readonly Queue<Action> _moveQueue = new();
        

        public void Enqueue(Action action)
        {
            _moveQueue.Enqueue(action);
            if (!_isProcessing)
                StartCoroutine(ProcessQueue());
        }

        public void ResetQueue()
        {
            StopAllCoroutines();
            _moveQueue.Clear();
            _isProcessing = false;
        }

        private IEnumerator ProcessQueue()
        {
            _isProcessing = true;

            while (_moveQueue.Count > QueueNotEmptyThreshold) 
            {
                var move = _moveQueue.Dequeue();
                move.Invoke();
                
                yield return new WaitForSeconds(GameConfig.MovementQueue.CommandDelaySeconds);
            }

            _isProcessing = false;
        }
    }
}