namespace Factory
{
    public enum ComponentType
    { 
        GameController,
        MovementQueueManager
    }


    public static class ComponentTypeExtensions
    {
        public static string ToStringValue(this ComponentType componentType)
        {
            return componentType switch
            {
                ComponentType.GameController => "GameController",
                ComponentType.MovementQueueManager => "MovementQueueManager",
                _ => "unknown"
            };
        }
    }
}