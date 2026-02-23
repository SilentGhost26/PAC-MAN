using Capstone.Game.Models.enums;
using Capstone.Game.Models.enums.extensions;
using Capstone.Game.Models.mapObjects;

namespace Capstone.Game.Models.entity;

public abstract class Entity
{
    protected readonly MapObject[,] Map;
    protected readonly int[] InitialPosition;
    public readonly int Speed;
    
    protected Direction _direction;
    protected Direction _pendingDirection;
    
    public Tile Tile { get; set; }
    public int SpeedModifier { get; set; }
    public int RowPos { get; protected set; }
    public int ColPos { get; protected set; }
    
    public Direction Direction => _direction;
    public Direction PendingDirection
    {
        get => _pendingDirection;
        set => _pendingDirection = value;
    }

    protected Entity(MapObject[,] map, int[] initialPos, Direction direction, int speed)
    {
        Map = map;
        InitialPosition = initialPos;
        RowPos = InitialPosition[0];
        ColPos = InitialPosition[1];
        _direction = direction;
        _pendingDirection = _direction;
        Speed = speed;
    }

    /**
     * Reset the entity position
     * Only the grid position. The pixel position is managed by the children
     */
    public virtual void Reset()
    {
        RowPos = InitialPosition[0];
        ColPos = InitialPosition[1];
        SpeedModifier = 0;
    }
    
    /**
     * Update the grid position of the entity
     */
    protected virtual void UpdateGridPosition()
    {
        var offSet = _direction.GetOffSet();
        RowPos += offSet.Row;
        ColPos += offSet.Col;
    }
    
    /**
     * Update the position
     */
    public virtual void Update()
    {
        LoadPendingDirection();
        if (!EvaluateObstacleCollision())
        {
            Move();
        }
        EvaluateGridPosition();
    }
    
    /**
     * Evaluate the layout position to determinate when update the grid position
     */
    protected virtual void EvaluateGridPosition()
    {
        var offSet = _direction.GetOffSet();
        MapObject nextPosition = Map[RowPos + offSet.Row, ColPos + offSet.Col];
        switch (_direction)
        {
            case Direction.Down:
                if (Tile.CentralPos.Y >= nextPosition.Tile.Pos.Y)
                {
                    UpdateGridPosition();
                }
                break;
            case Direction.Left:
                if (Tile.CentralPos.X <= nextPosition.Tile.Pos.X + nextPosition.Tile.Width)
                {
                    UpdateGridPosition();
                }
                break;
            case Direction.Up:
                if (Tile.CentralPos.Y <= nextPosition.Tile.Pos.Y + nextPosition.Tile.Height)
                {
                    UpdateGridPosition();
                }
                break;
            case Direction.Right:
                if (Tile.CentralPos.X >= nextPosition.Tile.Pos.X)
                {
                    UpdateGridPosition();
                }
                break;
        }
    }
    
    /**
     * Load the pending direction to evaluate if it's possible to change direction
     */
    protected virtual void LoadPendingDirection()
    {
        var offSet = _pendingDirection.GetOffSet();
        int rowMovement = offSet.Row;
        int colMovement = offSet.Col;
        ChangeDirection(rowMovement, colMovement);
    }

    /**
     * Verify if the relative position is inside the limits
     * row : Relative movement in the rows
     * col : Relative movement int the columns
     * return : If it's inside the limits return true, else return false
     */
    public virtual bool VerifyLimits(int row, int col)
    {
        if (RowPos + row >= 0 && RowPos + row < Map.GetLength(0) && ColPos + col >= 0 &&
            ColPos + col < Map.GetLength(1))
        {
            if (Map?[RowPos + row, ColPos + col] is null)
            {
                return false;
            }

            return true;
        }
        return false;
    }
    
    /**
     * Evaluate if there is an obstacle in a position
     * movRow : Relative movement in rows
     * movCol : Relative movement in columns
     */
    protected virtual bool EvaluateObstacleOfPosition(int movRow, int movCol)
    {
        if (!VerifyLimits(movRow, movCol))
        {
            return true;
        }
        int row = RowPos + movRow;
        int col = ColPos + movCol;
        return Map[row, col] is Obstacle;
    }
    
    /**
     * Change the direction evaluating if there is not an obstacle in the position
     * movRow : Relative movement in the rows
     * movCol : Relative movement in the columns
     */
    protected virtual void ChangeDirection(int movRow, int movCol)
    {
        if (_pendingDirection == _direction)
        {
            return;
        }
        int row = RowPos;
        int col = ColPos;
        if (!EvaluateObstacleOfPosition(movRow, movCol))
        {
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
     * Evaluate if there is a collision with an obstacle by the layout position
     */
    protected virtual bool EvaluateObstacleCollision()
    {
        switch (_direction)
        {
            case Direction.Down:
                if (EvaluateObstacleOfPosition(1, 0) && Tile.CentralPos.Y >= Map[RowPos, ColPos].Tile.CentralPos.Y)
                {
                    Tile.CentralPos = Map[RowPos, ColPos].Tile.CentralPos;
                    return true;
                }
                break;
                
            case Direction.Left:
                if (EvaluateObstacleOfPosition(0, -1) && Tile.CentralPos.X <= Map[RowPos, ColPos].Tile.CentralPos.X)
                {
                    Tile.CentralPos = Map[RowPos, ColPos].Tile.CentralPos;
                    return true;
                }
                break;
            case Direction.Up:
                if (EvaluateObstacleOfPosition(-1, 0) && Tile.CentralPos.Y <= Map[RowPos, ColPos].Tile.CentralPos.Y)
                {
                    Tile.CentralPos = Map[RowPos, ColPos].Tile.CentralPos;
                    return true;
                }
                break;
            case Direction.Right:
                if (EvaluateObstacleOfPosition(0, 1) && Tile.CentralPos.X >= Map[RowPos, ColPos].Tile.CentralPos.X)
                {
                    Tile.CentralPos = Map[RowPos, ColPos].Tile.CentralPos;
                    return true;
                }
                break;
        }
    
        //If the entity try to go out of the map, it will return by the other extreme
        int rowAmount = Map.GetLength(0);
        int colAmount = Map.GetLength(1);
        if (ColPos < 1 && _direction == Direction.Left) // From left to right
        {
            ColPos = colAmount - 1;
            Tile.CentralPos = Map[RowPos, colAmount - 1].Tile.CentralPos;
        }
        else if (ColPos >= colAmount - 1 && _direction == Direction.Right) // From right to left
        {
            ColPos = 1;
            Tile.CentralPos = Map[RowPos, 0].Tile.CentralPos;
        }
        else if (RowPos < 1 && _direction == Direction.Up) // From up to down
        {
            RowPos = rowAmount - 1;
            Tile.CentralPos = Map[rowAmount - 1, ColPos].Tile.CentralPos;
        }
        else if (RowPos >= rowAmount - 1 && _direction == Direction.Down) // From down to up
        {
            RowPos = 1;
            Tile.CentralPos = Map[0, ColPos].Tile.CentralPos;
        }
        return false;
    }
    
    /**
     * Update the layout position based on the current direction
     */
    public void Move()
    {
        int finalSpeed = SpeedModifier <= -Speed ? Speed : Speed + SpeedModifier;
        switch (_direction)
        {
            case Direction.Down:
                Tile.Pos = Tile.Pos with { Y = Tile.Pos.Y + finalSpeed };
                break;
            case Direction.Left:
                Tile.Pos = Tile.Pos with { X = Tile.Pos.X - finalSpeed };
                break;
            case Direction.Up:
                Tile.Pos = Tile.Pos with { Y = Tile.Pos.Y - finalSpeed };
                break;
            case Direction.Right:
                Tile.Pos = Tile.Pos with { X = Tile.Pos.X + finalSpeed };
                break;
        }
    }
}