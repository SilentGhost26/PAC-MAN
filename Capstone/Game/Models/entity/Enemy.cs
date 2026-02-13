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
    private readonly int[] _initialPosition;
    private readonly int[] _spawnPosition;
    public EnemyState State { get; set; }
    public float ScaredTimeElapsed { get; set; }
    public string Name { get; private set; }
    protected IGoal Goal { get; set; }
    protected int LastDecisionRow { get; set; }
    protected int LastDecisionCol { get; set; }
    protected int TimeToGoOut;
    protected float ReleaseTimer;
    
    
    protected Enemy(MapObject[,] map, EnemyData data) : base(map, data.Position, Direction.Left, data.Speed)
    {
        _initialPosition = data.Position;
        _spawnPosition = data.SpawnPosition;
        Vector2 enemyPos = Map[RowPos, ColPos].Tile.CentralPos;
        Tile = new Tile(new Vector2(), data.Size[0], data.Size[1]);
        Tile.CentralPos = enemyPos;
        Goal = new GoalManager(Tile, 32, 32, GetReverseDirection(Direction));
        Tile.CentralPos = Tile.CentralPos with { X = Map[RowPos, ColPos].Tile.Pos.X };
        Name = data.Name;
        LastDecisionRow = -1;
        LastDecisionCol = -1;
    }
    
    /**
     * Evaluate the goal position.
     * context : Context of the game, includes the player and different type of enemies
     */
    public abstract void EvaluateGoal(GameContext context);
    
    /**
     * Updates the enemy
     * deltaTime : Time between frames
     */
    public abstract void Update(float deltaTime);
    
    /**
     * Get the reverse direction of the parameter
     * direction : direction to get the reverse
     */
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
    
    /**
     * Change The direction of the enemy
     * movRow : Relative movement in the rows
     * movCol : Relative movement int the columns
     */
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

    /**
     * Reset the enemy to initial position
     */
    public void Reset()
    {
        LastDecisionRow = -1;
        LastDecisionCol = -1;
        RowPos = _initialPosition[0];
        ColPos = _initialPosition[1];
        Tile.CentralPos = Map[RowPos, ColPos].Tile.CentralPos with{X = Map[RowPos, ColPos].Tile.Pos.X };
        Direction = Direction.Left;
        PendingDirection = Direction.None;
    }
}