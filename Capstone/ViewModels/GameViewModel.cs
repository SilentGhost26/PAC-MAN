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
    private const string MainLevel = "level1.json";
    private const string BackgroundMusicPath = "music.mp3";
    private const string StartEffectPath = "start.mp3";
    private const string EatEffectPath = "eat.mp3";
    private const string DeathEffectPath = "death.mp3";
    private const string GameOverEffectPath = "game-over.mp3";
    private const string ExtraLifeEffectPath = "extra-life.mp3";
    private const string WinEffectPath = "win.mp3";

    [ObservableProperty] private int _lives;
    [ObservableProperty] private int _score;
    [ObservableProperty] private int _highScore;
    [ObservableProperty] private bool _gameOver;
    [ObservableProperty] private bool _isFirstMovement;
    [ObservableProperty] private bool _gamePaused;
    [ObservableProperty] private bool _canGoToNextLevel;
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
    
    public ObservableCollection<MapObjectRender> MapObjects { get; private set; }
    public ObservableCollection<PointRender> Points { get; private set; }
    public ObservableCollection<EntityRender> Entities { get; private set; }

    public GameViewModel(MainWindowViewModel parent, bool sound)
    {
        _parent = parent;
        _levelData = LevelLoader.LoadLevelData(MainLevel);
        
        _mapLoader = new MapLoader();
        _audioService = AudioService.GetSoundHandler();
        _audioService.IsActive = sound;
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
        
        IsFirstMovement = true;
        
        _audioService.PlayBackgroundMusic(BackgroundMusicPath);
        _audioService.PlaySoundEffect(StartEffectPath);
        LoadHighestScore();
        Lives = _engine.Lives;
    }

    /**
     * Subscribe to the different events that the game engine has
     */
    private void SubscribeToEvents()
    {
        _engine.ScoreChanged += value => Score = value;
        _engine.LivesChanged += value => Lives = value;
        _engine.PointCreated += point => Points.Add(new PointRender(point));
        _engine.PointEaten += OnPointEaten;
        _engine.ExtraLifeEarned += () => _audioService.PlaySoundEffect(ExtraLifeEffectPath);
        _engine.PlayerDied += OnPlayerDied;
        _engine.GameOverTriggered += OnGameOver;
        _engine.LevelCompleted += OnLevelCompleted;

    }

    /**
     * Restart the positions of the entities and restart the background music
     */
    private void OnPlayerDied()
    {
        _audioService.RestartBackgroundMusic();
        _audioService.PlaySoundEffect(DeathEffectPath);
        ResetEntities();
    }

    /**
     * Show the game over menu
     */
    private void OnGameOver()
    {
        _audioService.StopBackgroundMusic();
        _audioService.PlaySoundEffect(GameOverEffectPath);
        GameOver = true;
        ResetEntities();
    }

    /**
     * Show the win menu
     */
    private void OnLevelCompleted()
    {
        _audioService.StopBackgroundMusic();
        _audioService.PlaySoundEffect(WinEffectPath);
        CanGoToNextLevel = true;
        GameOver  = true;
        ResetEntities();
    }

    /**
     * Load and replace the points in the game engine and the observable collection
     * map : the current map
     */
    private void LoadPoints(MapObject[,] map)
    {
        Points = new ObservableCollection<PointRender>();
        var newHandler = new PointHandler();
        var points = newHandler.LoadPoints(map, _levelData.Points);
        _engine.ReplacePointHandler(newHandler);
        foreach (var point in points)
        {
            Points.Add(new PointRender(point));
        }
        OnPropertyChanged(nameof(Points));
    }
    
    /**
     * Method that execute every tick in the game
     */
    private void TimerTick(object sender, EventArgs e)
    {
        var currentTime = _stopwatch.Elapsed;
        var deltaTime = (float)(currentTime - _lastUpdate).TotalSeconds;
        _lastUpdate = currentTime;
        if (IsFirstMovement)
        {
            return;
        }
        _engine.Tick(deltaTime);
        
        UpdateEntityRenders();
    }

    /**
     * Update the visible positions of the observable objects
     */
    private void UpdateEntityRenders()
    {
        foreach (var entityRender in Entities)
        {
            entityRender.Update();
        }
    }

    /**
     * Handles the event when a point is eaten.
     * point : The point that was eaten
     */
    private void OnPointEaten(Point point)
    {
        _audioService.PlaySoundEffect(EatEffectPath);
        var pointRender = Points.FirstOrDefault(p => p.Point == point);

        if (pointRender == null)
        {
            return;
        }

        Points.Remove(pointRender);
    }
    
    /**
     * Handles the event when a key is pressed.
     * key : the key that was pressed
     */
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
                    IsFirstMovement = false;
                    Pause();
                }
                break;
        }
    }

    /**
     * Validate the format of the userName when the player is trying to save the score
     */
    partial void OnUserNameChanged(string value)
    {
        CanSave = !string.IsNullOrWhiteSpace(value) && 
                  value.Length >= 1 && 
                  value.Length <= 20;
    }

    /**
     * Reset the entities position and the timers.
     */
    private void ResetEntities()
    {
        _timer.Stop();
        _stopwatch.Reset();
        _lastUpdate = TimeSpan.Zero;
        _engine.ResetPositions();
        UpdateEntityRenders();
        IsFirstMovement = true;
    }

    /**
     * Show the pause menu and stop the game
     */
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
    
    /**
     * Restart all game to the initial state
     */
    [RelayCommand]
    private void Restart()
    {
        _engine.RestartAll(_levelData.Player.Lives);
        var map = _mapLoader.LoadMap(_levelData.Map);
        LoadPoints(map);
        GameOver   = false;
        GamePaused = false;
        CanGoToNextLevel  = false;

        ResetEntities();
        _audioService.RestartBackgroundMusic();
        _audioService.PlaySoundEffect(StartEffectPath);
    }

    /**
     * Restart the game, but the score is persisted
     */
    [RelayCommand]
    private void Continue()
    {
        MapObject[,] map = _mapLoader.LoadMap(_levelData.Map);
        LoadPoints(map);
        GameOver = false;
        GamePaused = false;
        CanGoToNextLevel = false;
        
        ResetEntities();
        _audioService.RestartBackgroundMusic();
        _audioService.PlaySoundEffect(StartEffectPath);
    }

    /**
     * Show the save menu
     */
    [RelayCommand]
    private void Save()
    {
        ShowSaveDialog = true;
        UserName = string.Empty;
    }

    /**
     * Return to the main menu
     */
    [RelayCommand]
    private void Exit()
    {
        _audioService.StopBackgroundMusic();
        _parent.CurrentPage = new MainMenuViewModel(_parent);
    }

    /**
     * Save the score through the score service
     */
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

    /**
     * Close the save menu
     */
    [RelayCommand]
    private void CancelSave()
    {
        ShowSaveDialog = false;
        UserName = string.Empty;
    }

    /**
     * Load the highest score in the menu
     */
    private void LoadHighestScore()
    {
        var highest = _scoreService.GetHighestScore();
        HighScore = highest;
    }
}
