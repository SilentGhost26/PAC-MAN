using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Capstone.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Capstone.ViewModels;

public partial class HudViewModel : ViewModelBase
{
    [ObservableProperty] private string _score;
    [ObservableProperty] private string _highScore;
    private MapModel _mapModel;

    public ObservableCollection<GameObject> GameObjects { get; set; }

    public HudViewModel()
    {
        _mapModel = new MapModel();
        GameObjects = new ObservableCollection<GameObject>(_mapModel.GetMap());
        // GameObjects = new ObservableCollection<GameObject>(new List<GameObject>
        // {
        //     new GameObject(300, 0, 20, 20, "obstacles/Vertical"),
        //     new GameObject(0,0,50,50, "obstacles/Horizontal"),
        // });
    }
    
    [RelayCommand]
    public void OnPauseCommand()
    {
        
    }
}
