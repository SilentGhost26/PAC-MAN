using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Capstone.ViewModels;

public partial class HudViewModel : ViewModelBase
{
    [ObservableProperty] private string _score;
    [ObservableProperty] private string _highScore;
    [ObservableProperty] private ViewModelBase _gameView = new GameViewModel();
    [RelayCommand]
    public void OnPauseCommand()
    {
        
    }
}