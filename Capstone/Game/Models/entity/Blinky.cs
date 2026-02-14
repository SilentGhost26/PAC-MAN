using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Capstone.Game.Data;
using Capstone.Game.enums;
using Capstone.Game.Models.goal;
using Capstone.Game.Models.mapObjects;
using Capstone.Game.Utils;

namespace Capstone.Game.Models.entity;

public class Blinky : Enemy
{
    public Blinky(MapObject[,] map, EnemyData data) : base(map, data)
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
        PendingDirection = Goal.ProcessGoal(Direction, PendingDirection, player.Tile.CentralPos, EvaluateObstacleOfPosition);
    }

    public override void Update(float deltaTime)
    {
        ReleaseTimer += deltaTime;
        Update();
    }
}