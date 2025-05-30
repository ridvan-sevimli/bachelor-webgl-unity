namespace Controller
{
    public enum Move
    {

        RotateRight,
        RotateLeft,
        Forward,
        Backward
    }

    public static class MoveExtensions
    {
        public static string ToStringValue(this Move move)
        {
            return move switch
            {
                Move.RotateRight => "rotateRight",
                Move.RotateLeft => "rotateLeft",
                Move.Forward => "forward",
                Move.Backward => "backward",
                _ => "unknown"
            };
        }
    }
}    