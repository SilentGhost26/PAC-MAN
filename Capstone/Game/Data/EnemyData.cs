namespace Capstone.Game.Data;

public class EnemyData
{
    public string Name { get; set; }
    public int[] Position { get; set; }
    public int[] SpawnPosition { get; set; }
    public bool CanMove { get; set; }
    public string Direction { get; set; }
    public int[] Size { get; set; }
    public int Speed { get; set; }
    public int[] DoorPosition { get; set; }
}