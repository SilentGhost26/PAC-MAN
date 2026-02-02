using System.Collections.Generic;
using Capstone.Game.Models;
using Capstone.Game.Models.mapObjects;

namespace Capstone.Presentation;

public class MapRenderer
{
    public List<GameObject> RenderMap(MapObject[,] mapObjects)
    {
        List<GameObject> map = new List<GameObject>();
        
        for (int i = 0; i < mapObjects.GetLength(0); i++)
        {
            for (int j = 0; j < mapObjects.GetLength(1); j++)
            {
                MapObject mapObject = mapObjects[i, j];
                if (mapObject is Obstacle obstacle)
                {
                    Tile tile = obstacle.Tile;
                    float x = tile.Pos.X;
                    float y = tile.Pos.Y;
                    float width = tile.Width;
                    float height = tile.Height;
                    map.Add(new GameObject(x, y, width, height, ImageLoader.LoadImage($"obstacles/{obstacle.Type}.png")));
                }
                
                //This is only for the previewer
                // if (mapObject != null)
                // {
                //     float x = mapObject.Pos.X;
                //     float y = mapObject.Pos.Y;
                //     float width = mapObject.Width;
                //     float height = mapObject.Height;
                //     map.Add(new GameObject(x, y, width, height, ImageLoader.LoadImage($"obstacles/Vertical.png")));
                // }
            }
        }

        return map;
    }
}