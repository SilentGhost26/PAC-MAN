using System.Numerics;
using Capstone.Game.enums;

namespace Capstone.Game.Models;

public class Player : Tile
{
    public int Lives { get; set; }
    public Direction Direction { get; set; }
    public int Speed { get; }
    public int RowPos { get; set; }
    public int ColPos { get; set; }

    public Player(float width, float height, int row, int col, int lives, int speed) : base(new Vector2(), width, height)
    {
        Direction = Direction.Left;
        Lives = lives;
        Speed = speed;
        RowPos = row;
        ColPos = col;
    }

    public void Move()
    {
        switch (Direction)
        {
            case Direction.Down:
                Pos = Pos with { Y = Pos.Y + Speed };
                break;
            case Direction.Left:
                Pos = Pos with { X = Pos.X - Speed };
                break;
            case Direction.Up:
                Pos = Pos with { Y = Pos.Y - Speed };
                break;
            case Direction.Right:
                Pos = Pos with { X = Pos.X + Speed };
                break;
        }
    }

    public void UpdateGridPosition()
    {
        switch (Direction)
        {
            case Direction.Down:
                RowPos++;
                break;
            case Direction.Left:
                ColPos--;
                break;
            case Direction.Up:
                RowPos--;
                break;
            case Direction.Right:
                ColPos++;
                break;
        }
    }
}