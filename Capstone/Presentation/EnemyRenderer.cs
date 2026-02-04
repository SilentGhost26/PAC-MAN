using System;
using System.Collections.Generic;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Capstone.Game.Models;
using Capstone.Game.Models.entity;

namespace Capstone.Presentation;

public class EnemyRenderer
{
    public GameObject Enemy { get; set; }
    private List<Bitmap> _frames;
    private readonly DispatcherTimer _timer;
    private int _frameCounter;
    private readonly string Path = "phantoms/";
    public EnemyRenderer(Enemy enemy)
    {
        
        _timer = new DispatcherTimer();
        _timer.Interval = TimeSpan.FromMilliseconds(100);
        _timer.Tick += UpdateFrame;
        _frameCounter = 0;
        Path += enemy.Name;
        RenderFrames();
        Enemy = new GameObject(enemy.Tile.Pos.X, enemy.Tile.Pos.Y, enemy.Tile.Width, enemy.Tile.Height, _frames[0]);
    }

    private void UpdateFrame(object? sender, EventArgs e)
    {
        Enemy.Image = _frames[_frameCounter];
        _frameCounter++;
        if (_frameCounter >= 2)
        {
            _frameCounter = 0;
        }
    }

    private void RenderFrames()
    {
        _frames = new List<Bitmap>
        {
            ImageLoader.LoadImage($"{Path}/1.png"),
            ImageLoader.LoadImage($"{Path}/2.png"),
        };
    }

    public void Update(Enemy enemy)
    {
        if (!_timer.IsEnabled)
        {
            _timer.Start();
        }
        Enemy.X = enemy.Tile.Pos.X;
        Enemy.Y = enemy.Tile.Pos.Y;
    }
}