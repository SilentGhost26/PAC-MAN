using System;

namespace Capstone.Game.Models.db;

public class Score
{
    public int Id { get; set; }
    public int ScoreValue { get; set; }
    public string UserName { get; set; }
    public DateTime DateTime { get; set; }
}