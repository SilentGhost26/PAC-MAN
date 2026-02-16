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
        IsLocked = false;
        DoorPos = Map[data.DoorPosition[0], data.DoorPosition[1]].Tile.CentralPos;
    }
    

    public override void EvaluateGoal(GameContext context)
    {
        if (!IsPossibleEvaluateGoal())
        {
            return;
        }
        
        Player player = context.Player;
        PendingDirection = Goal.ProcessGoal(Direction, player.Tile.CentralPos, EvaluateObstacleOfPosition);
    }

    public override void Reset()
    {
        base.Reset();
        IsLocked = false;
        CanMove = true;
    }
}