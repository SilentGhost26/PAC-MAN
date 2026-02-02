using Avalonia;
using Capstone.Game.enums;
using Capstone.Game.Models.mapObjects;

namespace Capstone.Game.Models.entity;

public abstract class Entity : ICollidable
{
    public Tile Tile { get; set; }
    public Direction Direction { get; set; }
    public Direction PendingDirection { get; set; }
    public int Speed { get; protected set; }
    public int RowPos { get; set; }
    public int ColPos { get; set; }
    protected MapObject[,] _map; 

    public abstract void Update();
    
    protected virtual void UpdateGridPosition()
    {
        switch (Direction)
        {
            case Direction.Down:
                RowPos++;
                break;
            case Direction.Left:
                ColPos--;
                break;
            case Direction.Up:
                RowPos--;
                break;
            case Direction.Right:
                ColPos++;
                break;
        }
    }
    
    protected virtual void EvaluateGridPosition()
    {
        MapObject nextPosition;
        switch (Direction)
        {
            case Direction.Down:
                nextPosition = _map[RowPos + 1, ColPos];
                if (Tile.CentralPos.Y >= nextPosition.Tile.Pos.Y)
                {
                    UpdateGridPosition();
                }
                break;
            case Direction.Left:
                nextPosition = _map[RowPos, ColPos - 1];
                if (Tile.CentralPos.X <= nextPosition.Tile.Pos.X + nextPosition.Tile.Width)
                {
                    UpdateGridPosition();
                }
                break;
            case Direction.Up:
                nextPosition = _map[RowPos - 1, ColPos];
                if (Tile.CentralPos.Y <= nextPosition.Tile.Pos.Y + nextPosition.Tile.Height)
                {
                    UpdateGridPosition();
                }
                break;
            case Direction.Right:
                nextPosition = _map[RowPos, ColPos + 1];
                if (Tile.CentralPos.X >= nextPosition.Tile.Pos.X)
                {
                    UpdateGridPosition();
                }
                break;
        }
    }
    
    protected virtual void LoadPendingDirection()
    {
        switch (PendingDirection)
        {
            case Direction.Down:
                ChangeDirection(1, 0);
                break;
            case Direction.Left:
                ChangeDirection(0, -1);
                break;
            case Direction.Up:
                ChangeDirection(-1, 0);
                break;
            case Direction.Right:   
                ChangeDirection(0, 1);
                break;
        }
    }
    
    protected virtual bool EvaluateObstacleOfPosition(int movRow, int movCol)
    {
        if (RowPos + movRow < 0 || RowPos + movRow >= _map.GetLength(0) || ColPos + movCol < 0 || ColPos + movCol >= _map.GetLength(1))
        {
            return true;
        }
        int row = RowPos + movRow;
        int col = ColPos + movCol;
        return _map[row, col] is Obstacle;
    }
    
    protected virtual void ChangeDirection(int movRow, int movCol)
    {
        if (!EvaluateObstacleOfPosition(movRow, movCol) && Direction != PendingDirection)
        {
            Direction = PendingDirection;
            PendingDirection = Direction.None;

            int row = RowPos;
            int col = ColPos;

            switch (Direction)
            {
                case Direction.Down:
                case Direction.Up:
                    float xPosition = _map[row, col].Tile.CentralPos.X;
                    Tile.CentralPos = Tile.CentralPos with { X = xPosition };
                    break;
                case Direction.Left:
                case Direction.Right:
                    float yPosition = _map[row, col].Tile.CentralPos.Y;
                    Tile.CentralPos = Tile.CentralPos with { Y = yPosition };
                    break;
            }
        }
    }
    protected virtual void EvaluateObstacleCollision()
    {
        int row = RowPos;
        int col = ColPos;
        switch (Direction)
        {
            case Direction.Down:
                if (EvaluateObstacleOfPosition(1, 0) && Tile.CentralPos.Y >= _map[row, col].Tile.CentralPos.Y)
                {
                    Tile.CentralPos = _map[row, col].Tile.CentralPos;
                    Direction = Direction.None;
                }
                break;
                
            case Direction.Left:
                if (EvaluateObstacleOfPosition(0, -1) && Tile.CentralPos.X <= _map[row, col].Tile.CentralPos.X)
                {
                    Tile.CentralPos = _map[row, col].Tile.CentralPos;
                    Direction = Direction.None;
                }
                break;
            case Direction.Up:
                if (EvaluateObstacleOfPosition(-1, 0) && Tile.CentralPos.Y <= _map[row, col].Tile.CentralPos.Y)
                {
                    Tile.CentralPos = _map[row, col].Tile.CentralPos;
                    Direction = Direction.None;
                }
                break;
            case Direction.Right:
                if (EvaluateObstacleOfPosition(0, 1) && Tile.CentralPos.X >= _map[row, col].Tile.CentralPos.X)
                {
                    Tile.CentralPos = _map[row, col].Tile.CentralPos;
                    Direction = Direction.None;
                }
                break;
        }
    }

    public Rect GetBounds() => new Rect(Tile.Pos.X, Tile.Pos.Y, Tile.Width, Tile.Height);
}