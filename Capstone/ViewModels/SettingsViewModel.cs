using System.Collections.ObjectModel;
using Capstone.Game.dto;
using Capstone.Game.services;
using CommunityToolkit.Mvvm.Input;

namespace Capstone.ViewModels;

public partial class SettingsViewModel : ViewModelBase
{
    private readonly ScoreService _scoreService;
    private readonly MainWindowViewModel _parent;
    
    public ObservableCollection<ScoreDto>? Scores { get; set; }

    public SettingsViewModel(MainWindowViewModel parent)
    {
        _parent = parent;
        _scoreService = new ScoreService();
        LoadScores();
    }

    private void LoadScores()
    {
        Scores =  new ObservableCollection<ScoreDto>(_scoreService.GetAllScore());
    }

    [RelayCommand]
    private void Return()
    {
        _parent.CurrentPage = new MainMenuViewModel(_parent);
    }
}