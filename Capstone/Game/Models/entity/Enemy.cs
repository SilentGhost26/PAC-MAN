using Capstone.Game.enums;

namespace Capstone.Game.Models.entity;

public abstract class Enemy : Entity
{
    public bool IsScared { get; set; }
    public bool IsDead { get; set; }

    public abstract void EvaluateGoal(Player player);

    protected Direction GetReverseDirection(Direction direction)
    {
        return direction switch
        {
            Direction.Down => Direction.Up,
            Direction.Up => Direction.Down,
            Direction.Left => Direction.Right,
            Direction.Right => Direction.Left,
            _ => Direction.None
        };
    }
}