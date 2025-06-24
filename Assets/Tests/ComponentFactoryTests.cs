using NUnit.Framework;
using UnityEngine;
using UnityEngine.Tilemaps;
using Controller;
using Factory;
using Manager;
using System.Collections.Generic;
using System.Reflection;

namespace Tests
{

        [TestFixture]
        public class ComponentFactoryTests
        {
            private GameObject avatarGO;
            private Transform avatar;
            private Tilemap tilemap;

            private GameLogicManager CreateMockContext()
            {
                var contextGO = new GameObject("Context");
                var context = contextGO.AddComponent<GameLogicManager>();

                // Avatar
                avatarGO = new GameObject("Avatar");
                avatarGO.AddComponent<SpriteRenderer>();
                avatar = avatarGO.transform;
                avatar.position = new Vector3(2, 3, 0); // ensure non-zero position

                // Grid and Tilemap
                var gridGO = new GameObject("Grid");
                var grid = gridGO.AddComponent<Grid>();

                var tilemapGO = new GameObject("Tilemap");
                tilemap = tilemapGO.AddComponent<Tilemap>();
                tilemapGO.transform.SetParent(gridGO.transform);

                // System layer mock
                var systemLayer = new GameObject("SystemLayer");

                // Inject fields using reflection
                var type = typeof(GameLogicManager);
                type.GetField("_avatar", BindingFlags.NonPublic | BindingFlags.Instance)
                    ?.SetValue(context, avatar);
                type.GetField("_tilemap", BindingFlags.NonPublic | BindingFlags.Instance)
                    ?.SetValue(context, tilemap);
                type.GetField("_systemLayer", BindingFlags.NonPublic | BindingFlags.Instance)
                    ?.SetValue(context, systemLayer);
                type.GetField("BlockedCells", BindingFlags.Public | BindingFlags.Instance)
                    ?.SetValue(context, new HashSet<Vector3Int>());

                return context;
            }

            [Test]
            public void T011_Ensure_ReturnsAlreadySetComponent()
            {
                var go = new GameObject("Holder");
                var original = go.AddComponent<GameController>();
                GameController reference = original;

                var result = ComponentFactory.Ensure(ref reference);

                Assert.AreSame(original, result);
            }

            [Test]
            public void T012_Ensure_FindsExistingComponentInScene()
            {
                var go = new GameObject("SceneObj");
                var existing = go.AddComponent<GameController>();
                GameController reference = null;

                var result = ComponentFactory.Ensure(ref reference);

                Assert.AreSame(existing, result);
            }

            [Test]
            public void T013_Ensure_SkipsInitialize_WhenContextIsNull()
            {
                GameController reference = null;

                var result = ComponentFactory.Ensure(ref reference, ComponentType.GameController, null);

                Assert.IsNotNull(result);
                Assert.AreEqual(Vector3Int.zero, result.AvatarCell);
            }
        }
    }
