using System.Numerics;

namespace Capstone.Models;

public abstract class Tile
{
    public Vector2 Pos { get; private set; }
    public float Width { get; }
    public float Height { get; }
    
    public Vector2 CentralPos
    {
        get
        {
            CentralPos = CentralPos with { X = Pos.X + Width / 2};
            CentralPos = CentralPos with { Y = Pos.Y + Height / 2 };
            return CentralPos;
        }
        set
        {
            Pos = Pos with { X = value.X - Width / 2 };
            Pos = Pos with { Y = value.Y - Height / 2 };
        }
    }

    protected Tile(Vector2 pos, float width, float height)
    {
        Pos = pos;
        Width = width;
        Height = height;
    }
}