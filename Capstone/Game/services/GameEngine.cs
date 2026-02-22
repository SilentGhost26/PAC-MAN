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
    
    private readonly MapLoader _mapLoader;
    private readonly EnemyHandler _enemyHandler;
    private readonly ScoreService _scoreService;
    private readonly AudioService _audioService;
    private readonly LevelData _levelData;
    private readonly GameContext _gameContext;
    
    private PointHandler _pointHandler;

    private Player _player;
    private Enemy _blinky;
    private Enemy _pinky;
    private Enemy _inky;
    private Enemy _clyde;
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

    public void Tick(float deltaTime)
    {
        _player.Update();
        _enemyHandler.EvaluateGoal(_gameContext);
        _enemyHandler.UpdateEnemies(deltaTime);
        _pointHandler.TryEatPoint(_player);
        _enemyHandler.EvaluateEnemyCollision(_player);
    }

    public void ResetPositions()
    {
        _enemyHandler.ResetEnemies();
        _player.Reset();
    }

    public void RestartAll(int initialLives)
    {
        Score = 0;
        _extraLivesEarned = 0;
        _player.Lives = initialLives;
        ScoreChanged?.Invoke(Score);
        LivesChanged?.Invoke(Lives);
        ResetPositions();
    }

    public void SetPlayerDirection(Direction direction)
    {
        _player.PendingDirection = direction;
    }

    public void ReplacePointHandler(PointHandler handler)
    {
        _pointHandler.PointEaten -= HandlePointEaten;
        _pointHandler.PointCreated -= HandlePointCreated;

        _pointHandler = handler;
        
        _pointHandler.PointEaten += HandlePointEaten;
        _pointHandler.PointCreated += HandlePointCreated;
    }
    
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
            LivesChanged?.Invoke(Lives);
            ExtraLifeEarned?.Invoke();
        }
        
        if (_pointHandler.Points != null && _pointHandler.Points.Count == 0)
        {
            LevelCompleted?.Invoke();
        }
    }

    private void HandlePointCreated(Point point)
    {
        PointCreated?.Invoke(point);
    }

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