using Capstone.Game.Models.entity;

namespace Capstone.Game.Utils;

public class GameContext
{
    private Player _player;
    private Enemy _blinky;
    private Enemy _inky;
    private Enemy _pinky;
    private Enemy _clyde;
    
    public Player Player => _player;
    public Enemy Blinky => _blinky;
    public Enemy Inky => _inky;
    public Enemy Pinky => _pinky;
    public Enemy Clyde => _clyde;

    public GameContext(Player player, Enemy blinky, Enemy inky, Enemy pinky, Enemy clyde)
    {
        _player = player;
        _blinky = blinky;
        _inky = inky;
        _pinky = pinky;
        _clyde = clyde;
    }
}