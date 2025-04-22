using System.Collections.Generic;
using Controller;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Manager
{
    public static class ComponentFactory
    {
        public static T FindOrCreateComponent<T>(string gameObjectName) where T : Component
        {
            T existing = Object.FindFirstObjectByType<T>();
            if (existing != null)
                return existing;

            GameObject obj = new GameObject(gameObjectName);
            return obj.AddComponent<T>();
        }

        public static GameController FindOrCreateGameController(GameController existing, System.Func<bool> isReady, System.Func<Transform> getAvatar, System.Func<Tilemap> getTilemap, System.Func<HashSet<Vector3Int>> getBlockedCells)
        {
            if (existing != null) return existing;

            GameController controller = FindOrCreateComponent<GameController>("GameController");
            if (isReady())
            {
                controller.Initialize(getAvatar(), getTilemap(), getBlockedCells());
            }

            return controller;
        }

        public static MovementQueueManager FindOrCreateMovementQueue(MovementQueueManager existing)
        {
            if (existing != null) return existing;

            return FindOrCreateComponent<MovementQueueManager>("MovementQueueManager");
        }
    }
}