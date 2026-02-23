using Capstone.Game.Models.enums;
using Capstone.Presentation.Utils;
using Point = Capstone.Game.Models.Point;

namespace Capstone.Presentation.Render;

public class PointRender : GameObject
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
    
    /**
     * Load the frame based on the pointType
     */
    private void LoadFrame()
    {
        Image = Point.Type switch
        {
            PointType.Regular => ImageLoader.LoadImage($"point/point.png"),
            PointType.PowerUp => ImageLoader.LoadImage("point/power-up.png"),
            PointType.Fruit => ImageLoader.LoadImage("point/fruit.png")
        };
    }
}