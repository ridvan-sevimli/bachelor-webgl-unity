using UnityEngine;

namespace Manager
{
    public static class ComponentFactory
    {
        public static T FindOrCreateComponent<T>(string gameObjectName) where T : Component
        {
            // Try to find existing component in the scene
            T existing = Object.FindFirstObjectByType<T>();
            if (existing != null)
                return existing;

            // Otherwise, create new GameObject and add component
            GameObject obj = new GameObject(gameObjectName);
            return obj.AddComponent<T>();
        }
    }
}