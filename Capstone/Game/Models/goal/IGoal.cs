using System;
using System.Numerics;
using Capstone.Game.enums;
namespace Capstone.Game.Models.goal;

public interface IGoal
{
    /**
     * Evaluate the next direction to take based on the goal
     * currentDirection : Current direction of the enemy
     * pendingDirection : Pending direction of the enemy
     * goal : Goal to process
     * verifyObstacle : Func that verify if there is an obstacle based in a relative movement
     * return : The next direction to take
     */
    public Direction ProcessGoal(Direction currentDirection, Direction pendingDirection, Vector2 goal, Func<int,int,bool> verifyObstacle);
    
}
