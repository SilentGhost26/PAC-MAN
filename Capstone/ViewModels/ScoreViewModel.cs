using System.Collections.ObjectModel;
using Capstone.Game.dto;
using Capstone.Game.services;
using CommunityToolkit.Mvvm.Input;

namespace Capstone.ViewModels;

public partial class ScoreViewModel : ViewModelBase
{
    private readonly ScoreService _scoreService;
    private readonly MainWindowViewModel _parent;
    
    public ObservableCollection<ScoreDto>? Scores { get; set; }

    public ScoreViewModel(MainWindowViewModel parent)
    {
        _parent = parent;
        _scoreService = new ScoreService();
        LoadScores();
    }

    /**
     * Load the scores to the table
     */
    private void LoadScores()
    {
        Scores =  new ObservableCollection<ScoreDto>();
        var allScores = _scoreService.GetAllScore();
        for (int i = 0; i < 5 && i < allScores.Count; i++)
        {
            Scores.Add(allScores[i]);
        }
    }

    /**
     * Return to the main menu
     */
    [RelayCommand]
    private void Return()
    {
        _parent.CurrentPage = new MainMenuViewModel(_parent);
    }
}