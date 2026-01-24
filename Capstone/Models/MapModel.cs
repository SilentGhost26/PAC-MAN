using System.Collections.Generic;
using Capstone.Game.services;

namespace Capstone.Models;

public class MapModel
{
    private readonly MapLoader _mapLoader;

    public MapModel()
    {
        _mapLoader = new MapLoader();
    }

    public List<GameObject> GetMap()
    {
        List<GameObject> map = new List<GameObject>();
        
        Tile[,] mapTile = _mapLoader.LoadMap("Game/Files/Maps/Map1.csv");
        for (int i = 0; i < mapTile.GetLength(0); i++)
        {
            for (int j = 0; j < mapTile.GetLength(1); j++)
            {
                Tile tile = mapTile[i, j];
                if (tile is Obstacle obstacle)
                {
                    float x = obstacle.Pos.X;
                    float y = obstacle.Pos.Y;
                    float width = obstacle.Width;
                    float height = obstacle.Height;
                    map.Add(new GameObject(x, y, width, height, $"obstacles/{obstacle.Type}"));
                }
            }
        }

        return map;
    }
}