using System.Collections.Generic;
using Controller;
using UnityEngine;
using Manager;
using MoonSharp.Interpreter;
using System;
using ObjectConnector;

namespace Player
{
    [MoonSharpUserData]
    public class Robo : ScriptableObject
    {
        private GameLogicManager gameLogicManager => GameLogicManager.Instance;
        private GameController controller => gameLogicManager.GameController;

        private Vector3Int simulatedCell;
        private Face simulatedFacing;
        private List<(Vector3Int, Face)> simulatedPath = new();

        public void InitializeSimulation()
        {
            if (controller == null)
            {
                Debug.LogError("GameController not available during simulation init.");
                return;
            }

            simulatedCell = controller.AvatarCell;
            simulatedFacing = controller.CurrentFacing;
            simulatedPath.Clear();
            simulatedPath.Add((simulatedCell, simulatedFacing));
        }

        public void nachVorne()
        {
            Vector3Int next = simulatedCell + controller.GetMoveVector(simulatedFacing);
            if (!IsBlocked(next))
            {
                simulatedCell = next;
                simulatedPath.Add((simulatedCell, simulatedFacing));
            }
            else
            {
                Debug.Log("Blocked: Cannot move forward.");
            }
        }

        public void nachHinten()
        {
            Vector3Int next = simulatedCell - controller.GetMoveVector(simulatedFacing);
            if (!IsBlocked(next))
            {
                simulatedCell = next;
                simulatedPath.Add((simulatedCell, simulatedFacing));
            }
            else
            {
                Debug.Log("Blocked: Cannot move backward.");
            }
        }

        public void imUhrzeigersinnDrehen()
        {
            simulatedFacing = controller.RotateFacing(simulatedFacing, true);
            simulatedPath.Add((simulatedCell, simulatedFacing));
        }

        public void gegenUhrzeigersinnDrehen()
        {
            simulatedFacing = controller.RotateFacing(simulatedFacing, false);
            simulatedPath.Add((simulatedCell, simulatedFacing));
        }

        public bool istWegFrei()
        {
            Vector3Int next = simulatedCell + controller.GetMoveVector(simulatedFacing);
            return !IsBlocked(next);
        }

        private bool IsBlocked(Vector3Int cell)
        {
            return gameLogicManager.BlockedCells.Contains(cell);
        }
        
        public List<(Vector3Int, Face)> GetSimulatedPath()
        {
            return simulatedPath;
        }

        public void PlaySimulatedPath()
        {
            gameLogicManager.StartCoroutine(PlaySimulation());
        }

        private System.Collections.IEnumerator PlaySimulation()
        {
            foreach (var (cell, face) in simulatedPath)
            {
                controller.TeleportAvatar(cell);
                controller.SetAvatarFacing(face);
                yield return new WaitForSeconds(0.5f);
            }
        }
    }
}