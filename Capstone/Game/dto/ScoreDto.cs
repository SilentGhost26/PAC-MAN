using System;

namespace Capstone.Game.dto;

public class ScoreDto
{
    public int Id { get; set; }
    public int ScoreValue { get; set; }
    public string UserName { get; set; }
    public DateTime DateTime { get; set; }
}