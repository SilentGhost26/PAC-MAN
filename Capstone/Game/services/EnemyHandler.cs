using System.Collections.Generic;
using System.Numerics;
using Capstone.Game.Data;
using Capstone.Game.enums;
using Capstone.Game.Models;
using Capstone.Game.Models.entity;
using Capstone.Game.Models.mapObjects;

namespace Capstone.Game.services;

public class EnemyHandler
{
    public List<Enemy> Enemies;
    private MapObject[,] _map;

    public EnemyHandler(MapObject[,] map, List<EnemyData> enemyData)
    {
        _map = map;
        Enemies = new List<Enemy>();
        InitializeEnemy(enemyData);
    }
    
    private void InitializeEnemy(List<EnemyData> data)
    {
        foreach (var enemyData in data)
        {
            switch (enemyData.Name)
            {
                case "blinky" : Enemies.Add(new Blinky(_map, enemyData)); break;
                case "pinky" : Enemies.Add(new Pinky(_map, enemyData)); break;
                case "inky" : Enemies.Add(new Inky(_map, enemyData)); break;
                case "clyde" : Enemies.Add(new Clyde(_map, enemyData)); break;
            }
        }
    }
}