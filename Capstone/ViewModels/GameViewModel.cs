using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;
using Avalonia.Input;
using Avalonia.Threading;
using Capstone.Game.Data;
using Capstone.Game.enums;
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
    
    [ObservableProperty] private int _score;
    [ObservableProperty] private string _highScore;
    [ObservableProperty] private bool _gameOver;
    [ObservableProperty] private bool _gameReset;
    [ObservableProperty] private bool _gamePaused;
    private readonly DispatcherTimer _timer;
    private readonly Stopwatch _stopwatch;
    private TimeSpan _lastUpdate;
    private MapLoader _mapLoader;
    private MapRenderer _mapRenderer;
    private readonly LevelLoader _levelLoader;
    private PointsLoader _pointsLoader;
    
    private GameContext _gameContext;
    
    private Player _player;
    private Enemy _blinky;
    private Enemy _pinky;
    private Enemy _inky;
    private Enemy _clyde;
    
    private readonly PlayerRender _playerRender;
    private readonly EnemyRender _blinkyRender;
    private readonly EnemyRender _pinkyRender;
    private readonly EnemyRender _inkyRender;
    private readonly EnemyRender _clydeRender;

    public int Lives => _player.Lives;
    public ObservableCollection<GameObject> GameObjects { get; set; }
    public ObservableCollection<PointRender> Points { get; set; }
    public ObservableCollection<GameObject> Entities { get; set; }

    public GameViewModel()
    {
        _stopwatch = new Stopwatch();
        _lastUpdate = _stopwatch.Elapsed;
        _levelLoader = LevelLoader.GetLevelLoader();
        _mapLoader = new MapLoader();
        _pointsLoader = new PointsLoader();
        _mapRenderer = new MapRenderer();
        
        var levelData = _levelLoader.LoadLevelData("level1");
        MapObject[,] map = _mapLoader.LoadMap(levelData.Map);
        
        GameObjects = new ObservableCollection<GameObject>(_mapRenderer.RenderMap(map));
        Entities = new ObservableCollection<GameObject>();
        
        _player = new Player(map, levelData.Player);
        _blinky = new Blinky(map, levelData.Enemies[0]);
        _pinky = new Pinky(map, levelData.Enemies[1]);
        _inky = new Inky(map, levelData.Enemies[2]);
        _clyde = new Clyde(map, levelData.Enemies[3]);
        
        _playerRender = new PlayerRender(_player);
        _blinkyRender = new EnemyRender(_blinky);
        _pinkyRender = new EnemyRender(_pinky);
        _inkyRender = new EnemyRender(_inky);
        _clydeRender = new EnemyRender(_clyde);
        Entities.Add(_playerRender);
        Entities.Add(_blinkyRender);
        Entities.Add(_pinkyRender);
        Entities.Add(_inkyRender);
        Entities.Add(_clydeRender);
        _timer = new DispatcherTimer();
        _timer.Interval = TimeSpan.FromMilliseconds(TimeBetweenFrames);
        _timer.Tick += TimerTick;
        InitPoints(map, levelData.Points);
        InitializeGameContext();
        GameReset = true;
    }
    
    private void InitPoints(MapObject[,] map, PointsData data)
    {
        Points = new ObservableCollection<PointRender>();
        var points = _pointsLoader.LoadPoints(map, data);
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
        _blinky.EvaluateGoal(_gameContext);
        _pinky.EvaluateGoal(_gameContext);
        _inky.EvaluateGoal(_gameContext);
        _clyde.EvaluateGoal(_gameContext);
        _blinky.Update();
        _pinky.Update();
        _inky.Update();
        _clyde.Update();
       
        _playerRender.Update();
        _blinkyRender.Update();
        _pinkyRender.Update();
        _inkyRender.Update();
        _clydeRender.Update();
        VerifyPointCollision();
        VerifyEnemyCollision();
    }
    
    

    private void VerifyPointCollision()
    {
        foreach (var point in Points)
        {
            if (point.CollidesWith(_playerRender))
            {
                Score += point.Point.PointValue;
                Points.Remove(point);
                if (point.Point.Type == PointType.PowerUp)
                {
                    _pinky.State = EnemyState.Scared;
                    _blinky.State = EnemyState.Scared;
                    _inky.State = EnemyState.Scared;
                    _clyde.State = EnemyState.Scared;
                }
                break;
            }
        }
    }

    private void VerifyEnemyCollision()
    {
        if (_blinkyRender.CollidesWith(_playerRender)
            || _pinkyRender.CollidesWith(_playerRender)
            || _inkyRender.CollidesWith(_playerRender)
            || _clydeRender.CollidesWith(_playerRender))
        {
            _player.Lives--;
            if (_player.Lives == 0)
            {
                GameOver = true;
            }
            OnPropertyChanged(nameof(Lives));
            ResetEntities();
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
                if (!GameOver)
                {
                    GameReset = false;
                    Pause();
                }
                break;
            case Key.K:
                break;
        }
    }

    private void ResetEntities()
    {
        _timer.Stop();
        _clyde.Reset();
        _blinky.Reset();
        _inky.Reset();
        _pinky.Reset();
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
            GamePaused = true;
        }
        else
        {
            _timer.Start();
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
    }

    [RelayCommand]
    private void Save()
    {
        
    }

    [RelayCommand]
    private void Exit()
    {
        
    }
    
    
}
