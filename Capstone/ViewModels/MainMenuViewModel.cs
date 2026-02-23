
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Capstone.ViewModels;

public partial class MainMenuViewModel : ViewModelBase
{
    [ObservableProperty] private StreamGeometry _soundIcon;
    private bool _sound;
    private MainWindowViewModel _parent;
    
    public MainMenuViewModel(MainWindowViewModel parent)
    {
        _sound = true;
        _parent = parent;
        Application.Current!.TryFindResource("SpeakerRegular", out var sg);
        SoundIcon = (StreamGeometry)sg!;
    }
    
    /**
     * Change to game view
     */
    [RelayCommand]
    public void OnPlay()
    {
        _parent.CurrentPage = new GameViewModel(_parent, _sound);
    }
    
    /**
     * Change to the score view
     */
    [RelayCommand]
    public void OnScores()
    {
        _parent.CurrentPage = new ScoreViewModel(_parent);
    }

    /**
     * Change the state of sound to off or on
     */
    [RelayCommand]
    public void OnSound()
    {
        if (_sound)
        {
            Application.Current!.TryFindResource("SpeakerOffRegular", out var sg);
            SoundIcon = (StreamGeometry)sg!;
            _sound = false;
        }
        else
        {
            Application.Current!.TryFindResource("SpeakerRegular", out var sg);
            SoundIcon = (StreamGeometry)sg!;
            _sound = true;
        }
    }
}