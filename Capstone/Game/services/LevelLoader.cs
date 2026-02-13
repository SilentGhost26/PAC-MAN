using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Capstone.Game.Data;
using Capstone.Game.Models;
namespace Capstone.Game.services;


public class LevelLoader
{
    private static LevelLoader _levelLoader;
    private const string _dataPath = "Game/Files/levelData/";

    public static LevelLoader GetLevelLoader()
    {
        if (_levelLoader == null)
        {
            _levelLoader = new LevelLoader();
        }

        return _levelLoader;
    }
    /**
     * Load the level data of the level data file
     */
    public LevelData? LoadLevelData(string level)
    {
        string jsonData = File.ReadAllText($"{_dataPath}{level}.json"); 
        return JsonSerializer.Deserialize<LevelData>(jsonData);
    }
    
}