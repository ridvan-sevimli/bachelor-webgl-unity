namespace Controller
{
    public enum Move
    {
        Up,
        Right,
        Down,
        Left,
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
                Move.Up => "up",
                Move.Right => "right",
                Move.Down => "down",
                Move.Left => "left",
                Move.RotateRight => "rotateRight",
                Move.RotateLeft => "rotateLeft",
                Move.Forward => "forward",
                Move.Backward => "backward",
                _ => "unknown"
            };
        }
    }
}    