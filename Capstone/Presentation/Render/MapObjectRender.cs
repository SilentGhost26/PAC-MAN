using Capstone.Game.Models;
using Capstone.Game.Models.mapObjects;
using Capstone.Presentation.Utils;

namespace Capstone.Presentation.Render;

public class MapObjectRender : GameObject
{
    public MapObjectRender(Obstacle obstacle)
    {
        X = obstacle.Tile.Pos.X;
        Y = obstacle.Tile.Pos.Y;
        Width = obstacle.Tile.Width;
        Height = obstacle.Tile.Height;
        Image = ImageLoader.LoadImage($"obstacles/{obstacle.Type}.png");
    }
}