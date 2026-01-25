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
}