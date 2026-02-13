using System.Collections.Generic;
using Capstone.Game.enums;
using Capstone.Game.Models.entity;
using Capstone.Game.Models.mapObjects;
using Capstone.Game.Utils;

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

    public void AddEnemy(Enemy enemy)
    {
        Enemies.Add(enemy);
    }

    public void UpdateEnemies(float deltaTime)
    {
        foreach (var enemy in Enemies)
        {
            enemy.Update();
        }
    }

    public void EvaluateGoal(GameContext gameContext)
    {
        foreach (var enemy in Enemies)
        {
            enemy.EvaluateGoal(gameContext);
        }
    }

    public void SetScared()
    {
        foreach (var enemy in Enemies)
        {
            enemy.State = EnemyState.Scared;
            enemy.ScaredTimeElapsed = 0;
        }
    }
}