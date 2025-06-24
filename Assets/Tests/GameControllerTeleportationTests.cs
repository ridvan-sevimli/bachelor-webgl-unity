using NUnit.Framework;
using UnityEngine;
using UnityEngine.Tilemaps;
using Controller;
using ObjectConnector;
using System.Collections.Generic;
using Manager;


public class TestGameLogicManager : GameLogicManager
{
    protected void Awake() {} // prevent scene logic
}

public class GameControllerTeleportationTests
{
    private GameController controller;
    private Tilemap tilemap;
    private GameObject avatarGO;
    private Transform avatar;
    
    [SetUp]
    public void Setup()
    {
        // 1. Create the fake GameLogicManager GameObject
        var glmGO = new GameObject("GameLogicManager");
        glmGO.AddComponent<TestGameLogicManager>(); // Avoids Awake logic

        // 2. Use reflection to set the private static Instance
        var instanceProperty = typeof(GameLogicManager)
            .GetProperty("Instance", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);

        if (instanceProperty == null)
            throw new System.Exception("Could not find 'Instance' property on GameLogicManager.");

        instanceProperty.SetValue(null, glmGO.GetComponent<GameLogicManager>());

        // 3. Create GameController and dependencies
        var controllerGO = new GameObject("GameController");
        controller = controllerGO.AddComponent<GameController>();

        var tilemapGO = new GameObject("Tilemap");
        tilemap = tilemapGO.AddComponent<Tilemap>();

        avatarGO = new GameObject("Avatar");
        avatarGO.AddComponent<SpriteRenderer>();
        avatarGO.AddComponent<ObjectConnector.Avatar>(); // Avatar script with RegisterAvatar
        avatar = avatarGO.transform;

        // 4. Initialize controller
        controller.Initialize(avatar, tilemap, new HashSet<Vector3Int>());
    }

    [Test]
    public void T002_TeleportAvatar_SetsPositionAndFacing()
    {
        // Arrange
        Vector3Int targetCell = new Vector3Int(3, 5, 0);

        // Act
        controller.TeleportAvatar(targetCell);

        // Assert
        Vector3 worldPos = tilemap.GetCellCenterWorld(targetCell);
        Assert.AreEqual(worldPos, avatar.position);                   // Position set
        Assert.AreEqual(Face.Front, controller.CurrentFacing);        // Facing reset
    }
}