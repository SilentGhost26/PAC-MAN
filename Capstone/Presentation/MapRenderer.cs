using System.Collections.Generic;
using Capstone.Game.Models;

namespace Capstone.Presentation;

public class MapRenderer
{
    public List<GameObject> RenderMap(Tile[,] tileMap)
    {
        List<GameObject> map = new List<GameObject>();
        
        for (int i = 0; i < tileMap.GetLength(0); i++)
        {
            for (int j = 0; j < tileMap.GetLength(1); j++)
            {
                Tile tile = tileMap[i, j];
                if (tile is Obstacle obstacle)
                {
                    float x = obstacle.Pos.X;
                    float y = obstacle.Pos.Y;
                    float width = obstacle.Width;
                    float height = obstacle.Height;
                    map.Add(new GameObject(x, y, width, height, ImageLoader.LoadImage($"obstacles/{obstacle.Type}.png")));
                }
            }
        }

        return map;
    }
}