using System.Collections.Generic;
using Avalonia.Media.Imaging;
using Capstone.Game.Models.enums;
using Capstone.Presentation.Utils;
using Point = Capstone.Game.Models.Point;

namespace Capstone.Presentation.Render;

public class PointRender : GameObject
{
    private static Dictionary<PointType, Bitmap> _pointFrames = new Dictionary<PointType, Bitmap>();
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
    private Bitmap SearchFrame()
    {
        return Point.Type switch
        {
            PointType.Regular => ImageLoader.LoadImage($"point/point.png"),
            PointType.PowerUp => ImageLoader.LoadImage("point/power-up.png"),
            PointType.Fruit => ImageLoader.LoadImage("point/fruit.png")
        };
    }

    private void LoadFrame()
    {
        if (!_pointFrames.TryGetValue(Point.Type, out var bitmap))
        {
            bitmap = SearchFrame();
            _pointFrames[Point.Type] = bitmap;
        }

        Image = bitmap;
    }
}