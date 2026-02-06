using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.Input;
using Avalonia.Threading;
using Capstone.Game.enums;
using Capstone.Game.Models.entity;
using Capstone.Game.Models.mapObjects;
using Capstone.Game.services;
using Capstone.Game.Utils;
using Capstone.Presentation;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Capstone.ViewModels;

public partial class GameViewModel : ViewModelBase
{
    [ObservableProperty] private int _score;
    [ObservableProperty] private string _highScore;
    private readonly DispatcherTimer _timer;
    private readonly MapRenderer _mapRenderer;
    private readonly LevelLoader _levelLoader;
    private readonly PointsLoader _pointsLoader;
    private readonly PlayerRenderer _playerRenderer;
    private GameContext _gameContext;
    
    private Player _player;
    private Enemy _blinky;
    private Enemy _pinky;
    private Enemy _inky;
    private Enemy _clyde;
    private readonly EnemyRenderer _blinkyRenderer;
    private readonly EnemyRenderer _pinkyRenderer;
    private readonly EnemyRenderer _inkyRenderer;
    private readonly EnemyRenderer _clydeRenderer;

    public ObservableCollection<GameObject> GameObjects { get; set; }
    public ObservableCollection<PointRender> Points { get; set; }

    public GameViewModel()
    {
        
        var mapLoader = new MapLoader("Map1");
        _levelLoader = new LevelLoader("level1");
        MapObject[,] map = mapLoader.LoadMap();
        _pointsLoader = new PointsLoader(_levelLoader.LevelData.Points);
        Score = 0;
        _mapRenderer = new MapRenderer();
        GameObjects = new ObservableCollection<GameObject>(_mapRenderer.RenderMap(map));
        Points = new ObservableCollection<PointRender>();
        _player = new Player(map, _levelLoader.LevelData.Player);
        _blinky = new Blinky(map, _levelLoader.LevelData.Enemies[0]);
        _pinky = new Pinky(map, _levelLoader.LevelData.Enemies[1]);
        _inky = new Inky(map, _levelLoader.LevelData.Enemies[2]);
        _clyde = new Clyde(map, _levelLoader.LevelData.Enemies[3]);
        InitPoints(map);
        InitializeGameContext();
        _playerRenderer = new PlayerRenderer(_player);
        
        _blinkyRenderer = new EnemyRenderer(_blinky);
        _pinkyRenderer = new EnemyRenderer(_pinky);
        _inkyRenderer = new EnemyRenderer(_inky);
        _clydeRenderer = new EnemyRenderer(_clyde);
        GameObjects.Add(_playerRenderer.Player);
        GameObjects.Add(_blinkyRenderer.Enemy);
        GameObjects.Add(_pinkyRenderer.Enemy);
        GameObjects.Add(_inkyRenderer.Enemy);
        GameObjects.Add(_clydeRenderer.Enemy);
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
       _player.Update();
       _blinky.EvaluateGoal(_gameContext);
       _pinky.EvaluateGoal(_gameContext);
       _inky.EvaluateGoal(_gameContext);
       _clyde.EvaluateGoal(_gameContext);
       _blinky.Update();
       _pinky.Update();
       _inky.Update();
       _clyde.Update();
       
        _playerRenderer.Update(_player);
        _blinkyRenderer.Update(_blinky);
        _pinkyRenderer.Update(_pinky);
        _inkyRenderer.Update(_inky);
        _clydeRenderer.Update(_clyde);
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
            if (point.CollidesWith(_player))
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
