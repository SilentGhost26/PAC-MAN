using System;
using System.Collections.Generic;
using Capstone.Game.Models.entity;

namespace Capstone.Game.Models;

public class PointHandler
{
    public List<Point> Points { get; set; }
    public event Action<Point>? PointEaten;

    public PointHandler(List<Point> points)
    {
        Points = points;
    }
    
    public void TryEatPoint(ICollidable player)
    {
        foreach (var point in Points)
        {
            if (point.CollidesWith(player))
            {
                Points.Remove(point);
                PointEaten.Invoke(point);
                return;
            }
        }
    }
}