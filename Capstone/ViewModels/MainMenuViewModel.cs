
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Capstone.ViewModels;

public partial class MainMenuViewModel : ViewModelBase
{
    private MainWindowViewModel _parent;
    
    public MainMenuViewModel(MainWindowViewModel parent)
    {
        _parent = parent;
    }

    [ObservableProperty] private ViewModelBase _currentPage;
    
    [RelayCommand]
    public void OnPlay()
    {
        _parent.CurrentPage = new GameViewModel(_parent);
    }

    [RelayCommand]
    public void OnSettings()
    {
        
    }

    [RelayCommand]
    public void OnScores()
    {
        
    }
}