using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using Avalonia.Input;
using Avalonia.Threading;
using Capstone.Game.Data;
using Capstone.Game.dto;
using Capstone.Game.enums;
using Capstone.Game.Models;
using Capstone.Game.Models.entity;
using Capstone.Game.Models.mapObjects;
using Capstone.Game.services;
using Capstone.Game.Utils;
using Capstone.Presentation.Render;
using Capstone.Presentation.Renderer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Capstone.ViewModels;

public partial class GameViewModel : ViewModelBase
{
    private const int TimeBetweenFrames = 42;
    private const int PhantomValue = 200;

    [ObservableProperty] private int _score;
    [ObservableProperty] private int _highScore;
    [ObservableProperty] private bool _gameOver;
    [ObservableProperty] private bool _gameReset;
    [ObservableProperty] private bool _gamePaused;
    [ObservableProperty] private bool _showSaveDialog;
    [ObservableProperty] private bool _canSave;
    [ObservableProperty] private string _userName;

    private readonly DispatcherTimer _timer;
    private readonly Stopwatch _stopwatch;
    private readonly MapLoader _mapLoader;
    private readonly LevelLoader _levelLoader;
    private readonly PointsLoader _pointsLoader;
    private readonly EnemyHandler _enemyHandler;
    private readonly MapRenderer _mapRenderer;
    private readonly ScoreService _scoreService;
    private readonly AudioService _audioService;

    private TimeSpan _lastUpdate;
    private PointHandler _pointHandler;
    private GameContext _gameContext;

    private Player _player;
    private Enemy _blinky;
    private Enemy _pinky;
    private Enemy _inky;
    private Enemy _clyde;

    private readonly MainWindowViewModel _parent;

    public int Lives => _player.Lives;
    public ObservableCollection<GameObject> GameObjects { get; set; }
    public ObservableCollection<PointRender> Points { get; set; }
    public ObservableCollection<EntityRender> Entities { get; set; }

    public GameViewModel(MainWindowViewModel parent, bool sound)
    {
        _parent = parent;
        _stopwatch = new Stopwatch();
        _lastUpdate = _stopwatch.Elapsed;
        _levelLoader = LevelLoader.GetLevelLoader();
        _mapLoader = new MapLoader();
        _pointsLoader = new PointsLoader();
        _enemyHandler = new EnemyHandler();
        _scoreService = new ScoreService();
        _enemyHandler.EnemyCollided += OnEnemyCollided;

        _mapRenderer = new MapRenderer();

        var levelData = _levelLoader.LoadLevelData("level1");
        MapObject[,] map = _mapLoader.LoadMap(levelData.Map);

        GameObjects = new ObservableCollection<GameObject>(_mapRenderer.RenderMap(map));
        Entities = new ObservableCollection<EntityRender>();

        _player = new Player(map, levelData.Player);
        _blinky = new Blinky(map, levelData.Enemies[0]);
        _pinky = new Pinky(map, levelData.Enemies[1]);
        _inky = new Inky(map, levelData.Enemies[2]);
        _clyde = new Clyde(map, levelData.Enemies[3]);

        _enemyHandler.AddEnemy(_blinky);
        _enemyHandler.AddEnemy(_pinky);
        _enemyHandler.AddEnemy(_inky);
        _enemyHandler.AddEnemy(_clyde);

        Entities.Add(new PlayerRender(_player));
        LoadEnemyRenders();

        _timer = new DispatcherTimer();
        _timer.Interval = TimeSpan.FromMilliseconds(TimeBetweenFrames);
        _timer.Tick += TimerTick;
        InitPoints(map, levelData.Points);
        InitializeGameContext();
        GameReset = true;
        _audioService = AudioService.GetSoundHandler(sound);
        _audioService.PlayBackgroundMusic("music.mp3");
        _audioService.PlaySoundEffect("start.mp3");
        LoadHighestScore();
    }

    private void InitPoints(MapObject[,] map, PointsData data)
    {
        Points = new ObservableCollection<PointRender>();
        _pointHandler = new PointHandler(_pointsLoader.LoadPoints(map, data));
        _pointHandler.PointEaten += OnPointEaten;
        var points = _pointHandler.Points;
        foreach (var point in points)
        {
            Points.Add(new PointRender(point));
        }

        OnPropertyChanged(nameof(Points));
    }

    private void InitializeGameContext()
    {
        _gameContext = new GameContext(_player, _blinky, _inky, _pinky, _clyde);
    }

    private void TimerTick(object sender, EventArgs e)
    {
        var currentTime = _stopwatch.Elapsed;
        var deltaTime = (float)(currentTime - _lastUpdate).TotalSeconds;
        _lastUpdate = currentTime;
        if (GameReset)
        {
            return;
        }
        _player.Update();
        _enemyHandler.EvaluateGoal(_gameContext);
        _enemyHandler.UpdateEnemies(deltaTime);
        _pointHandler.TryEatPoint(_player);
        _enemyHandler.EvaluateEnemyCollision(_player);
        UpdateEntityRenders();
    }

    private void LoadEnemyRenders()
    {
        var enemies = _enemyHandler.Enemies;
        foreach (var enemy in enemies)
        {
            Entities.Add(new EnemyRender(enemy));
        }
    }

    private void UpdateEntityRenders()
    {
        foreach (var entityRender in Entities)
        {
            entityRender.Update();
        }
    }

    private void OnPointEaten(Point point)
    {
        _audioService.PlaySoundEffect("eat.mp3");
        var pointRender = Points.FirstOrDefault(p => p.Point == point);

        if (pointRender == null)
        {
            return;
        }

        Points.Remove(pointRender);
        Score += point.PointValue;
        if (point.Type == PointType.PowerUp)
        {
            _enemyHandler.SetScared();
        }
    }

    private void OnEnemyCollided(Enemy enemy)
    {
        if (enemy.State == EnemyState.Alive)
        {
            _player.Lives--;
            if (_player.Lives == 0)
            {
                _audioService.PlaySoundEffect("game-over.mp3");
                _audioService.StopBackgroundMusic();
                GameOver = true;
            }
            else
            {
                _audioService.RestartBackgroundMusic();
                _audioService.PlaySoundEffect("death.mp3");
            }

            OnPropertyChanged(nameof(Lives));
            ResetEntities();
        }

        if (enemy.State == EnemyState.Scared)
        {
            enemy.State = EnemyState.Dead;
            enemy.SpeedModifier = 5;
            Score += PhantomValue;
        }
    }

    public void OnKeyPressed(Key key)
    {
        switch (key)
        {
            case Key.Up:
                _player.PendingDirection = Direction.Up;
                break;
            case Key.Right:
                _player.PendingDirection = Direction.Right;
                break;
            case Key.Down:
                _player.PendingDirection = Direction.Down;
                break;
            case Key.Left:
                _player.PendingDirection = Direction.Left;
                break;
            case Key.Escape:
                if (!GameOver && !ShowSaveDialog)
                {
                    GameReset = false;
                    Pause();
                }

                break;
            case Key.K:
                break;
        }
    }

    partial void OnUserNameChanged(string value)
    {
        CanSave = !string.IsNullOrWhiteSpace(value) && 
                  value.Length >= 1 && 
                  value.Length <= 20;
    }

private void ResetEntities()
    {
        _timer.Stop();
        _stopwatch.Reset();
        _lastUpdate = _stopwatch.Elapsed;
        _enemyHandler.ResetEnemies();
        _player.Reset();
        TimerTick(null, EventArgs.Empty);
        GameReset = true;
    }

    [RelayCommand]
    private void Pause()
    {
        if (_timer.IsEnabled)
        {
            _timer.Stop();
            _stopwatch.Stop();
            _audioService.StopBackgroundMusic();
            GamePaused = true;
        }
        else
        {
            _stopwatch.Start();
            _timer.Start();
            _audioService.StartBackgroundMusic();
            GamePaused = false;
        }
    }
    
    [RelayCommand]
    private void Restart()
    {
        Score = 0;
        GameOver = false;
        GamePaused = false;
        var levelData = _levelLoader.LoadLevelData("level1");
        _player.Lives = levelData.Player.Lives;
        OnPropertyChanged(nameof(Lives));
        MapObject[,] map = _mapLoader.LoadMap(levelData.Map);
        InitPoints(map, levelData.Points);
        ResetEntities();
        _audioService.RestartBackgroundMusic();
        _audioService.PlaySoundEffect("start.mp3");
    }

    [RelayCommand]
    private void Save()
    {
        ShowSaveDialog = true;
        UserName = string.Empty;
    }

    [RelayCommand]
    private void Exit()
    {
        _parent.CurrentPage = new MainMenuViewModel(_parent);
        _audioService.StopBackgroundMusic();
    }

    [RelayCommand]
    private void ConfirmSave()
    {
        if (!CanSave)
        {
            return;
        }

        ScoreDto score = new ScoreDto
        {
            ScoreValue = Score,
            UserName = UserName
        };

        var saved = _scoreService.SaveScore(score);
        if (saved)
        {
            ShowSaveDialog = false;
            UserName = string.Empty;
            Exit();
        }
    }

    [RelayCommand]
    private void CancelSave()
    {
        ShowSaveDialog = false;
        UserName = string.Empty;
    }

    private void LoadHighestScore()
    {
        var highest = _scoreService.GetHighestScore();
        HighScore = highest;
    }
}
