using System;
using System.Collections.Generic;
using Capstone.Game.Data;
using Capstone.Game.Models;
using Capstone.Game.Models.enums;
using Capstone.Game.Models.mapObjects;
using Capstone.Game.services;

namespace Capstone.Game.services;

public class PointHandler
{
    private const int PointsNeeded = 100;
    
    private int _eatenPoints;
    private Point? _fruit;
    private readonly PointsLoader _loader;
    public List<Point>? Points { get; set; }
    public event Action<Point>? PointEaten;
    public event Action<Point>? PointCreated;

    public PointHandler()
    {
        _loader = new PointsLoader();
    }

    /**
     * Load the points of the level based on the map and the points data
     * map : The map where the level is running
     * data : the points data to load the points in the level
     */
    public List<Point> LoadPoints(MapObject[,] map, PointsData data)
    {
        Points = _loader.LoadPoints(map, data);
        var fruitData = data.Fruit;
        var fruitPos = map[fruitData.Position[0], fruitData.Position[1]].Tile.CentralPos;
        _eatenPoints = 0;
        _fruit = new Point(fruitPos, fruitData.Size[0], fruitData.Size[1], fruitData.Value, PointType.Fruit);
        return Points;
    }
    
    /**
     * Verify if the player has collided with a point to eat it
     */
    public void TryEatPoint(ICollidable player)
    {
        if (Points == null)
        {
            return;
        }
        foreach (var point in Points)
        {
            if (point.CollidesWith(player))
            {
                _eatenPoints++;
                VerifyFruitCreation();
                Points.Remove(point);
                PointEaten?.Invoke(point);
                return;
            }
        }
    }

    /**
     * Verify if it's possible create a fruit based on the name of points that has been eaten
     */
    private void VerifyFruitCreation()
    {
        if (Points is null || _fruit is null)
        {
            return;
        }
        if (_eatenPoints % PointsNeeded == 0 && !Points.Contains(_fruit))
        {
            Points.Add(_fruit);
            PointCreated?.Invoke(_fruit);
        }
    }
}