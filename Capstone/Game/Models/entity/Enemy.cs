using System;
using System.Linq;
using System.Numerics;
using Avalonia;
using Capstone.Game.Data;
using Capstone.Game.Models.enums;
using Capstone.Game.Models.enums.extensions;
using Capstone.Game.Models.goal;
using Capstone.Game.Models.mapObjects;
using Capstone.Game.Utils;

namespace Capstone.Game.Models.entity;

public abstract class Enemy : Entity, ICollidable
{
    protected readonly int[] InitialPosition;
    protected readonly int[] SpawnPosition;
    protected readonly bool DefaultMovementState;
    protected Vector2 DoorPos;
        
    private EnemyState _state;
    
    public EnemyState State
    {
        get => _state;
        set
        {
            if (value is EnemyState.Scared && value != _state)
            {
                _direction = _direction.Reverse();
            }
            LastDecisionRow = -1;
            LastDecisionCol = -1;
            _state = value;
        }
    }
    public string Name { get; private set; }
    public bool CanMove { get; set; }
    protected IGoal GoalManager { get; set; }
    protected int LastDecisionRow { get; set; }
    protected int LastDecisionCol { get; set; }
    protected bool IsLocked;
    
    
    protected Enemy(MapObject[,] map, EnemyData data) : base(map, data.Position, Direction.Left, data.Speed)
    {
        InitialPosition = data.Position;
        SpawnPosition = data.SpawnPosition;
        Vector2 enemyPos = Map[RowPos, ColPos].Tile.CentralPos;
        Tile = new Tile(new Vector2(), data.Size[0], data.Size[1]);
        Tile.CentralPos = enemyPos;
        GoalManager = new GoalManager(Tile, 32, 32, _direction.Reverse());
        Tile.CentralPos = Tile.CentralPos with { X = Map[RowPos, ColPos].Tile.Pos.X };
        Name = data.Name;
        DefaultMovementState = data.CanMove;
        CanMove = DefaultMovementState;
        LastDecisionRow = -1;
        LastDecisionCol = -1;
    }
    
    /**
     * Evaluate the goal position.
     * context : Context of the game, includes the player and different type of enemies
     */
    public abstract void EvaluateGoal(GameContext context);

    public override void Update()
    {
        if (CanMove)
        {
            base.Update();
            EvaluateInHousePosition();
        }
    }
    
    /**
     * Change The direction of the enemy
     * movRow : Relative movement in the rows
     * movCol : Relative movement int the columns
     */
    protected override void ChangeDirection(int movRow, int movCol)
    {
        if (_pendingDirection == _direction)
        {
            return;
        }
        int row = RowPos;
        int col = ColPos;
        if (!EvaluateObstacleOfPosition(movRow, movCol))
        {
            LastDecisionRow = row;
            LastDecisionCol = col;
            _direction = _pendingDirection;
            
            switch (_direction)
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
    public virtual void Reset()
    {
        LastDecisionRow = -1;
        LastDecisionCol = -1;
        RowPos = InitialPosition[0];
        ColPos = InitialPosition[1];
        Tile.CentralPos = Map[RowPos, ColPos].Tile.CentralPos with{X = Map[RowPos, ColPos].Tile.Pos.X };
        _direction = Direction.Left;
        State = EnemyState.Alive;
        _pendingDirection = _direction;
        CanMove = DefaultMovementState;
        SpeedModifier = 0;
    }
    
    protected Direction GetRandomDirection()
    {
        var directions = Enum.GetValues<Direction>().ToList();
        directions.Remove(_direction);
        directions.Remove(_direction.Reverse());

        int randIndex = new Random().Next(directions.Count);
        return directions[randIndex];
    }

    public Rect GetBounds() 
    {
        float width = Tile.Width / 2;
        float height = Tile.Height / 2;
        float x = Tile.CentralPos.X - width / 2;
        float y = Tile.CentralPos.Y - height / 2;
        
        return new Rect(x, y, width, height);
    } 
    public bool CollidesWith(ICollidable collidable)
    {
        return GetBounds().Intersects(collidable.GetBounds());
    }

    protected override bool EvaluateObstacleOfPosition(int movRow, int movCol)
    {
        if (!VerifyLimits(movRow, movCol))
        {
            return true;
        }
        int row = RowPos + movRow;
        int col = ColPos + movCol;
        if (Map[row, col] is Obstacle obstacle)
        {
            if ((State == EnemyState.Dead && obstacle.Type == WallType.Door && !IsLocked) 
                || (State == EnemyState.Alive && obstacle.Type == WallType.Door && IsLocked))
            {
                return false;
            }
            return true;
        }
        return false;
    }

    protected bool IsPossibleEvaluateGoal()
    {
        if (LastDecisionRow == RowPos && LastDecisionCol == ColPos)
        {
            return false;
        }
        if (State == EnemyState.Scared)
        {
            _pendingDirection = GetRandomDirection();
            return false;
        }

        if (State == EnemyState.Dead )
        {
            _pendingDirection = GoalManager.ProcessGoal(_direction, Map[SpawnPosition[0], SpawnPosition[1]].Tile.CentralPos, EvaluateObstacleOfPosition);
            return false;
        }
        if (IsLocked)
        {
            _pendingDirection = GoalManager.ProcessGoal(_direction, DoorPos, EvaluateObstacleOfPosition);
            return false;
        }
        return true;
    }

    private void EvaluateInHousePosition()
    {
        var mapObject = Map[RowPos, ColPos];
        if (mapObject is Obstacle obstacle)
        {
            if (obstacle.Type == WallType.Door && !(LastDecisionRow == RowPos && LastDecisionCol == ColPos))
            {
                if (IsLocked && State == EnemyState.Alive)
                {
                    LastDecisionRow = RowPos;
                    LastDecisionCol = ColPos;
                    IsLocked = false;
                }
            }
        }
        
        if (RowPos == SpawnPosition[0] && ColPos == SpawnPosition[1] && !(LastDecisionRow == RowPos && LastDecisionCol == ColPos))
        {
            LastDecisionRow = RowPos;
            LastDecisionCol = ColPos;
            SpeedModifier = 0;
            IsLocked = true;
            State = EnemyState.Alive;
        }
    }
}