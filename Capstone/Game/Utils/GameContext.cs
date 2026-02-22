using Capstone.Game.Models.entity;

namespace Capstone.Game.Utils;

public class GameContext
{
    private Player _player;
    private Enemy _blinky;
    
    public Player Player => _player;
    public Enemy Blinky => _blinky;
    

    public GameContext(Player player, Enemy blinky)
    {
        _player = player;
        _blinky = blinky;
        
    }
}