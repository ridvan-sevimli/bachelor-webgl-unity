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


        
        public void InitializeSimulation()
        {
            controller.InitializeSimulation();
        }
        
        public void nachVorne() =>  controller.MoveAvatar(Move.Forward);
        public void nachHinten() => controller.MoveAvatar(Move.Backward);
        public void imUhrzeigersinnDrehen() => controller.MoveAvatar(Move.RotateLeft);
        public void gegenUhrzeigersinnDrehen() => controller.MoveAvatar(Move.RotateRight);
        public bool istWegFrei()  => controller.istWegFrei();
        
        public List<(Vector3Int, Face)> GetSimulatedPath() => controller.GetSimulationPath();

        public void PlaySimulatedPath()
        {
            gameLogicManager.StartCoroutine(PlaySimulation(controller.GetSimulationPath()));
        }

        private System.Collections.IEnumerator PlaySimulation(List<(Vector3Int, Face)> path)
        {
            foreach (var (cell, face) in path)
            {
                controller.TeleportAvatar(cell);
                controller.SetAvatarFacing(face);
                yield return new WaitForSeconds(0.5f);
            }
        }
    }
}