using NUnit.Framework;
using UnityEngine;
using UnityEngine.Tilemaps;
using Controller;
using System.Collections.Generic;

namespace Tests
{
    public class GameControllerInitializationTests
    {
        [Test]
        public void T001_Initialize_SetsInternalReferencesCorrectly()
        {
            // Arrange
            var controllerGO = new GameObject("GameController");
            var controller = controllerGO.AddComponent<GameController>();

            var tilemapGO = new GameObject("Tilemap");
            var tilemap = tilemapGO.AddComponent<Tilemap>();

            var avatarGO = new GameObject("Avatar");
            var avatar = avatarGO.transform;

            var blocked = new HashSet<Vector3Int> { new Vector3Int(1, 2, 0) };

            // Act
            controller.Initialize(avatar, tilemap, blocked);

            // Assert (via public accessors or reflection)
            Assert.AreEqual(tilemap.WorldToCell(avatar.position), controller.AvatarCell);
        }
        
    }
}