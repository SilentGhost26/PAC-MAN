using System;
using System.Collections.Generic;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Capstone.Game.Models;
using Capstone.Game.Models.entity;

namespace Capstone.Presentation;

public class PlayerRenderer
{
    public GameObject Player { get; set; }
    private List<Bitmap> _frames;
    private readonly DispatcherTimer _timer;
    private int _frameCounter;

    public PlayerRenderer(Player player)
    {
        RenderFrames();
        Tile tile = player.Tile;
        Player = new GameObject(tile.Pos.X, tile.Pos.Y, tile.Width, tile.Height, _frames[0]);
        _timer = new DispatcherTimer();
        _timer.Interval = TimeSpan.FromMilliseconds(100);
        _timer.Tick += UpdateFrame;
        _frameCounter = 0;
    }

    private void UpdateFrame(object? sender, EventArgs e)
    {
        Player.Image = _frames[_frameCounter];
        _frameCounter++;
        if (_frameCounter >= 3)
        {
            _frameCounter = 0;
        }
    }

    private void RenderFrames()
    {
        _frames = new List<Bitmap>
        {
            ImageLoader.LoadImage("player/1.png"),
            ImageLoader.LoadImage("player/2.png"),
            ImageLoader.LoadImage("player/3.png")
        };
    }

    public void Update(Player player)
    {
        if (!_timer.IsEnabled)
        {
            _timer.Start();
        }

        Tile tile = player.Tile;
        Player.X = tile.Pos.X;
        Player.Y = tile.Pos.Y;
    }
}