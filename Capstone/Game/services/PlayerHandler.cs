using System.Numerics;
using Capstone.Game.Data;
using Capstone.Game.Models;

namespace Capstone.Game.services;

public class PlayerHandler
{
    public Player Player { get; private set; }
    private Tile[,] _map;

    public PlayerHandler(Tile[,] map, PlayerData data)
    {
        _map = map;
        InitializePlayer(data);
    }

    private void InitializePlayer(PlayerData data)
    {
        int rowPos = data.Position[0];
        int colPos = data.Position[1];
        Vector2 playerPos = _map[rowPos, colPos].CentralPos;
        Player = new Player( data.Size[0], data.Size[1], rowPos, colPos, data.Lives, data.Speed);
        Player.CentralPos = playerPos;
    }


}