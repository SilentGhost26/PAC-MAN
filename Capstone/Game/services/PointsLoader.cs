using System.Collections.Generic;
using System.Linq;
using Capstone.Game.Data;
using Capstone.Game.Models;
using Capstone.Game.Models.mapObjects;

namespace Capstone.Game.services;

public class PointsLoader
{
    private List<Point> _points;
    private readonly List<NoPointCordData> _noPointCoords;
    public readonly float PointWidth;
    public readonly float PointHeight;
    public readonly int Value;
    
    public PointsLoader(PointsData data)
    {
        _noPointCoords = data.NoPointCoords;
        PointWidth = data.Size[0];
        PointHeight = data.Size[1];
        Value = data.Value;
    }

    /**
     * Load the points from an array of mapObjects
     * map : Map of the current level
     * return : A list of the points
     */
    public List<Point> LoadPoints(MapObject?[,] map)
    {
        _points = new List<Point>();
        for (int i = 0; i < map.GetLength(0); i++)
        {
            for (int j = 0; j < map.GetLength(1); j++)
            {
                MapObject? mo = map[i, j];
                if (mo is null or Obstacle)
                {
                    continue;
                }

                if (!_noPointCoords.Any(coord =>
                        i >= coord.InitialRow && i <= coord.FinalRow && j >= coord.InitialCol && j <= coord.FinalCol))
                {
                    _points.Add(new Point(mo.Tile.CentralPos, PointWidth, PointHeight, Value));
                }
                
            }
        }
        
        return _points;
    }
}