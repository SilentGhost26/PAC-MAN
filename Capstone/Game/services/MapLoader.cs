using System;
using System.IO;
using System.Numerics;
using Capstone.Game.enums;
using Capstone.Game.Models;

namespace Capstone.Game.services;

public class MapLoader
{
    public Tile?[,] Map;
    public int Width = 16;
    public int Height = 16;
    private readonly string _dataPath = "Game/Files/Maps/";

    public MapLoader(string path)
    {
        _dataPath += $"{path}.csv";
    }
    
    public Tile[,] LoadMap()
    {
        Vector2 position = new Vector2();
        position.X = 0;
        position.Y = 0;
        try
        {
            string[] lines = File.ReadAllLines(_dataPath);
            string[] columns = lines[0].Split(",");
            
            
            Map = new Tile[lines.Length, columns.Length];
            
            for (int i = 0; i < lines.Length; i++)
            {
                string[] cols = lines[i].Split(",");
                for (int j = 0; j < cols.Length; j++)
                {
                    Map[i, j] = MakeTile(cols[j], position);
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

    private Tile? MakeTile(string value, Vector2 pos)
    {
        return value switch
        {
            "1" => new Obstacle(pos, Width, Height, WallType.Horizontal),
            "2" => new Obstacle(pos, Width, Height, WallType.Vertical),
            "3" => new Obstacle(pos, Width, Height, WallType.CTLeft),
            "4" => new Obstacle(pos, Width, Height, WallType.CTRight),
            "5" => new Obstacle(pos, Width, Height, WallType.CBLeft),
            "6" => new Obstacle(pos, Width, Height, WallType.CBRight),
            "0" => new Hall(pos, Width, Height),
            _ => null
        };
    }
}