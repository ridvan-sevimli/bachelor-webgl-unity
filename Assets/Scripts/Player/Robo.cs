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
        private Simulator simulator;

        
        public void InitializeSimulation()
        {
            simulator = new Simulator
            {
                Cell = controller.AvatarCell,
                Facing = controller.CurrentFacing
            };
            simulator.AddStep();
        }
        
        public void nachVorne() =>  controller.MoveForward(simulator);
        public void nachHinten() => controller.MoveBackward(simulator);
        public void imUhrzeigersinnDrehen() => controller.imUhrzeigersinnDrehen(simulator);
        public void gegenUhrzeigersinnDrehen() => controller.gegenUhrzeigersinnDrehen(simulator);
        public bool istWegFrei()  => controller.istWegFrei(simulator);
        
        public List<(Vector3Int, Face)> GetSimulatedPath() => simulator.Path;

        public void PlaySimulatedPath()
        {
            gameLogicManager.StartCoroutine(PlaySimulation(simulator.Path));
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