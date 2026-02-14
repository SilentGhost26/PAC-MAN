using System;
using System.Collections.Generic;
using System.Linq;
using Capstone.Game.enums;
using Capstone.Game.Models.entity;
using Capstone.Game.Models.mapObjects;
using Capstone.Game.Utils;

namespace Capstone.Game.services;

public class EnemyHandler
{
    private float _scaredTimeElapsed;
    private const float ScaredDuration = 8f;
    private bool _scaredActive;
    public readonly List<Enemy> Enemies;

    public event Action<Enemy> EnemyCollided;
    
    public EnemyHandler()
    {
        _scaredTimeElapsed = 0;
        _scaredActive = false;
        Enemies = new List<Enemy>();
    }

    public void AddEnemy(Enemy enemy)
    {
        Enemies.Add(enemy);
    }

    public void UpdateEnemies(float deltaTime)
    {
        EvaluateScaredMode(deltaTime);
        foreach (var enemy in Enemies)
        {
            enemy.Update();
        }
    }

    private void EvaluateScaredMode(float deltaTime)
    {
        if (!_scaredActive)
        {
            return;
        }

        _scaredTimeElapsed += deltaTime;
        if (_scaredTimeElapsed >= ScaredDuration)
        {
            _scaredActive = false;
            _scaredTimeElapsed = 0;
            Enemies.ForEach(enemy => enemy.State = EnemyState.Alive);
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
            _scaredTimeElapsed = 0;
            _scaredActive = true;
        }
    }

    public void EvaluateEnemyCollision(Player player)
    {
        foreach (var enemy in Enemies)
        {
            if (enemy.CollidesWith(player))
            {
                EnemyCollided.Invoke(enemy);
            }
        }
    }
}