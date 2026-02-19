using Capstone.Game.Models.enums;
using Capstone.Game.Models.enums.extensions;
using Capstone.Game.Models.mapObjects;

namespace Capstone.Game.Models.entity;

public abstract class Entity
{
    public Tile Tile { get; set; }
    protected Direction _direction { get; set; }
    protected Direction _pendingDirection { get; set; }
    public readonly int Speed;
    public int SpeedModifier { get; set; }
    public int RowPos { get; protected set; }
    public int ColPos { get; protected set; }
    protected readonly MapObject[,]? Map;

    public Direction Direction => _direction;
    public Direction PendingDirection
    {
        get => _pendingDirection;
        set => _pendingDirection = value;
    }

    protected Entity(MapObject[,] map, int[] initialPos, Direction direction, int speed)
    {
        Map = map; 
        RowPos = initialPos[0];
        ColPos = initialPos[1];
        _direction = direction;
        _pendingDirection = _direction;
        Speed = speed;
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
        MapObject nextPosition;
        switch (_direction)
        {
            case Direction.Down:
                nextPosition = Map[RowPos + 1, ColPos];
                if (Tile.CentralPos.Y >= nextPosition.Tile.Pos.Y)
                {
                    UpdateGridPosition();
                }
                break;
            case Direction.Left:
                nextPosition = Map[RowPos, ColPos - 1];
                if (Tile.CentralPos.X <= nextPosition.Tile.Pos.X + nextPosition.Tile.Width)
                {
                    UpdateGridPosition();
                }
                break;
            case Direction.Up:
                nextPosition = Map[RowPos - 1, ColPos];
                if (Tile.CentralPos.Y <= nextPosition.Tile.Pos.Y + nextPosition.Tile.Height)
                {
                    UpdateGridPosition();
                }
                break;
            case Direction.Right:
                nextPosition = Map[RowPos, ColPos + 1];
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
        int row = RowPos;
        int col = ColPos;
        switch (_direction)
        {
            case Direction.Down:
                if (EvaluateObstacleOfPosition(1, 0) && Tile.CentralPos.Y >= Map[row, col].Tile.CentralPos.Y)
                {
                    Tile.CentralPos = Map[row, col].Tile.CentralPos;
                    return true;
                }
                break;
                
            case Direction.Left:
                if (EvaluateObstacleOfPosition(0, -1) && Tile.CentralPos.X <= Map[row, col].Tile.CentralPos.X)
                {
                    Tile.CentralPos = Map[row, col].Tile.CentralPos;
                    return true;
                }
                break;
            case Direction.Up:
                if (EvaluateObstacleOfPosition(-1, 0) && Tile.CentralPos.Y <= Map[row, col].Tile.CentralPos.Y)
                {
                    Tile.CentralPos = Map[row, col].Tile.CentralPos;
                    return true;
                }
                break;
            case Direction.Right:
                if (EvaluateObstacleOfPosition(0, 1) && Tile.CentralPos.X >= Map[row, col].Tile.CentralPos.X)
                {
                    Tile.CentralPos = Map[row, col].Tile.CentralPos;
                    return true;
                }
                break;
        }

        int colAmount = Map.GetLength(1);
        if (col < 1 && _direction == Direction.Left)
        {
            ColPos = colAmount - 1;
            Tile.CentralPos = Map[row, colAmount - 1].Tile.CentralPos;
        }
        else if (col >= colAmount - 1 && _direction == Direction.Right)
        {
            ColPos = 1;
            Tile.CentralPos = Map[row, 0].Tile.CentralPos;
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