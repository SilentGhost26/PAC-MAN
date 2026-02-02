using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Capstone.Game.Data;
using Capstone.Game.enums;
using Capstone.Game.Models.mapObjects;

namespace Capstone.Game.Models.entity;

public class Blinky : Enemy
{

    private readonly int[] _spawnPosition;
    
    public Blinky(MapObject[,] map, EnemyData data)
    {
        _map = map;
        RowPos = data.Position[0];
        ColPos = data.Position[1];
        Vector2 enemyPos = _map[RowPos, ColPos].Tile.CentralPos;
        Tile =  new Tile(enemyPos, data.Size[0], data.Size[1]);;
        Direction = Direction.Left;
        Speed = data.Speed;
        Tile.CentralPos = enemyPos;
        Tile.CentralPos = Tile.CentralPos with { X = _map[RowPos, ColPos].Tile.Pos.X };
        _spawnPosition = data.Position;
    }
    
    public override void Update()
    {
        LoadPendingDirection();
        EvaluateObstacleCollision();
        EvaluateGridPosition();
        Move();
    }

    public override void EvaluateGoal(Player player)
    {
        Dictionary<Direction,double> possibleDirections = new();
        
        if (IsScared || IsDead)
        {
            return;
        }

        if (Direction != Direction.Up && EvaluateObstacleOfPosition(1, 0))
        {
            possibleDirections.Add(Direction.Down, EvaluateDistance(player, 1, 0));
        }
        if (Direction != Direction.Left && EvaluateObstacleOfPosition(0, 1))
        {
            possibleDirections.Add(Direction.Right, EvaluateDistance(player, 0, 1));
        }
        if (Direction != Direction.Down && EvaluateObstacleOfPosition(-1, 0))
        {
            possibleDirections.Add(Direction.Up, EvaluateDistance(player, -1, 0));
        }
        if (Direction != Direction.Right && EvaluateObstacleOfPosition(0, -1))
        {
            possibleDirections.Add(Direction.Left, EvaluateDistance(player, 0, -1));
        }

        KeyValuePair<Direction, double> shorter = possibleDirections.First();
        
        foreach (var possibleDirection in possibleDirections)
        {
            if (possibleDirection.Value < shorter.Value)
            {
                shorter = possibleDirection;
            }
        }

        PendingDirection = shorter.Key;
    }

    private double EvaluateDistance(Player player, int row, int col)
    {
        int xValue = player.RowPos - RowPos + row;
        int yValue = player.ColPos - ColPos + col;

        return Math.Sqrt(xValue * xValue + yValue * yValue);
    }
    
    private void Move()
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

}