using System;
using System.IO;
using System.Numerics;
using Capstone.Game.enums;
using Capstone.Game.Models;
using Capstone.Game.Models.mapObjects;

namespace Capstone.Game.services;

public class MapLoader
{
    public MapObject?[,] Map;
    public int Width = 16;
    public int Height = 16;
    private readonly string _dataPath = "Game/Files/Maps/";

    public MapLoader(string path)
    {
        _dataPath += $"{path}.csv";
    }
    
    /**
     * Load the mapObjects from a map file
     */
    public MapObject[,] LoadMap()
    {
        Vector2 position = new Vector2();
        position.X = 0;
        position.Y = 0;
        try
        {
            string[] lines = File.ReadAllLines(_dataPath);
            string[] columns = lines[0].Split(",");
            
            
            Map = new MapObject[lines.Length, columns.Length];
            
            for (int i = 0; i < lines.Length; i++)
            {
                string[] cols = lines[i].Split(",");
                for (int j = 0; j < cols.Length; j++)
                {
                    Map[i, j] = MakeMapObject(cols[j], position);
                    position.X += Width;
                }
                position.X = 0;
                position.Y += Height;
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        return Map;
    }

    /**
     * Create the instance of a mapObject based on the value of the file
     * value : Value from the map file
     * pos of the mapObject
     * return : A mapObject based on the value
     */
    private MapObject? MakeMapObject(string value, Vector2 pos)
    {
        Tile tile = new Tile(pos, Width, Height);
        return value switch
        {
            "1" => new Obstacle(tile, WallType.Horizontal),
            "2" => new Obstacle(tile, WallType.Vertical),
            "3" => new Obstacle(tile, WallType.CTLeft),
            "4" => new Obstacle(tile, WallType.CTRight),
            "5" => new Obstacle(tile, WallType.CBLeft),
            "6" => new Obstacle(tile, WallType.CBRight),
            "8" => new Obstacle(tile, WallType.Door),
            "0" => new Hall(tile),
            _ => null
        };
    }
}