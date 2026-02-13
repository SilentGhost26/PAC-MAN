using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Capstone.Game.enums;
using Capstone.Game.Models;
using Capstone.Game.Models.entity;
using Capstone.Presentation.Utils;

namespace Capstone.Presentation.Render;

public class EnemyRender : GameObject, ICollidable
{
    public Enemy Enemy { get; }
    
    private Dictionary<EnemyState, Dictionary<Direction, List<Bitmap>>> _frames;
    private int _frameCounter;
    private readonly DispatcherTimer _timer;
    private readonly string Path = "phantoms/";

    public EnemyRender(Enemy enemy)
    {
        Enemy = enemy;
        X = enemy.Tile.Pos.X;
        Y = enemy.Tile.Pos.Y;
        Width = enemy.Tile.Width;
        Height = enemy.Tile.Height;
        Path += enemy.Name;
        _frames = new Dictionary<EnemyState, Dictionary<Direction, List<Bitmap>>>();
        RenderFrames();
        Image = _frames[EnemyState.Alive][Direction.Left][0];
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        _timer.Tick += UpdateFrame;
        
    }
    
    private void RenderFrames()
    {
       var  normalFrames = new Dictionary<Direction, List<Bitmap>>();
        normalFrames.Add(Direction.Left, LoadFrames($"{Path}/left"));
        normalFrames.Add(Direction.Down, LoadFrames($"{Path}/down")); 
        normalFrames.Add(Direction.Right, LoadFrames($"{Path}/right"));
        normalFrames.Add(Direction.Up, LoadFrames($"{Path}/up"));

        var afraidFrames = new Dictionary<Direction, List<Bitmap>>();
        var died = LoadFrames("phantoms/scared");
        afraidFrames.Add(Direction.Left, died);
        afraidFrames.Add(Direction.Down, died);
        afraidFrames.Add(Direction.Right, died);
        afraidFrames.Add(Direction.Up, died);
        
        var deadFrames = new Dictionary<Direction, List<Bitmap>>();
        deadFrames.Add(Direction.Left, new List<Bitmap> {ImageLoader.LoadImage("phantoms/eye-left.png")});
        deadFrames.Add(Direction.Down, new List<Bitmap> {ImageLoader.LoadImage("phantoms/eye-down.png")});
        deadFrames.Add(Direction.Right, new List<Bitmap> {ImageLoader.LoadImage("phantoms/eye-right.png")});
        deadFrames.Add(Direction.Up, new List<Bitmap> {ImageLoader.LoadImage("phantoms/eye-up.png")});
        
        _frames.Add(EnemyState.Alive, normalFrames);
        _frames.Add(EnemyState.Scared, afraidFrames);
        _frames.Add(EnemyState.Dead, deadFrames);
    }

    private List<Bitmap> LoadFrames(string path)
    {
        return new List<Bitmap>
        {
            ImageLoader.LoadImage($"{path}1.png"),
            ImageLoader.LoadImage($"{path}2.png"),
        };
    }
    
    public void Update()
    {
        if (!_timer.IsEnabled)
        {
            _timer.Start();
        }
        X = Enemy.Tile.Pos.X;
        Y = Enemy.Tile.Pos.Y;
    }

    public Rect GetBounds() 
    {
        float width = Width / 2;
        float height = Height / 2;
        float x = Enemy.Tile.CentralPos.X - width / 2;
        float y = Enemy.Tile.CentralPos.Y - height / 2;
        
        return new Rect(x, y, width, height);
    } 
    
    private void UpdateFrame(object? sender, EventArgs e)
    {
        var state = _frames.Any(d => d.Key == Enemy.State) ? Enemy.State : EnemyState.Alive;
        var images = _frames[state][Enemy.Direction];
        Image = images[_frameCounter];
        _frameCounter++;
        if (_frameCounter >= 2)
        {
            _frameCounter = 0;
        }
        OnPropertyChanged(nameof(Image));
    }
    
    public bool CollidesWith(ICollidable collidable)
    {
        return GetBounds().Intersects(collidable.GetBounds());
    }
}