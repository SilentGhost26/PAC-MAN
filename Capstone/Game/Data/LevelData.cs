using System.Collections.Generic;

namespace Capstone.Game.Data;

public class LevelData
{
    public PlayerData Player { get; set; }
    public List<EnemyData> Enemies { get; set; }
    public PointsData Points { get; set; }
}