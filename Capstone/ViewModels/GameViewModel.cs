using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using Avalonia.Input;
using Avalonia.Threading;
using Capstone.Game.Data;
using Capstone.Game.dto;
using Capstone.Game.Models;
using Capstone.Game.Models.enums;
using Capstone.Game.Models.mapObjects;
using Capstone.Game.services;
using Capstone.Game.Setup;
using Capstone.Presentation.Render;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Capstone.ViewModels;

public partial class GameViewModel : ViewModelBase
{
    private const int TimeBetweenFrames = 42;

    [ObservableProperty] private int _lives;
    [ObservableProperty] private int _score;
    [ObservableProperty] private int _highScore;
    [ObservableProperty] private bool _gameOver;
    [ObservableProperty] private bool _gameReset;
    [ObservableProperty] private bool _gamePaused;
    [ObservableProperty] private bool _nextLevel;
    [ObservableProperty] private bool _showSaveDialog;
    [ObservableProperty] private bool _canSave;
    [ObservableProperty] private string _userName;
    
    private readonly DispatcherTimer _timer;
    private readonly Stopwatch _stopwatch;
    private readonly MapLoader _mapLoader;
    private readonly ScoreService _scoreService;
    private readonly AudioService _audioService;
    private readonly LevelData _levelData;
    private readonly GameEngine _engine;

    private TimeSpan _lastUpdate;
    
    private readonly MainWindowViewModel _parent;
    
    public ObservableCollection<MapObjectRender> MapObjects { get; set; }
    public ObservableCollection<PointRender> Points { get; set; }
    public ObservableCollection<EntityRender> Entities { get; set; }

    public GameViewModel(MainWindowViewModel parent, bool sound)
    {
        _parent = parent;
        _levelData = LevelLoader.LoadLevelData("level1.json");
        
        _mapLoader = new MapLoader();
        _audioService = AudioService.GetSoundHandler(sound);
        _scoreService = new ScoreService();
        
        var world = GameFactory.Build(_levelData);
        _engine = world.Engine;
        MapObjects = new ObservableCollection<MapObjectRender>(world.MapObjects);
        Entities = new ObservableCollection<EntityRender>(world.Entities);
        Points = new ObservableCollection<PointRender>(world.Points);
        
        SubscribeToEvents();
        
        _stopwatch = new Stopwatch();
        _lastUpdate = TimeSpan.Zero;
        _timer = new DispatcherTimer();
        _timer.Interval = TimeSpan.FromMilliseconds(TimeBetweenFrames);
        _timer.Tick += TimerTick;
        
        GameReset = true;
        
        _audioService.PlayBackgroundMusic("music.mp3");
        _audioService.PlaySoundEffect("start.mp3");
        LoadHighestScore();
        Lives = _engine.Lives;
    }

    private void SubscribeToEvents()
    {
        _engine.ScoreChanged += value => Score = value;
        _engine.LivesChanged += value => Lives = value;
        _engine.PointCreated += point => Points.Add(new PointRender(point));
        _engine.PointEaten += OnPointEaten;
        _engine.ExtraLifeEarned += () => _audioService.PlaySoundEffect("extra-life.mp3");
        _engine.PlayerDied += OnPlayerDied;
        _engine.GameOverTriggered += OnGameOver;
        _engine.LevelCompleted += OnLevelCompleted;

    }

    private void OnPlayerDied()
    {
        _audioService.RestartBackgroundMusic();
        _audioService.PlaySoundEffect("death.mp3");
        ResetEntities();
    }

    private void OnGameOver()
    {
        _audioService.StopBackgroundMusic();
        _audioService.PlaySoundEffect("game-over.mp3");
        GameOver = true;
        ResetEntities();
    }

    private void OnLevelCompleted()
    {
        _audioService.StopBackgroundMusic();
        _audioService.PlaySoundEffect("win.mp3");
        NextLevel = true;
        GameOver  = true;
        ResetEntities();
    }

    private void InitPoints(MapObject[,] map)
    {
        Points = new ObservableCollection<PointRender>();
        var newHandler = new PointHandler();
        var points = newHandler.LoadPoints(map, _levelData.Points);
        _engine.ReplacePointHandler(newHandler);
        foreach (var point in points)
        {
            Points.Add(new PointRender(point));
        }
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
        _engine.Tick(deltaTime);
        
        UpdateEntityRenders();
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
    }
    
    public void OnKeyPressed(Key key)
    {
        switch (key)
        {
            case Key.Up:
                _engine.SetPlayerDirection(Direction.Up);
                break;
            case Key.Right:
                _engine.SetPlayerDirection(Direction.Right);
                break;
            case Key.Down:
                _engine.SetPlayerDirection(Direction.Down);
                break;
            case Key.Left:
                _engine.SetPlayerDirection(Direction.Left);
                break;
            case Key.Escape:
                if (!GameOver && !ShowSaveDialog)
                {
                    GameReset = false;
                    Pause();
                }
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
        _lastUpdate = TimeSpan.Zero;
        _engine.ResetPositions();
        UpdateEntityRenders();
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
        _engine.RestartAll(_levelData.Player.Lives);
        var map = _mapLoader.LoadMap(_levelData.Map);
        InitPoints(map);
        GameOver   = false;
        GamePaused = false;
        NextLevel  = false;

        ResetEntities();
        _audioService.RestartBackgroundMusic();
        _audioService.PlaySoundEffect("start.mp3");
    }

    [RelayCommand]
    private void Continue()
    {
        MapObject[,] map = _mapLoader.LoadMap(_levelData.Map);
        InitPoints(map);
        GameOver = false;
        GamePaused = false;
        NextLevel = false;
        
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
        _audioService.StopBackgroundMusic();
        _parent.CurrentPage = new MainMenuViewModel(_parent);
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
