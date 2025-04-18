namespace ObjectConnector
{
    public enum Face
    {
        Front,
        Back,
        Right,
        Left,
    }

        public static class FaceExtensions
        {
            public static string ToStringValue(this Face face)
            {
                return face switch
                {
                    Face.Front => "front",
                    Face.Back => "back",
                    Face.Right => "right",
                    Face.Left => "left",
                    _ => "unknown"
                };
            }
        }
}