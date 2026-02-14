using System;
using System.Numerics;
using Avalonia;
using Avalonia.Media;
using Capstone.Game.Data;
using Capstone.Game.enums;
using Capstone.Game.Models.mapObjects;
using Capstone.Game.Utils;

namespace Capstone.Game.Models.entity;

public class Clyde : Enemy
{
    
    public Clyde(MapObject[,] map, EnemyData data) : base(map, data)
    {
        State = EnemyState.Alive;
    }

    public override void EvaluateGoal(GameContext context)
    {
        if (LastDecisionRow == RowPos && LastDecisionCol == ColPos)
        {
            return;
        }
        
        if (State == EnemyState.Scared)
        {
            PendingDirection = GetRandomDirection();
            return;
        }
        
        Player player = context.Player;
        double radius = 8 * Map[0, 0].Tile.Width;
        var detectableSpace = new EllipseGeometry(new Rect(Tile.CentralPos.X - radius, Tile.CentralPos.Y - radius,
            radius * 2, radius * 2));
        Vector2 playerPos = player.Tile.CentralPos;
        var playerPoint = new Avalonia.Point(playerPos.X, playerPos.Y);
        
        if (detectableSpace.FillContains(playerPoint))
        {
            PendingDirection = Goal.ProcessGoal(Direction, PendingDirection, playerPos, EvaluateObstacleOfPosition);
        }
        else
        {
            PendingDirection = GetRandomDirection();
        }

    }
    

    public override void Update(float deltaTime)
    {
        ReleaseTimer += deltaTime;
        Update();
    }
}