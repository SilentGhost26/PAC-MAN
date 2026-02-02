using System.Numerics;
using Capstone.Game.Data;
using Capstone.Game.enums;
using Capstone.Game.Models;
using Capstone.Game.Models.entity;
using Capstone.Game.Models.mapObjects;

namespace Capstone.Game.services;

public class PlayerHandler
{
    public Player Player { get; private set; }
    private int[] _spawnPosition;
    private Direction _pendingDirection;
    private MapObject[,] _map;

    public PlayerHandler(MapObject[,] map, PlayerData data)
    {
        _map = map;
        InitializePlayer(data);
        _spawnPosition = data.Position;
    }

    private void InitializePlayer(PlayerData data)
    {
        // int rowPos = data.Position[0];
        // int colPos = data.Position[1];
        // Vector2 playerPos = _map[rowPos, colPos].Tile.CentralPos;
        // Tile tile = new Tile(playerPos, data.Size[0], data.Size[1]);
        // Player = new Player( tile, rowPos, colPos, data.Lives, data.Speed);
        // Player.Tile.CentralPos = playerPos;
    }

    public void SetPendingDirection(Direction direction)
    {
        _pendingDirection = direction;
    }

    public void Update()
    {
        LoadPendingDirection();
        EvaluateObstacleCollision();
        EvaluateGridPosition();
    }

    private void EvaluateObstacleCollision()
    {
        int row = Player.RowPos;
        int col = Player.ColPos;
        switch (Player.Direction)
        {
            case Direction.Down:
                if (EvaluateObstacleOfPosition(1, 0) && Player.Tile.CentralPos.Y >= _map[row, col].Tile.CentralPos.Y)
                {
                    Player.Tile.CentralPos = _map[row, col].Tile.CentralPos;
                    Player.Direction = Direction.None;
                }
                break;
                
            case Direction.Left:
                if (EvaluateObstacleOfPosition(0, -1) && Player.Tile.CentralPos.X <= _map[row, col].Tile.CentralPos.X)
                {
                    Player.Tile.CentralPos = _map[row, col].Tile.CentralPos;
                    Player.Direction = Direction.None;
                }
                break;
            case Direction.Up:
                if (EvaluateObstacleOfPosition(-1, 0) && Player.Tile.CentralPos.Y <= _map[row, col].Tile.CentralPos.Y)
                {
                    Player.Tile.CentralPos = _map[row, col].Tile.CentralPos;
                    Player.Direction = Direction.None;
                }
                break;
            case Direction.Right:
                if (EvaluateObstacleOfPosition(0, 1) && Player.Tile.CentralPos.X >= _map[row, col].Tile.CentralPos.X)
                {
                    Player.Tile.CentralPos = _map[row, col].Tile.CentralPos;
                    Player.Direction = Direction.None;
                }
                break;
        }
    }

    private void EvaluateGridPosition()
    {
        MapObject nextPosition;
        switch (Player.Direction)
        {
            case Direction.Down:
                nextPosition = _map[Player.RowPos + 1, Player.ColPos];
                if (Player.Tile.CentralPos.Y >= nextPosition.Tile.Pos.Y)
                {
                    // Player.UpdateGridPosition();
                }
                break;
            case Direction.Left:
                nextPosition = _map[Player.RowPos, Player.ColPos - 1];
                if (Player.Tile.CentralPos.X <= nextPosition.Tile.Pos.X + nextPosition.Tile.Width)
                {
                    // Player.UpdateGridPosition();
                }
                break;
            case Direction.Up:
                nextPosition = _map[Player.RowPos - 1, Player.ColPos];
                if (Player.Tile.CentralPos.Y <= nextPosition.Tile.Pos.Y + nextPosition.Tile.Height)
                {
                    // Player.UpdateGridPosition();
                }
                break;
            case Direction.Right:
                nextPosition = _map[Player.RowPos, Player.ColPos + 1];
                if (Player.Tile.CentralPos.X >= nextPosition.Tile.Pos.X)
                {
                    // Player.UpdateGridPosition();
                }
                break;
        }
    }

    private void LoadPendingDirection()
    {
        switch (_pendingDirection)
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
    
    private void ChangeDirection(int movRow, int movCol)
    {
        if (!EvaluateObstacleOfPosition(movRow, movCol) && Player.Direction != _pendingDirection)
        {
            Player.Direction = _pendingDirection;
            _pendingDirection = Direction.None;

            int row = Player.RowPos;
            int col = Player.ColPos;

            switch (Player.Direction)
            {
                case Direction.Down:
                case Direction.Up:
                    float xPosition = _map[row, col].Tile.CentralPos.X;
                    Player.Tile.CentralPos = Player.Tile.CentralPos with { X = xPosition };
                    break;
                case Direction.Left:
                case Direction.Right:
                    float yPosition = _map[row, col].Tile.CentralPos.Y;
                    Player.Tile.CentralPos = Player.Tile.CentralPos with { Y = yPosition };
                    break;
            }
        }
    }

    /**
     * Evaluate if there is an obstacle in a position.
     * movRow : Movement in the rows based on the player position
     * movCol : Movement in the columns based on the player position
     */
    private bool EvaluateObstacleOfPosition(int movRow, int movCol)
    {
        int row = Player.RowPos + movRow;
        int col = Player.ColPos + movCol;
        return _map[row, col] is Obstacle;
    }
}