using Capstone.Game.Models.enums;
using Capstone.Game.Models.mapObjects;

namespace Capstone.Game.Models;

public class Obstacle : MapObject
{
    public WallType Type { get; private set; }
    
    public Obstacle(Tile tile, WallType type) : base(tile)
    {
        Type = type;
    }
}