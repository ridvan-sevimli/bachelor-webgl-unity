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

            simulatedCell = controller._avatarCell;
            simulatedFacing = controller._currentFacing;
            simulatedPath.Clear();
            simulatedPath.Add((simulatedCell, simulatedFacing));
        }

        public void nachVorne()
        {
            Vector3Int next = simulatedCell + GetMoveVector(simulatedFacing);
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
            Vector3Int next = simulatedCell - GetMoveVector(simulatedFacing);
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
            simulatedFacing = RotateFacing(simulatedFacing, true);
            simulatedPath.Add((simulatedCell, simulatedFacing));
        }

        public void gegenUhrzeigersinnDrehen()
        {
            simulatedFacing = RotateFacing(simulatedFacing, false);
            simulatedPath.Add((simulatedCell, simulatedFacing));
        }

        public bool istWegFrei()
        {
            Vector3Int next = simulatedCell + GetMoveVector(simulatedFacing);
            return !IsBlocked(next);
        }

        private bool IsBlocked(Vector3Int cell)
        {
            return gameLogicManager.BlockedCells.Contains(cell);
        }

        public Vector3Int GetMoveVector(Face facing, bool forward = true)
        {
            Vector3Int vector = facing switch
            {
                Face.Front => Vector3Int.down,
                Face.Right => Vector3Int.right,
                Face.Back => Vector3Int.up,
                Face.Left => Vector3Int.left,
                _ => Vector3Int.zero
            };
            return forward ? vector : -vector;
        }
        
        public Face RotateFacing(Face current, bool clockwise)
        {
            // Define counter-clockwise rotation order: Front → Left → Back → Right
            Face[] directions = { Face.Front, Face.Left, Face.Back, Face.Right };
            int currentIndex = Array.IndexOf(directions,current);

            // To rotate right (which is counter-clockwise in your case), move forward in the array
            int newIndex = (currentIndex + (clockwise ? 1 : -1) + directions.Length) % directions.Length;
            return directions[newIndex];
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