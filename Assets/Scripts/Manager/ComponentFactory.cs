using UnityEngine;
using System;

using Controller;
using Object = UnityEngine.Object;

namespace Manager
{
    public static class ComponentFactory
    {
        public static T Ensure<T>(ref T field, string objectName = null, GameLogicManager context = null) where T : Component
        {
            if (!Application.isPlaying)
                return field;

            if (field != null)
                return field;

            // Check if we already have it in the scene
            field = Object.FindFirstObjectByType<T>();
            if (field != null)
                return field;

            // Otherwise, create it
            GameObject obj = new GameObject(objectName ?? typeof(T).Name);
            field = obj.AddComponent<T>();

            // Special cases:
            if (typeof(T) == typeof(GameController))
            {
                if (context != null && context.IsReady())
                {
                    var controller = field as GameController;
                    controller.Initialize(context.Avatar, context.Tilemap, context.BlockedCells);
                }
            }

            // Add more special component cases here if needed

            return field;
        }
    }
}