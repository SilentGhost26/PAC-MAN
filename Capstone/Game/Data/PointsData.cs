using System.Collections.Generic;

namespace Capstone.Game.Data;

public class PointsData
{
    public List<NoPointCordData> NoPointCoords { get; set; }
    public int[] Size { get; set; }
    public int Value { get; set; }
    public PowerUpsData PowerUps { get; set; }
    public FruitData Fruit { get; set; }
}