using System;
using System.Collections.ObjectModel;
using Avalonia.Input;
using Avalonia.Threading;
using Capstone.Game.enums;
using Capstone.Game.Models;
using Capstone.Game.services;
using Capstone.Presentation;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Capstone.ViewModels;

public partial class GameViewModel : ViewModelBase
{
    [ObservableProperty] private bool _focused;
    [ObservableProperty] private string _score;
    [ObservableProperty] private string _highScore;
    private readonly DispatcherTimer _timer;
    private MapRenderer _mapRenderer;
    private LevelLoader _levelLoader;
    private PlayerHandler _playerHandler;
    private PlayerRenderer _playerRenderer;

    public ObservableCollection<GameObject> GameObjects { get; set; }

    public GameViewModel()
    {
        _focused = true;
        var mapLoader = new MapLoader("Map1");
        _levelLoader = new LevelLoader("level1");
        Tile[,] map = mapLoader.LoadMap();
        _mapRenderer = new MapRenderer();
        GameObjects = new ObservableCollection<GameObject>(_mapRenderer.RenderMap(map));
        _playerHandler = new PlayerHandler(map, _levelLoader.LevelData.Player);
        _playerRenderer = new PlayerRenderer(_playerHandler.Player);
        GameObjects.Add(_playerRenderer.Player);
        _timer = new DispatcherTimer();
        _timer.Interval = TimeSpan.FromMilliseconds(42);
        _timer.Tick += TimerTick;
        
    }

    private void TimerTick(object sender, EventArgs e)
    {
        _playerHandler.Update();
        _playerRenderer.Update(_playerHandler.Player);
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
    
    public void OnKeyPressed(Key key)
    {
        switch (key)
        {
            case Key.Up: 
                _playerHandler.SetPendingDirection(Direction.Up);
                break;
            case Key.Right:
                _playerHandler.SetPendingDirection(Direction.Right);
                break;
            case Key.Down:
                _playerHandler.SetPendingDirection(Direction.Down);
                break;
            case Key.Left:
                _playerHandler.SetPendingDirection(Direction.Left);
                break;
            case Key.Escape:
                OnPauseCommand();
                break;
        }
    }
    
    
}
