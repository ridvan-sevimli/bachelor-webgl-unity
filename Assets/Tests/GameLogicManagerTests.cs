using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Tilemaps;
using Manager;
using System.Reflection;
using Controller;
using UnityEngine.SceneManagement;
using System;

namespace Tests
{
    public class GameLogicManagerTests
    {
        private GameObject gameObject;
        private GameLogicManager manager;

        [SetUp]
        public void SetUp()
        {
            gameObject = new GameObject("GameLogicManager");
            manager = gameObject.AddComponent<MockedGameLogicManager>();
        }

        [TearDown]
        public void TearDown()
        {
            if (GameLogicManager.Instance != null)
            {
                UnityEngine.Object.DestroyImmediate(GameLogicManager.Instance.gameObject);
            }
        }

        [Test]
        public void T020_SingletonInstance_IsSetCorrectly()
        {
            Assert.AreEqual(manager, GameLogicManager.Instance);
        }

        [Test]
        public void T021_Start_CreatesInterpreter()
        {
            manager.Start();
            var field = typeof(GameLogicManager).GetField("_interpreter",
                BindingFlags.NonPublic | BindingFlags.Instance);
            var interpreter = field?.GetValue(manager);
            Assert.IsNotNull(interpreter);
        }

        [Test]
        public void T022_RegisterAvatar_SetsAvatarTransform()
        {
            var avatarGO = new GameObject("Avatar");
            manager.RegisterAvatar(avatarGO);
            Assert.AreEqual(avatarGO.transform, manager.Avatar);
        }

        [Test]
        public void T023_RegisterSystemLayer_SetsTilemapAndParses()
        {
            var tilemapGO = new GameObject("TilemapGO");
            var tilemap = tilemapGO.AddComponent<Tilemap>();
            tilemapGO.AddComponent<TilemapRenderer>();

            // Provide mock sprites
            var tex = Texture2D.whiteTexture;
            manager.collisionSprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero);
            manager.startSprite     = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero);
            manager.endSprite       = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero);

            manager.RegisterSystemLayer(tilemapGO);

            Assert.IsNotNull(manager.Tilemap);
        }

        [Test]
        public void T024_IsReady_ReturnsTrue_WhenInitialized()
        {
            var tilemapGO = new GameObject("TilemapGO");
            tilemapGO.AddComponent<Tilemap>();
            tilemapGO.AddComponent<TilemapRenderer>();
            manager.RegisterSystemLayer(tilemapGO);

            var avatarGO = new GameObject("Avatar");
            manager.RegisterAvatar(avatarGO);

            Assert.IsTrue(manager.IsReady());
        }

        // Mocked subclass skips real Awake logic to avoid scene and camera dependencies
        private class MockedGameLogicManager : GameLogicManager
        {
            protected void Awake()
            {
                var instanceField =
                    typeof(GameLogicManager).GetProperty("Instance", BindingFlags.Static | BindingFlags.Public);
                instanceField?.SetValue(null, this);
            }
        }
        
        [Test]
        public void T025_OnRun_ExecutesLuaCodeOnlyWhenReady()
        {
            var tilemap = new GameObject("Tilemap").AddComponent<Tilemap>();
            typeof(GameLogicManager).GetField("_tilemap", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.SetValue(manager, tilemap);
            typeof(GameLogicManager).GetField("_avatar", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.SetValue(manager, new GameObject("Avatar").transform);
            typeof(GameLogicManager).GetField("_systemLayer", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.SetValue(manager, new GameObject("System"));

            var executed = false;
            var mockInterpreter = new MockInterpreter(() => executed = true);
            typeof(GameLogicManager).GetField("_interpreter", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.SetValue(manager, mockInterpreter);

            manager.OnRun("move()");

            Assert.IsTrue(executed);
        }

        private class MockInterpreter : IInterpreter
        {
            private readonly Action _onExecute;
            public MockInterpreter(Action onExecute) => _onExecute = onExecute;
            public void ExecuteCode(string code) => _onExecute();
        }
    }
}