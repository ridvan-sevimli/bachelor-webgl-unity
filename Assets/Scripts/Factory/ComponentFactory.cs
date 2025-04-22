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
            if (typeof(T) == typeof(GameController) && context != null && context.IsReady())
            {
                var controller = field as GameController;
                controller.Initialize(context.Avatar, context.Tilemap, context.BlockedCells);
            }

            return field;
        }
    }
}