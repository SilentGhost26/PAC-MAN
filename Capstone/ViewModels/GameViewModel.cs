using System.Collections.ObjectModel;
using Capstone.Game.Models;
using Capstone.Game.services;
using Capstone.Presentation;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Capstone.ViewModels;

public partial class GameViewModel : ViewModelBase
{
    [ObservableProperty] private string _score;
    [ObservableProperty] private string _highScore;
    private MapRenderer _mapRenderer;
    private LevelLoader _levelLoader;
    private PlayerHandler _playerHandler;
    private PlayerRenderer _playerRenderer;

    public ObservableCollection<GameObject> GameObjects { get; set; }

    public GameViewModel()
    {
        var mapLoader = new MapLoader("Map1");
        _levelLoader = new LevelLoader("level1");
        Tile[,] map = mapLoader.LoadMap();
        _mapRenderer = new MapRenderer();
        GameObjects = new ObservableCollection<GameObject>(_mapRenderer.RenderMap(map));
        _playerHandler = new PlayerHandler(map, _levelLoader.LevelData.Player);
        _playerRenderer = new PlayerRenderer(_playerHandler.Player);
        GameObjects.Add(_playerRenderer.Player);
    }
    
    [RelayCommand]
    public void OnPauseCommand()
    {
       
    }
}
