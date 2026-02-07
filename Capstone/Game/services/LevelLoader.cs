using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Capstone.Game.Data;
using Capstone.Game.Models;
namespace Capstone.Game.services;


public class LevelLoader
{
    private readonly string _dataPath = "Game/Files/levelData/";
    public LevelData? LevelData { get; private set; }

    public LevelLoader(string level)
    {
        _dataPath += $"{level}.json";
        LoadLevelData();
    }
    
    /**
     * Load the level data of the level data file
     */
    private void LoadLevelData()
    {
        string jsonData = File.ReadAllText(_dataPath);
        LevelData = JsonSerializer.Deserialize<LevelData>(jsonData);
    }
    
}