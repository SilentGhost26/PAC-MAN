namespace Capstone.Game.Models;

public struct Offset(int row, int col)
{
    public int Row { get; set; } = row;
    public int Col { get; set; } = col;
}