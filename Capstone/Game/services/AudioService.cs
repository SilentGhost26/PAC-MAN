using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LibVLCSharp.Shared;

namespace Capstone.Game.services;

public class AudioService
{
    private const string MusicPath = "Assets/sounds/";
    
    private readonly LibVLC _libVlc;
    private readonly MediaPlayer _background;
    private readonly MediaPlayer _effects;
    private readonly Dictionary<string, Media> _sounds;
    
    private static AudioService? _handler;

    private string _currentBackground;
    
    public bool IsActive { get; set; }
    public static AudioService GetSoundHandler()
    {
        if (_handler == null)
        {
            _handler = new AudioService();
        }
        return _handler;
    }
    
    private AudioService()
    {
        _libVlc = new LibVLC();
        _background = new MediaPlayer(_libVlc);
        _effects = new MediaPlayer(_libVlc);
        _currentBackground = string.Empty;
        _sounds = new Dictionary<string, Media>();
    }

    /**
     * Play a sound as the background music of the game
     * path : The path of the audio file
     */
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

    /**
     * Restart the background music
     */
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
    
    /**
     * Stop the background music
     */
    public void StopBackgroundMusic()
    {
        if (!IsActive)
        {
            return;
        }
        _background.Stop();
    }

    /**
     * Start the background music
     */
    public void StartBackgroundMusic()
    {
        if (!IsActive)
        {
            return;
        }
        _background.Play();
    }

    /**
     * Play a sound effect from an audio file
     * path : The path of the audio file
     */
    public void PlaySoundEffect(string path)
    {
        if (!IsActive)
        {
            return;
        }

        Task.Run(() =>
        {
            var media = GetMedia(path);
            _effects.Media = media;
            _effects.Play();
        });
    }

    private Media GetMedia(string path)
    {
        if (!_sounds.TryGetValue(path, out var media))
        {   
            media = new Media(_libVlc, MusicPath + path);
            _sounds[path] = media;
        }
        return media;
    }
}