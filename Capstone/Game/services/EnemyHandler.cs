using System.Collections.Generic;
using Capstone.Game.Models.entity;
using Capstone.Game.Models.mapObjects;

namespace Capstone.Game.services;

public class EnemyHandler
{
    public List<Enemy> Enemies;
    private MapObject[,] _map;

    public EnemyHandler(MapObject[,] map)
    {
        _map = map;
        Enemies = new List<Enemy>();
    }
    
    
}