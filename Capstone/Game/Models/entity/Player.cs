using System.Numerics;
using Capstone.Game.Data;
using Capstone.Game.enums;
using Capstone.Game.Models.mapObjects;

namespace Capstone.Game.Models.entity;

public class Player : Entity
{
    
    public int Lives { get; set; }
    private readonly int[] _spawnPosition;

    public Player(MapObject[,] map, PlayerData data) : base(map, data.Position, Direction.Right, data.Speed)
    {
        Vector2 playerPos = Map[RowPos, ColPos].Tile.CentralPos;
        Tile =  new Tile(playerPos, data.Size[0], data.Size[1]);
        Lives = data.Lives;
        Tile.CentralPos = playerPos;
        _spawnPosition = data.Position;
    }

    /**
     * Reset the player to the initial position
     */
    public void Reset()
    {
        RowPos = _spawnPosition[0];
        ColPos = _spawnPosition[1];
        Tile.CentralPos = Map[RowPos, ColPos].Tile.CentralPos;
        Direction = Direction.Right;
        PendingDirection = Direction.None;
    }
    
}