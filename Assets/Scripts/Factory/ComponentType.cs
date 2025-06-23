namespace Factory
{
    public enum ComponentType
    { 
        GameController,
    }


    public static class ComponentTypeExtensions
    {
        public static string ToStringValue(this ComponentType componentType)
        {
            return componentType switch
            {
                ComponentType.GameController => "GameController",
                _ => "unknown"
            };
        }
    }
}