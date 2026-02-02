using Capstone.Game.enums;

namespace Capstone.Game.Data;

public class PlayerData
{
    public int[] Position { get; set; }
    public int Lives { get; set; }
    public int Speed { get; set; }
    public string Direction { get; set; }
    public int[] Size { get; set; }
}