using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;
using Avalonia.Input;
using Avalonia.Threading;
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
    [ObservableProperty] private int _score;
    [ObservableProperty] private string _highScore;
    private readonly DispatcherTimer _timer;
    private readonly Stopwatch _stopwatch;
    private TimeSpan _lastUpdate;
    private readonly MapRenderer _mapRenderer;
    private readonly LevelLoader _levelLoader;
    private readonly PointsLoader _pointsLoader;
    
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

    public ObservableCollection<GameObject> GameObjects { get; set; }
    public ObservableCollection<PointRender> Points { get; set; }
    public ObservableCollection<GameObject> Entities { get; set; }

    public GameViewModel()
    {
        _stopwatch = new Stopwatch();
        _lastUpdate = _stopwatch.Elapsed;

        var mapLoader = new MapLoader("Map1");
        _levelLoader = new LevelLoader("level1");
        MapObject[,] map = mapLoader.LoadMap();
        _pointsLoader = new PointsLoader(_levelLoader.LevelData.Points);
        Score = 0;
        _mapRenderer = new MapRenderer();
        GameObjects = new ObservableCollection<GameObject>(_mapRenderer.RenderMap(map));
        Entities = new ObservableCollection<GameObject>();
        Points = new ObservableCollection<PointRender>();
        _player = new Player(map, _levelLoader.LevelData.Player);
        _blinky = new Blinky(map, _levelLoader.LevelData.Enemies[0]);
        _pinky = new Pinky(map, _levelLoader.LevelData.Enemies[1]);
        _inky = new Inky(map, _levelLoader.LevelData.Enemies[2]);
        _clyde = new Clyde(map, _levelLoader.LevelData.Enemies[3]);
        InitPoints(map);
        InitializeGameContext();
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
        _timer.Interval = TimeSpan.FromMilliseconds(42);
        _timer.Tick += TimerTick;
        
    }

    private void InitPoints(MapObject[,] map)
    {
        var points = _pointsLoader.LoadPoints(map);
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
    }
    
    [RelayCommand]
    public void OnPauseCommand()
    {
        if (_timer.IsEnabled)
        {
            _timer.Stop();
        }
        else
        {
            _timer.Start();    
        }
        
    }

    private void VerifyPointCollision()
    {
        foreach (var point in Points)
        {
            if (point.CollidesWith(_playerRender))
            {
                Score += point.Point.PointValue;
                Points.Remove(point);
                break;
            }
        }
    }
    
    public async void OnKeyPressed(Key key)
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
                OnPauseCommand();
                break;
            case Key.K:
                _clyde.Reset();
                _blinky.Reset();
                _inky.Reset();
                _pinky.Reset();
                _player.Reset();
                await Task.Delay(42);
                _timer.Stop();
                break;
        }
    }
    
}
