using System.Collections.Generic;
using UnityEngine;
using ObjectConnector;

namespace Controller
{
    public class Simulator
    {
        public Vector3Int Cell { get; set; }
        public Face Facing { get; set; }
        public List<(Vector3Int, Face)> Path { get; } = new();

        public void AddStep()
        {
            Path.Add((Cell, Facing));
        }
    }
}