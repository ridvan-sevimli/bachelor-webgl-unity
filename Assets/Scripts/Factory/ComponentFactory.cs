using UnityEngine;
using Manager;
using Controller;
using Object = UnityEngine.Object;

namespace Factory
{
    public static class ComponentFactory
    {
        public static T Ensure<T>(ref T field, ComponentType? componentType = null, GameLogicManager context = null) where T : Component
        {
            if (!Application.isPlaying)
                return field;

            if (field != null)
                return field;

            // Try to find an existing instance
            field = Object.FindFirstObjectByType<T>();
            if (field != null)
                return field;

            // Otherwise, create it
            string name = componentType?.ToStringValue() ?? typeof(T).Name;
            GameObject obj = new GameObject(name);
            field = obj.AddComponent<T>();

            // Special setup
            // Centralized init logic
            if (componentType.HasValue)
            {
                HandleSpecialInitialization(field, componentType.Value, context);
            }

            return field;
        }
        
        private static void HandleSpecialInitialization<T>(T component, ComponentType componentType, GameLogicManager context) where T : Component
        {
            if (context == null || !context.IsReady())
                return;

            switch (componentType)
            {
                case ComponentType.GameController:
                    (component as GameController)?.Initialize(context.Avatar, context.Tilemap, context.BlockedCells);
                    break;

                case ComponentType.MovementQueueManager:
                    // Add MovementQueueManager init if needed in future
                    break;

                // Add more cases here as needed
                default:
                    break;
            }
        }
    }
}