using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Capstone.Game.Models;
using Capstone.Game.Models.entity;
using Capstone.Presentation.Utils;

namespace Capstone.Presentation.Render;

public class PlayerRender : EntityRender
{
    public Player Player { get; }
    private List<Bitmap> _frames;
    private int _frameCounter;
    private readonly DispatcherTimer _timer;
    private readonly string Path = "player/";

    public PlayerRender(Player player)
    {
        Player = player;
        X = player.Tile.Pos.X;
        Y = player.Tile.Pos.Y;
        Width = player.Tile.Width;
        Height = player.Tile.Height;
        RenderFrames();
        Image = _frames[0];
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        _timer.Tick += UpdateFrame;
    }

    public override void Update()
    {
        if (!_timer.IsEnabled)
        {
            _timer.Start();
        }
        X = Player.Tile.Pos.X;
        Y = Player.Tile.Pos.Y;
    }
    
    private void RenderFrames()
    {
        _frames = new List<Bitmap>
        {
            ImageLoader.LoadImage($"{Path}1.png"),
            ImageLoader.LoadImage($"{Path}2.png"),
            ImageLoader.LoadImage($"{Path}3.png")
        };
    }
    
    private void UpdateFrame(object? sender, EventArgs e)
    {
        Image = _frames[_frameCounter];
        _frameCounter++;
        if (_frameCounter >= 3)
        {
            _frameCounter = 0;
        }
    }
}