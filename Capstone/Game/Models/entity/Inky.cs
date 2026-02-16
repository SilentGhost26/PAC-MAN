using System.Numerics;
using Capstone.Game.Data;
using Capstone.Game.enums;
using Capstone.Game.Models.mapObjects;
using Capstone.Game.Utils;

namespace Capstone.Game.Models.entity;

public class Inky : Enemy
{
    public Inky(MapObject[,] map, EnemyData data) : base(map, data)
    {
        State = EnemyState.Alive;
        IsLocked = true;
        
        
        DoorPos = Map[data.DoorPosition[0], data.DoorPosition[1]].Tile.CentralPos;
    }

    public override void EvaluateGoal(GameContext context)
    {
        if (!IsPossibleEvaluateGoal())
        {
            return;
        }
        
        Vector2 playerPos = context.Player.Tile.CentralPos;
        Vector2 blinkyPos = context.Blinky.Tile.CentralPos;

        float xPos = blinkyPos.X - playerPos.X;
        float yPos = blinkyPos.Y - playerPos.Y;

        Vector2 goal = new Vector2(playerPos.X - xPos, playerPos.Y - yPos);

        PendingDirection = Goal.ProcessGoal(Direction, goal, EvaluateObstacleOfPosition);
    }
    
    public override void Reset()
    {
        base.Reset();
        IsLocked = true;
        CanMove = false;
    }
}