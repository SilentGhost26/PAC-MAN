using System.Collections.Generic;
using Capstone.Game.Models;
using Capstone.Game.Models.mapObjects;
using Capstone.Presentation.Render;

namespace Capstone.Presentation.Renderer;

public class MapRenderer
{
    /**
     * Render the map in the game
     * mapObjects : The logical map that will be rendered
     */
    public List<MapObjectRender> RenderMap(MapObject[,] mapObjects)
    {
        List<MapObjectRender> map = new List<MapObjectRender>();
        
        for (int i = 0; i < mapObjects.GetLength(0); i++)
        {
            for (int j = 0; j < mapObjects.GetLength(1); j++)
            {
                MapObject mapObject = mapObjects[i, j];
                if (mapObject is Obstacle obstacle)
                {
                    map.Add(new MapObjectRender(obstacle));
                }
            }
        }
        return map;
    }
}