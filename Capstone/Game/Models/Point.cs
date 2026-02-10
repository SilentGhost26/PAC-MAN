using System.Numerics;
using Avalonia;
using Capstone.Game.enums;

namespace Capstone.Game.Models;

public class Point
{
    public Tile Tile { get; private set; }
    public int PointValue { get; set; }
    public PointType Type { get; set; }

    public Point(Vector2 pos, float width, float height, int pointValue, PointType type)
    {
        Tile = new Tile(new Vector2(), width, height);
        Tile.CentralPos = pos;
        PointValue = pointValue;
        Type = type;
    }
    
}