using Avalonia;

namespace Capstone.Game.Models;

public interface ICollidable
{
    // Calculate the bounds of the collidable object
    public Rect GetBounds();
}