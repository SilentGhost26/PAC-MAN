using Capstone.Game.Data;
using Capstone.Game.enums;
using Capstone.Game.Models.mapObjects;
using Capstone.Game.Utils;

namespace Capstone.Game.Models.entity;

public class Pinky : Enemy
{
    public Pinky(MapObject[,] map, EnemyData data) : base(map, data)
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
        
        Player player = context.Player;
        Tile goal = player.Tile;
        switch (player.Direction)
        {
            case Direction.Down:
                goal = EvaluatePlayerDirection(player, 4, 0);
                break;
            case Direction.Left:
                goal = EvaluatePlayerDirection(player, 0, -4);
                break;
            case Direction.Up:
                goal = EvaluatePlayerDirection(player, -4, 0);
                break;
            case Direction.Right:
                goal = EvaluatePlayerDirection(player, 0, 4);
                break;
        }

        PendingDirection = Goal.ProcessGoal(Direction, goal.CentralPos, EvaluateObstacleOfPosition);
    }
    
    /* Evaluate the direction of the player to determinate what tile take
     * player : the player object
     * movRow : Relative movement in the rows
     * movCol : Relative movement in the columns
     */
    private Tile EvaluatePlayerDirection(Player player, int movRow, int movCol)
    {
        int row = player.RowPos;
        int col = player.ColPos;
        if (player.VerifyLimits(movRow, movCol))
        {
            return Map[row + movRow, col + movCol].Tile;
        }

        return player.Tile;
    }
    
    public override void Reset()
    {
        base.Reset();
        IsLocked = true;
        CanMove = false;
    }
}