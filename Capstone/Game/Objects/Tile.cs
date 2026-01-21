using System.Numerics;

namespace Capstone.Models;

public class Tile
{
    public Vector2 Pos;
    public float Width;
    public float Height;
    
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

    public Tile(Vector2 pos, float width, float height)
    {
        Pos = pos;
        Width = width;
        Height = height;
    }
}