using System.Numerics;
using Avalonia;
using Avalonia.Media;
using Capstone.Game.Data;
using Capstone.Game.Models.mapObjects;
using Capstone.Game.Utils;

namespace Capstone.Game.Models.entity;

public class Clyde : Enemy
{
    private const int Ratio = 8;
    
    public Clyde(MapObject[,] map, EnemyData data) : base(map, data)
    {
    }
    
    // Evaluate the goal's position if the player is near
    // If is far, will have a random direction
    public override void EvaluateGoal(GameContext context)
    {
        if (!IsPossibleEvaluateGoal())
        {
            return;
        }
        
        Player player = context.Player;
        double radius = Ratio * Map[0, 0].Tile.Width;
        var detectableSpace = new EllipseGeometry(new Rect(Tile.CentralPos.X - radius, Tile.CentralPos.Y - radius,
            radius * 2, radius * 2));
        
        Vector2 playerPos = player.Tile.CentralPos;
        var playerPoint = new Avalonia.Point(playerPos.X, playerPos.Y);
        
        if (detectableSpace.FillContains(playerPoint))
        {
            _pendingDirection = GoalManager.ProcessGoal(_direction, playerPos, EvaluateObstacleOfPosition);
        }
        else
        {
            _pendingDirection = GetRandomDirection();
        }
    }
}