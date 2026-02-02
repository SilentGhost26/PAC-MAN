using System.Numerics;
using Capstone.Game.Models.mapObjects;

namespace Capstone.Game.Models;

public class Hall : MapObject
{
    public Hall(Tile tile)
    {
        Tile = tile;
    }
}