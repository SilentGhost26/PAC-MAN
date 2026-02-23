using System;
using Capstone.Game.Data;
using Capstone.Game.Models;
using Capstone.Game.Models.entity;
using Capstone.Game.Models.enums;
using Capstone.Game.Utils;
using Direction = Capstone.Game.Models.enums.Direction;

namespace Capstone.Game.services;

public class GameEngine
{
    private const int PhantomValue = 200;
    private const int MaxLivesToEarn = 2;

    public event Action<int>? ScoreChanged;
    public event Action<int>? LivesChanged;
    public event Action? GameOverTriggered;
    public event Action? LevelCompleted;
    public event Action? ExtraLifeEarned;
    public event Action? PlayerDied;
    public event Action<Point>? PointEaten;
    public event Action<Point>? PointCreated;
    
    private readonly EnemyHandler _enemyHandler;
    private readonly GameContext _gameContext;
    
    private PointHandler _pointHandler;

    private Player _player;
    private int _extraLivesEarned;

    public int Score { get; private set; }
    public int Lives => _player.Lives;
    
    public GameEngine(Player player, EnemyHandler enemyHandler, PointHandler pointHandler, GameContext context)
    {
        _player = player;
        _enemyHandler = enemyHandler;
        _pointHandler = pointHandler;
        _gameContext = context;
            
        _enemyHandler.EnemyCollided += HandleEnemyCollision;
        _pointHandler.PointEaten += HandlePointEaten;
        _pointHandler.PointCreated += HandlePointCreated;
    }

    /**
     * Execute the game logic system
     * deltaTime : Time interval since the last tick execution
     */
    public void Tick(float deltaTime)
    {
        _player.Update();
        _enemyHandler.EvaluateGoal(_gameContext);
        _enemyHandler.UpdateEnemies(deltaTime);
        _pointHandler.TryEatPoint(_player);
        _enemyHandler.EvaluateEnemyCollision(_player);
    }

    /**
     * Reset the positions of the entities
     */
    public void ResetPositions()
    {
        _enemyHandler.ResetEnemies();
        _player.Reset();
    }

    /**
     * Restart all game
     * initialLives : The initial lives that the player will have after the restart
     */
    public void RestartAll(int initialLives)
    {
        Score = 0;
        _extraLivesEarned = 0;
        _player.Lives = initialLives;
        ScoreChanged?.Invoke(Score);
        LivesChanged?.Invoke(Lives);
        ResetPositions();
    }

    /**
     * Set the direction as pending direction in the player
     * direction : The direction that will be set
     */
    public void SetPlayerDirection(Direction direction)
    {
        _player.PendingDirection = direction;
    }

    /**
     * Replace the point handler to restart the points system
     */
    public void ReplacePointHandler(PointHandler handler)
    {
        _pointHandler.PointEaten -= HandlePointEaten;
        _pointHandler.PointCreated -= HandlePointCreated;

        _pointHandler = handler;
        
        _pointHandler.PointEaten += HandlePointEaten;
        _pointHandler.PointCreated += HandlePointCreated;
    }
    
    /**
     * Handles the event when a point is eaten.
     * point : The point that was eaten
     */
    private void HandlePointEaten(Point point)
    {
        Score += point.PointValue;
        ScoreChanged?.Invoke(Score);
        PointEaten?.Invoke(point);
        if (point.Type == PointType.PowerUp)
        {
            _enemyHandler.SetScared();
        }
        else if (point.Type == PointType.Fruit && _extraLivesEarned < MaxLivesToEarn)
        {
            _player.Lives++;
            _extraLivesEarned++;
            LivesChanged?.Invoke(Lives);
            ExtraLifeEarned?.Invoke();
        }
        
        if (_pointHandler.Points != null && _pointHandler.Points.Count == 0)
        {
            LevelCompleted?.Invoke();
        }
    }

    /**
     * Handles the event when a point is created
     * point : The point that was created
     */
    private void HandlePointCreated(Point point)
    {
        PointCreated?.Invoke(point);
    }

    /**
     * Handle the event when an enemy collides with the player
     * enemy : The enemy that has collided with the player
     */
    private void HandleEnemyCollision(Enemy enemy)
    {
        if (enemy.State == EnemyState.Alive)
        {
            _player.Lives--;
            LivesChanged?.Invoke(Lives);

            if (_player.Lives <= 0)
            {
                GameOverTriggered?.Invoke();
            }
            else
            {
                PlayerDied?.Invoke();
            }
            LivesChanged.Invoke(Lives);
        }
        else if (enemy.State == EnemyState.Scared)
        {
            enemy.State = EnemyState.Dead;
            enemy.SpeedModifier = 5;
            Score += PhantomValue;
            ScoreChanged?.Invoke(Score);
        }
    }
}