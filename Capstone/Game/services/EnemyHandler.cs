using System;
using System.Collections.Generic;
using System.Linq;
using Capstone.Game.Models.entity;
using Capstone.Game.Models.enums;
using Capstone.Game.Utils;

namespace Capstone.Game.services;

public class EnemyHandler
{
    private const float TimeToRelease = 10f;
    private const float ScaredDuration = 8f;
    private float _scaredTimeElapsed;
    private float _initialTimeElapsed;
    private float _lastTimeCalculated;
    private bool _scaredActive;
    public readonly List<Enemy> Enemies;

    public event Action<Enemy> EnemyCollided;
    
    public EnemyHandler()
    {
        _scaredTimeElapsed = 0;
        _initialTimeElapsed = 0;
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
        EvaluateInitialTimeElapsed(deltaTime);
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
            Enemies.ForEach(enemy =>
            {
                if (enemy.State != EnemyState.Dead)
                {
                    enemy.State = EnemyState.Alive;
                    enemy.SpeedModifier = 0;
                }
            });
        }
    }

    private void EvaluateInitialTimeElapsed(float deltaTime)
    {
         if (Enemies.All(enemy => enemy.CanMove))
         {
             return;
         }

         _initialTimeElapsed += deltaTime;
         if ((int) _initialTimeElapsed % TimeToRelease == 0 && (_initialTimeElapsed - _lastTimeCalculated) > 1)
         {
             _lastTimeCalculated = _initialTimeElapsed;
             foreach (var enemy in Enemies)
             {
                 if (!enemy.CanMove)
                 {
                     enemy.CanMove = true;
                     break;
                 }
             }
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
            if (enemy.State == EnemyState.Alive)
            {
                enemy.SpeedModifier = -1;
                enemy.State = EnemyState.Scared;
            }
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

    public void ResetEnemies()
    {
        _initialTimeElapsed = 0;
        _lastTimeCalculated = 0;
        foreach (var enemy in Enemies)
        {
            enemy.Reset();
        }
    }
}