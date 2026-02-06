using System.Numerics;
using Avalonia;

namespace Capstone.Game.Models;

public class Point
{
    public Tile Tile { get; private set; }
    public int PointValue { get; set; }

    public Point(Vector2 pos, float width, float height, int pointValue)
    {
        Tile = new Tile(new Vector2(), width, height);
        Tile.CentralPos = pos;
        PointValue = pointValue;
    }
    
}