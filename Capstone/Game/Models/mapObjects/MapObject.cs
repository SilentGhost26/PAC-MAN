namespace Capstone.Game.Models.mapObjects;

public abstract class MapObject
{
    protected MapObject(Tile tile)
    {
        Tile = tile;
    }

    public Tile Tile { get; set; }
}