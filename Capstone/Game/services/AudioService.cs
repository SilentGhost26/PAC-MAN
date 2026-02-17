using System.Threading.Tasks;
using LibVLCSharp.Shared;

namespace Capstone.Game.services;

public class AudioService
{
    private const string MusicPath = "Assets/sounds/";
    
    private readonly LibVLC _libVlc;
    private readonly MediaPlayer _background;
    private readonly MediaPlayer _effects;
    
    private static AudioService? _handler;

    private string _currentBackground;
    public bool IsActive { get; set; }
    public static AudioService GetSoundHandler(bool isActive)
    {
        if (_handler == null)
        {
            _handler = new AudioService(isActive);
        }

        return _handler;
    }
    
    private AudioService(bool isActive)
    {
        _libVlc = new LibVLC();
        _background = new MediaPlayer(_libVlc);
        _background.Volume = 40;
        _effects = new MediaPlayer(_libVlc);
        _effects.Volume = 70;
        _currentBackground = string.Empty;
        IsActive = isActive;
    }

    public void PlayBackgroundMusic(string path)
    {
        if (!IsActive)
        {
            return;
        }
        var media = new Media(_libVlc, MusicPath + path);
        _currentBackground = path;
        _background.Media = media;
        _background.Play();

        _background.EndReached += (_, _) =>
        {
            Task.Run(() =>
            {
                _background.Stop();
                _background.Play();
            });
        };
    }

    public void RestartBackgroundMusic()
    {
        if (!IsActive)
        {
            return;
        }
        var media = new Media(_libVlc, MusicPath + _currentBackground);
        _background.Media = media;
        _background.Play();
    }
    
    public void StopBackgroundMusic()
    {
        if (!IsActive)
        {
            return;
        }
        _background?.Stop();
    }

    public void StartBackgroundMusic()
    {
        if (!IsActive)
        {
            return;
        }
        _background?.Play();
    }

    public void PlaySoundEffect(string path)
    {
        if (!IsActive)
        {
            return;
        }
        var media = new Media(_libVlc, MusicPath + path);
        _effects.Media = media;
        _effects.Play();
    }
}