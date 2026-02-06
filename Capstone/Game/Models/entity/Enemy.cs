using System.Numerics;
using System.Runtime.CompilerServices;
using Capstone.Game.Data;
using Capstone.Game.enums;
using Capstone.Game.Models.goal;
using Capstone.Game.Models.mapObjects;
using Capstone.Game.Utils;

namespace Capstone.Game.Models.entity;

public abstract class Enemy : Entity
{
    private readonly int[] _spawnPosition;
    public bool IsScared { get; set; }
    public bool IsDead { get; set; }
    public string Name { get; private set; }
    protected IGoal Goal { get; set; }
    protected int LastDecisionRow { get; set; }
    protected int LastDecisionCol { get; set; }
    public Enemy(MapObject[,] map, EnemyData data) : base(map, data.Position, Direction.Left, data.Speed)
    {
        _spawnPosition = data.Position;
        Vector2 enemyPos = Map[RowPos, ColPos].Tile.CentralPos;
        Tile = new Tile(new Vector2(), data.Size[0], data.Size[1]);
        Tile.CentralPos = enemyPos;
        Goal = new GoalManager(Tile, 32, 32, GetReverseDirection(Direction));
        Tile.CentralPos = Tile.CentralPos with { X = Map[RowPos, ColPos].Tile.Pos.X };
        Name = data.Name;
        
    }

    public abstract void EvaluateGoal(GameContext context);

    public bool CollidesWith(ICollidable collidable)
    {
        return GetBounds().Intersects(collidable.GetBounds());
    }

    protected Direction GetReverseDirection(Direction direction)
    {
        return direction switch
        {
            Direction.Down => Direction.Up,
            Direction.Up => Direction.Down,
            Direction.Left => Direction.Right,
            Direction.Right => Direction.Left,
            _ => Direction.None
        };
    }
    
    protected override void ChangeDirection(int movRow, int movCol)
    {
        if (PendingDirection == Direction)
        {
            PendingDirection = Direction.None;
            return;
        }
        int row = RowPos;
        int col = ColPos;
        if (!EvaluateObstacleOfPosition(movRow, movCol))
        {
            LastDecisionRow = row;
            LastDecisionCol = col;
            Direction = PendingDirection;
            PendingDirection = Direction.None;
            
            switch (Direction)
            {
                case Direction.Down:
                case Direction.Up:
                    float xPosition = Map[row, col].Tile.CentralPos.X;
                    Tile.CentralPos = Tile.CentralPos with { X = xPosition };
                    break;
                case Direction.Left:
                case Direction.Right:
                    float yPosition = Map[row, col].Tile.CentralPos.Y;
                    Tile.CentralPos = Tile.CentralPos with { Y = yPosition };
                    break;
            }
        }
    }

    public void Reset()
    {
        RowPos = _spawnPosition[0];
        ColPos = _spawnPosition[1];
        Tile.CentralPos = Map[RowPos, ColPos].Tile.CentralPos with{X = Map[RowPos, ColPos].Tile.Pos.X };
        IsDead = false;
        IsScared = false;
        Direction = Direction.Left;
        PendingDirection = Direction.None;
    }
}