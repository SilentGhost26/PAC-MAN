using System;
using System.IO;
using System.Text.Json;
using Capstone.Game.Data;
namespace Capstone.Game.services;


public class LevelLoader
{
    private const string DataPath = "Game/Files/levelData/";
    /**
     * Load the level data of the level data file
     */
    public static LevelData LoadLevelData(string level)
    {
        string jsonData = File.ReadAllText($"{DataPath}{level}"); 
        var data = JsonSerializer.Deserialize<LevelData>(jsonData) 
                   ?? throw new InvalidOperationException($"The file {level} couldn't be found");
        return data;
    }
    
}