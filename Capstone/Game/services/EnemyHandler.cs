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
            int rowPos = enemyData.Position[0];
            int colPos = enemyData.Position[1];
            Vector2 enemyPos = _map[rowPos, colPos].Tile.CentralPos;
            // Enemy enemy = new Enemy(enemyData.Size[0], enemyData.Size[1]);
            // enemy.Tile.CentralPos = enemyPos;
            // enemy.Tile.CentralPos = enemy.Tile.CentralPos with { X = _map[rowPos, colPos].Tile.Pos.X };
            // Enemies.Add(enemy);
        }
        
        
        
    }
}