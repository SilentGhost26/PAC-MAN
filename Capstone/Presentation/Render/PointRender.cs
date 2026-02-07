using Avalonia;
using Capstone.Game.Models;
using Point = Capstone.Game.Models.Point;

namespace Capstone.Presentation.Render;

public class PointRender : GameObject, ICollidable
{
    public Point Point { get; }
    
    public PointRender(Point point)
    {
        Point = point;
        X = point.Tile.Pos.X;
        Y = point.Tile.Pos.Y;
        Width = point.Tile.Width;
        Height = point.Tile.Height;
        Image = ImageLoader.LoadImage($"point/point.png");
    }

    public Rect GetBounds() => new Rect(X, Y, Width, Height);

    public bool CollidesWith(ICollidable collidable)
    {
        return GetBounds().Intersects(collidable.GetBounds());
    }
}