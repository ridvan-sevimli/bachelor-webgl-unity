using NUnit.Framework;
using UnityEngine;
using Controller;
using System.Collections.Generic;
using ObjectConnector;

namespace Tests
{
    public class SimulatorTests
    {
        [Test]
        public void T009_AddStep_AppendsCurrentCellAndFacingToPath()
        {
            // Arrange
            var simulator = new Simulator
            {
                Cell = new Vector3Int(1, 2, 0),
                Facing = Face.Right
            };

            // Act
            simulator.AddStep();

            // Assert
            Assert.AreEqual(1, simulator.Path.Count);
            Assert.AreEqual((new Vector3Int(1, 2, 0), Face.Right), simulator.Path[0]);
        }

        [Test]
        public void T009_AddMultipleSteps_TracksCorrectHistory()
        {
            // Arrange
            var simulator = new Simulator();

            simulator.Cell = new Vector3Int(0, 0, 0);
            simulator.Facing = Face.Front;
            simulator.AddStep();

            simulator.Cell = new Vector3Int(1, 0, 0);
            simulator.Facing = Face.Left;
            simulator.AddStep();

            // Act & Assert
            var expected = new List<(Vector3Int, Face)>
            {
                (new Vector3Int(0, 0, 0), Face.Front),
                (new Vector3Int(1, 0, 0), Face.Left)
            };

            CollectionAssert.AreEqual(expected, simulator.Path);
        }
    }
}