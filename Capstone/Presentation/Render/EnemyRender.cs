using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Capstone.Game.Models;
using Capstone.Game.Models.entity;

namespace Capstone.Presentation.Render;

public class EnemyRender : GameObject, ICollidable
{
    public Enemy Enemy { get; }
    private List<Bitmap> _frames;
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
        RenderFrames();
        Image = _frames[0];
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        _timer.Tick += UpdateFrame;
        
    }
    
    private void RenderFrames()
    {
        _frames = new List<Bitmap>
        {
            ImageLoader.LoadImage($"{Path}/1.png"),
            ImageLoader.LoadImage($"{Path}/2.png")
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
        Image = _frames[_frameCounter];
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