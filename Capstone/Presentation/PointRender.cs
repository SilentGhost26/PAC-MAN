using Avalonia;
using Avalonia.Media.Imaging;
using Capstone.Game.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using Point = Capstone.Game.Models.Point;

namespace Capstone.Presentation;

public partial class PointRender : ObservableObject, ICollidable
{
    public Point Point { get; }
    public float X => Point.Tile.Pos.X;
    public float Y => Point.Tile.Pos.Y;
    public float Width => Point.Tile.Width;
    public float Height => Point.Tile.Height;
    [ObservableProperty] private Bitmap _image;
    

    public PointRender(Point point)
    {
        Point = point;
        Image = ImageLoader.LoadImage($"point/point.png");
        OnPropertyChanged(nameof(X));
        OnPropertyChanged(nameof(Y));
        OnPropertyChanged(nameof(Width));
        OnPropertyChanged(nameof(Height));
    }

    public Rect GetBounds() => new Rect(X, Y, Width, Height);

    public bool CollidesWith(ICollidable collidable)
    {
        return GetBounds().Intersects(collidable.GetBounds());
    }
}