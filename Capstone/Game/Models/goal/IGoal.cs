using System;
using System.Numerics;
using Capstone.Game.enums;
namespace Capstone.Game.Models.goal;

public interface IGoal
{
    public Direction ProcessGoal(Direction currentDirection, Direction pendingDirection, Vector2 goal, Func<int,int,bool> verifyObstacle);
    
}
