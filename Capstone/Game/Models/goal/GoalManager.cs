using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Capstone.Game.enums;

namespace Capstone.Game.Models.goal;

public class GoalManager : IGoal
{
    
    private readonly Tile _enemyTile;
    private readonly double _mabObjectWidth;
    private readonly double _mapObjectHeight;
    private Direction _nextDirection;
    
    public GoalManager(Tile enemyTile, double width, double height, Direction reverseDirection)
    {
        _enemyTile = enemyTile;
        _mabObjectWidth = width;
        _mapObjectHeight = height;
        _nextDirection = reverseDirection;
    }
    
    public Direction ProcessGoal(Direction currentDirection, Vector2 goal, Func<int,int,bool> verifyObstacle)
    {
        Dictionary<Direction,double> possibleDirections = new();

        var directions = Enum.GetValues<Direction>().ToList();
        directions.ForEach(direction =>
        {
            if (direction != GetReverseDirection(currentDirection))
            {
                switch (direction)
                {
                    case Direction.Down:
                        if (!verifyObstacle(1, 0))
                        {
                            possibleDirections.Add(Direction.Down, EvaluateDistance(goal, 1, 0));
                        }
                        break;
                    case Direction.Right:
                        if (!verifyObstacle(0, 1))
                        {
                            possibleDirections.Add(Direction.Right, EvaluateDistance(goal, 0, 1));
                        }
                        break;
                    case Direction.Up:
                        if (!verifyObstacle(-1, 0))
                        {
                            possibleDirections.Add(Direction.Up, EvaluateDistance(goal, -1, 0));
                        }
                        break;
                    case Direction.Left:
                        if (!verifyObstacle(0, -1))
                        {
                            possibleDirections.Add(Direction.Left, EvaluateDistance(goal, 0, -1));
                        }
                        break;
                }
            }
        });
        // switch (currentDirection)
        // {
        //     case Direction.Left:
        //         if (!verifyObstacle(1, 0))
        //         {
        //             possibleDirections.Add(Direction.Down, EvaluateDistance(goal, 1, 0));
        //         }
        //         if (!verifyObstacle(-1, 0))
        //         {
        //             possibleDirections.Add(Direction.Up, EvaluateDistance(goal, -1, 0));
        //         }
        //         if (!verifyObstacle(0, -1))
        //         {
        //             possibleDirections.Add(Direction.Left, EvaluateDistance(goal, 0, -1));
        //         }
        //         break;
        //     case Direction.Right:
        //         if (!verifyObstacle(1, 0))
        //         {
        //             possibleDirections.Add(Direction.Down, EvaluateDistance(goal, 1, 0));
        //         }
        //         if (!verifyObstacle(0, 1))
        //         {
        //             possibleDirections.Add(Direction.Right, EvaluateDistance(goal, 0, 1));
        //         }
        //         if (!verifyObstacle(-1, 0))
        //         {
        //             possibleDirections.Add(Direction.Up, EvaluateDistance(goal, -1, 0));
        //         }
        //         break;
        //     case Direction.Up:
        //         if (!verifyObstacle(0, 1))
        //         {
        //             possibleDirections.Add(Direction.Right, EvaluateDistance(goal, 0, 1));
        //         }
        //         if (!verifyObstacle(-1, 0))
        //         {
        //             possibleDirections.Add(Direction.Up, EvaluateDistance(goal, -1, 0));
        //         }
        //         if (!verifyObstacle(0, -1))
        //         {
        //             possibleDirections.Add(Direction.Left, EvaluateDistance(goal, 0, -1));
        //         }
        //         break;
        //     case Direction.Down:
        //         if (!verifyObstacle(1, 0))
        //         {
        //             possibleDirections.Add(Direction.Down, EvaluateDistance(goal, 1, 0));
        //         }
        //         if (!verifyObstacle(0, 1))
        //         {
        //             possibleDirections.Add(Direction.Right, EvaluateDistance(goal, 0, 1));
        //         }
        //         if (!verifyObstacle(0, -1))
        //         {
        //             possibleDirections.Add(Direction.Left, EvaluateDistance(goal, 0, -1));
        //         }
        //         break;
        // }
        
        if (possibleDirections.Count > 0)
        {
            SelectShorterRoute(possibleDirections);
        }

        return _nextDirection;
    }

    /**
     * Select the shorter route of the possible directions
     * possibleDirections : Dictionary that contains the directions and the distance of the hall to the goal
     */
    private void SelectShorterRoute(Dictionary<Direction, double> possibleDirections)
    {
        KeyValuePair<Direction, double> shorter = possibleDirections.First();
        foreach (var possibleDirection in possibleDirections)
        {
            if (possibleDirection.Value < shorter.Value)
            {
                shorter = possibleDirection;
            }
        }
        _nextDirection = shorter.Key;
    }
    
    /**
     * Evaluate the distance of the enemy to the goal
     * goal : Goal to process
     * row : Quantity of rows to move
     * col : Quantity of cols to move
     */
    private double EvaluateDistance(Vector2 goal, int row, int col)
    {
        double posX = _enemyTile.CentralPos.X + _mabObjectWidth * col;
        double posY = _enemyTile.CentralPos.Y + _mapObjectHeight * row;
        double xValue = goal.X - posX;
        double yValue = goal.Y - posY;
        
        return Math.Sqrt(Math.Pow(xValue, 2) + Math.Pow(yValue, 2));
    }
    
    private Direction GetReverseDirection(Direction direction)
    {
        return direction switch
        {
            Direction.Down => Direction.Up,
            Direction.Up => Direction.Down,
            Direction.Left => Direction.Right,
            Direction.Right => Direction.Left,
            _ => Direction.None
        };
    }
}