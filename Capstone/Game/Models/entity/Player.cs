using System.Numerics;
using Avalonia;
using Capstone.Game.Data;
using Capstone.Game.Models.enums;
using Capstone.Game.Models.mapObjects;

namespace Capstone.Game.Models.entity;

public class Player : Entity, ICollidable
{
    
    public int Lives { get; set; }
    
    public Player(MapObject[,] map, PlayerData data) : base(map, data.Position, Direction.Right, data.Speed)
    {
        Vector2 playerPos = Map[RowPos, ColPos].Tile.CentralPos;
        Tile =  new Tile(playerPos, data.Size[0], data.Size[1]);
        Lives = data.Lives;
        Tile.CentralPos = playerPos;
    }

    /**
     * Reset the player to the initial position
     */
    public override void Reset()
    {
        base.Reset();
        Tile.CentralPos = Map[RowPos, ColPos].Tile.CentralPos;
        _direction = Direction.Right;
        _pendingDirection = _direction;
    }
    
    /**
     * Get the bounds of the collidable object
     */
    public Rect GetBounds()
    {
        float width = Tile.Width / 2;
        float height = Tile.Height / 2;
        float x = Tile.CentralPos.X - width / 2;
        float y = Tile.CentralPos.Y - height / 2;
        
        return new Rect(x, y, width, height);
    } 
}