using NUnit.Framework;
using UnityEngine;
using ObjectConnector;
using Manager;

namespace Tests
{
    [TestFixture]
    public class SystemLayerTests
    {
        private GameObject glmGO;
        private GameObject systemLayerGO;

        [SetUp]
        public void Setup()
        {
            // Fake GameLogicManager singleton
            glmGO = new GameObject("GLM");
            glmGO.AddComponent<MockGameLogicManager>();

            // SystemLayer GameObject
            systemLayerGO = new GameObject("SystemLayer");
        }

        [TearDown]
        public void Teardown()
        {
            Object.DestroyImmediate(glmGO);
            Object.DestroyImmediate(systemLayerGO);
            GameLogicManagerTestHelpers.ClearSingleton(); // Reset singleton for clean state
        }

        [Test]
        public void T042_RegistersWithGameLogicManager()
        {
            systemLayerGO.AddComponent<UnityEngine.Tilemaps.Tilemap>(); // required component
            systemLayerGO.AddComponent<UnityEngine.Tilemaps.TilemapRenderer>();

            systemLayerGO.AddComponent<SystemLayer>(); // Awake gets called immediately
            var glm = GameLogicManager.Instance;

            var tilemapField = typeof(GameLogicManager).GetField("_tilemap", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var registered = tilemapField?.GetValue(glm);
            Assert.IsNotNull(registered);
        }

        [Test]
        public void T043_MakeInvisible_DisablesRenderers()
        {
            // Add required components
            systemLayerGO.AddComponent<UnityEngine.Tilemaps.Tilemap>();
            systemLayerGO.AddComponent<UnityEngine.Tilemaps.TilemapRenderer>();

            // Add a child with a renderer
            var child = GameObject.CreatePrimitive(PrimitiveType.Cube);
            child.transform.SetParent(systemLayerGO.transform);

            systemLayerGO.AddComponent<SystemLayer>();

            foreach (var r in systemLayerGO.GetComponentsInChildren<Renderer>())
            {
                Assert.IsFalse(r.enabled);
            }
        }

        [Test]
        public void T044_MakeInvisible_WithNoRenderer_DoesNotThrow()
        {
            systemLayerGO.AddComponent<UnityEngine.Tilemaps.Tilemap>(); 
            systemLayerGO.AddComponent<UnityEngine.Tilemaps.TilemapRenderer>();

            Assert.DoesNotThrow(() =>
            {
                systemLayerGO.AddComponent<SystemLayer>();
            });
        }
    }
    
    public class MockGameLogicManager : GameLogicManager
    {
        protected void Awake()
        {
            typeof(GameLogicManager)
                .GetProperty("Instance", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public)
                ?.SetValue(null, this);
        }
    }

    public static class GameLogicManagerTestHelpers
    {
        public static void ClearSingleton()
        {
            var prop = typeof(GameLogicManager).GetProperty("Instance", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public);
            prop?.SetValue(null, null);
        }
    }
}