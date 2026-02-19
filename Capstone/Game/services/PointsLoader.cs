using System.Collections.Generic;
using System.Linq;
using Capstone.Game.Data;
using Capstone.Game.Models;
using Capstone.Game.Models.enums;
using Capstone.Game.Models.mapObjects;

namespace Capstone.Game.services;

public class PointsLoader
{
    /**
     * Load the points from an array of mapObjects
     * map : Map of the current level
     * data : The data to create the points
     * return : A list of the points
     */
    public List<Point> LoadPoints(MapObject[,] map, PointsData data)
    {
        List<NoPointCordData> noPointCoords = data.NoPointCoords;
        int[][] powerUpsPos = data.PowerUps.Positions;
        
        List<Point> points = new List<Point>();
        
        for (int i = 0; i < map.GetLength(0); i++)
        {
            for (int j = 0; j < map.GetLength(1); j++)
            {
                PointType type = PointType.Regular;
                MapObject? mo = map[i, j];

                bool isInvalidMapObject = mo is null or Obstacle;
                bool isInvalidCoord = noPointCoords.Any(coord => 
                    i >= coord.InitialRow && i <= coord.FinalRow && j >= coord.InitialCol && j <= coord.FinalCol);
                
                if (isInvalidMapObject || isInvalidCoord)
                {
                    continue;
                }
                
                float pointWidth = data.Size[0];
                float pointHeight = data.Size[1];
                int value = data.Value;
                
                if (powerUpsPos.Any(pos => pos[0] == i && pos[1] == j))
                {
                    pointWidth = data.PowerUps.Size[0];
                    pointHeight = data.PowerUps.Size[1];
                    value = data.PowerUps.Value;
                    type = PointType.PowerUp;
                }
                points.Add(new Point(mo.Tile.CentralPos, pointWidth, pointHeight, value, type));
            }
        }
        
        return points;
    }
}