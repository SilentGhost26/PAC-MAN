using System.Numerics;
using Capstone.Game.Data;
using Capstone.Game.enums;
using Capstone.Game.Models.mapObjects;

namespace Capstone.Game.Models.entity;

public class Player : Entity
{
    
    public int Lives { get; set; }
    private readonly int[] _spawnPosition;

    public Player(MapObject[,] map, PlayerData data)
    {
        _map = map;
        RowPos = data.Position[0];
        ColPos = data.Position[1];
        Vector2 playerPos = _map[RowPos, ColPos].Tile.CentralPos;
        Tile =  new Tile(playerPos, data.Size[0], data.Size[1]);;
        Direction = Direction.Left;
        Lives = data.Lives;
        Speed = data.Speed;
        Tile.CentralPos = playerPos;
        _spawnPosition = data.Position;
    }

    public override void Update()
    {
        LoadPendingDirection();
        EvaluateObstacleCollision();
        Move();
        EvaluateGridPosition();
    }

    public void Move()
    {
        switch (Direction)
        {
            case Direction.Down:
                Tile.Pos = Tile.Pos with { Y = Tile.Pos.Y + Speed };
                break;
            case Direction.Left:
                Tile.Pos = Tile.Pos with { X = Tile.Pos.X - Speed };
                break;
            case Direction.Up:
                Tile.Pos = Tile.Pos with { Y = Tile.Pos.Y - Speed };
                break;
            case Direction.Right:
                Tile.Pos = Tile.Pos with { X = Tile.Pos.X + Speed };
                break;
        }
    }

    public void Reset()
    {
        RowPos = _spawnPosition[0];
        ColPos = _spawnPosition[1];
        
        Direction = Direction.None;
    }

    
}