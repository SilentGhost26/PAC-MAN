using Avalonia;
using Capstone.Game.enums;
using Capstone.Game.Models;
using Capstone.Presentation.Utils;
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
        LoadFrame();
    }

    public Rect GetBounds() => new Rect(X, Y, Width, Height);

    public bool CollidesWith(ICollidable collidable)
    {
        return GetBounds().Intersects(collidable.GetBounds());
    }

    private void LoadFrame()
    {
        Image = Point.Type switch
        {
            PointType.Regular => ImageLoader.LoadImage($"point/point.png"),
            PointType.PowerUp => ImageLoader.LoadImage("point/power-up.png")
        };
    }
}