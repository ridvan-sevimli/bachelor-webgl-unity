using NUnit.Framework;
using UnityEngine;
using UnityEngine.Tilemaps;
using Controller;
using ObjectConnector;
using System.Collections.Generic;
using Manager;

[TestFixture]
public class GameControllerFrontBlockTests
{
    private GameController controller;
    private Tilemap tilemap;
    private Transform avatar;

    [SetUp]
    public void Setup()
    {
        // Setup dummy GameLogicManager (Instance needed for Avatar)
        var glmGO = new GameObject("GameLogicManager");
        glmGO.AddComponent<TestGameLogicManager>();

        // Set static Instance via reflection
        var instanceProp = typeof(GameLogicManager)
            .GetProperty("Instance", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
        instanceProp?.SetValue(null, glmGO.GetComponent<GameLogicManager>());

        // Setup controller
        var controllerGO = new GameObject("GameController");
        controller = controllerGO.AddComponent<GameController>();

        var tilemapGO = new GameObject("Tilemap");
        tilemap = tilemapGO.AddComponent<Tilemap>();

        var avatarGO = new GameObject("Avatar");
        avatarGO.AddComponent<SpriteRenderer>();
        avatarGO.AddComponent<ObjectConnector.Avatar>();
        avatar = avatarGO.transform;

        var blocked = new HashSet<Vector3Int> { new Vector3Int(0, -1, 0) }; // in front when facing Front

        controller.Initialize(avatar, tilemap, blocked);
    }

    [Test]
    public void T010_IsCellInFrontBlocked_ReturnsTrue_WhenCellIsBlocked()
    {
        // Set controller facing Front (default), avatar at origin
        controller.TeleportAvatar(new Vector3Int(0, 0, 0));

        // Act
        bool result = controller.IsCellInFrontBlocked();

        // Assert
        Assert.IsTrue(result);
    }

    [Test]
    public void T010_IsCellInFrontBlocked_ReturnsFalse_WhenCellIsNotBlocked()
    {
        controller.TeleportAvatar(new Vector3Int(0, 0, 0));
        var clearBlocked = new HashSet<Vector3Int>(); // no blocked cells
        controller.Initialize(avatar, tilemap, clearBlocked);

        bool result = controller.IsCellInFrontBlocked();

        Assert.IsFalse(result);
    }
}