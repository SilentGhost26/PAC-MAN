using System.Numerics;
using Avalonia;
using Capstone.Game.Models.enums;

namespace Capstone.Game.Models;

public class Point : ICollidable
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

    /**
     * Get the bounds of the collidable object
     * return : the collidable
     */
    public Rect GetBounds() => new Rect(Tile.Pos.X, Tile.Pos.Y, Tile.Width, Tile.Height);

    // Verify if the point has collided with another collidable object
    public bool CollidesWith(ICollidable collidable)
    {
        return GetBounds().Intersects(collidable.GetBounds());
    }
}