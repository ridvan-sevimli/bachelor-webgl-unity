using ObjectConnector;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Tilemaps;
using Controller;
using System.Collections.Generic;

namespace Tests
{
public class GameControllerMovementTests
{
    private GameController controller;
    private Tilemap tilemap;
    private Transform avatar;
    private GameObject avatarGO;
    private HashSet<Vector3Int> blockedCells;

    [SetUp]
    public void Setup()
    {
        var controllerGO = new GameObject("GameController");
        controller = controllerGO.AddComponent<GameController>();

        var tilemapGO = new GameObject("Tilemap");
        tilemap = tilemapGO.AddComponent<Tilemap>();

        avatarGO = new GameObject("Avatar");
        avatar = avatarGO.transform;
        avatar.position = Vector3.zero;

        blockedCells = new HashSet<Vector3Int>();
        controller.Initialize(avatar, tilemap, blockedCells);
        controller.InitializeSimulation();
    }

    [Test]
    public void T003_MoveForward_WhenPathIsFree()
    {
        var initial = controller.GetSimulationPath()[0].Item1;
        controller.MoveAvatar(Move.Forward);
        var updated = controller.GetSimulationPath()[^1].Item1;
        Assert.AreNotEqual(initial, updated);
    }

    [Test]
    public void T004_MoveBackward_WhenPathIsFree()
    {
        var initial = controller.GetSimulationPath()[0].Item1;
        controller.MoveAvatar(Move.Backward);
        var updated = controller.GetSimulationPath()[^1].Item1;
        Assert.AreNotEqual(initial, updated);
    }

    [Test]
    public void T005_MoveForward_WhenPathIsBlocked_DoesNotMove()
    {
        Vector3Int front = controller.GetSimulationPath()[^1].Item1 + controller.GetMoveVector(Face.Front);
        blockedCells.Add(front);
        controller.MoveAvatar(Move.Forward);
        var current = controller.GetSimulationPath()[^1].Item1;
        Assert.AreNotEqual(front, current); // still in place
    }

    [Test]
    public void T006_RotateLeft_ChangesFacing()
    {
        var initial = controller.GetSimulationPath()[0].Item2;
        controller.MoveAvatar(Move.RotateLeft);
        var updated = controller.GetSimulationPath()[^1].Item2;
        Assert.AreNotEqual(initial, updated);
    }

    [Test]
    public void T007_RotateRight_ChangesFacing()
    {
        var initial = controller.GetSimulationPath()[0].Item2;
        controller.MoveAvatar(Move.RotateRight);
        var updated = controller.GetSimulationPath()[^1].Item2;
        Assert.AreNotEqual(initial, updated);
    }
}
}