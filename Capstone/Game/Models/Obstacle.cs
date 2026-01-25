using System.Numerics;
using Capstone.Game.enums;

namespace Capstone.Game.Models;

public class Obstacle : Tile
{
    public WallType Type;
    
    public Obstacle(Vector2 pos, float width, float height, WallType type) : base(pos, width, height)
    {
        Type = type;
    }
}