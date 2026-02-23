using Capstone.Game.Data;
using Capstone.Game.Models.enums.extensions;
using Capstone.Game.Models.mapObjects;
using Capstone.Game.Utils;

namespace Capstone.Game.Models.entity;

public class Pinky : Enemy
{
    private const int Ratio = 4;
    
    public Pinky(MapObject[,] map, EnemyData data) : base(map, data)
    {
    }

    // Evaluate the goal's position by 4 tile ratios
    public override void EvaluateGoal(GameContext context)
    {
        if (!IsPossibleEvaluateGoal())
        {
            return;
        }
        
        Player player = context.Player;
        Tile goal = player.Tile;

        var offSet = player.Direction.GetOffSet();
        int rowMovement = offSet.Row * Ratio;
        int colMovement = offSet.Col * Ratio;

        goal = EvaluatePlayerDirection(player, rowMovement, colMovement);

        _pendingDirection = GoalManager.ProcessGoal(_direction, goal.CentralPos, EvaluateObstacleOfPosition);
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
}