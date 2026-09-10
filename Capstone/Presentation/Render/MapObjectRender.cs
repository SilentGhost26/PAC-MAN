using System.Collections.Generic;
using Avalonia.Media.Imaging;
using Capstone.Game.Models;
using Capstone.Game.Models.enums;
using Capstone.Presentation.Utils;

namespace Capstone.Presentation.Render;

public class MapObjectRender : GameObject
{
    private static Dictionary<WallType, Bitmap> _walls = new Dictionary<WallType, Bitmap>();
    public MapObjectRender(Obstacle obstacle)
    {
        X = obstacle.Tile.Pos.X;
        Y = obstacle.Tile.Pos.Y;
        Width = obstacle.Tile.Width;
        Height = obstacle.Tile.Height;
        if (!_walls.TryGetValue(obstacle.Type, out var bmp))
        {
            bmp = ImageLoader.LoadImage($"obstacles/{obstacle.Type}.png");
            _walls[obstacle.Type] = bmp;
        }

        Image = bmp;
    }
}