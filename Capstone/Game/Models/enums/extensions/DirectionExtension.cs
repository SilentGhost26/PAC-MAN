using Capstone.Game.Models.enums;

namespace Capstone.Game.Models.enums.extensions;

public static class DirectionExtension
{
    public static Direction Reverse(this Direction direction)
    {
        return direction switch
        {
            Direction.Down => Direction.Up,
            Direction.Up => Direction.Down,
            Direction.Right => Direction.Left,
            Direction.Left => Direction.Right,
            _ => direction
        };
    }

    public static Offset GetOffSet(this Direction direction)
    {
        return direction switch
        {
            Direction.Down => new Offset(1, 0),
            Direction.Up => new Offset(-1, 0),
            Direction.Right => new Offset(0, 1),
            Direction.Left => new Offset(0, -1),
            _ => new Offset(0, 0)
        };
    }
}