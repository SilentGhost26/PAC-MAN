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
    private readonly DispatcherTimer _frameTimer;
    private readonly string _path = "player/";

    public PlayerRender(Player player)
    {
        Player = player;
        X = player.Tile.Pos.X;
        Y = player.Tile.Pos.Y;
        Width = player.Tile.Width;
        Height = player.Tile.Height;
        RenderFrames();
        Image = _frames[0];
        _frameTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        _frameTimer.Tick += UpdateFrame;
    }

    /**
     * Update the visual object in the view
     */
    public override void Update()
    {
        if (!_frameTimer.IsEnabled)
        {
            _frameTimer.Start();
        }
        X = Player.Tile.Pos.X;
        Y = Player.Tile.Pos.Y;
    }

    /**
     * Render all frames that could be needed during the game
     */
    private void RenderFrames()
    {
        _frames = new List<Bitmap>
        {
            ImageLoader.LoadImage($"{_path}1.png"),
            ImageLoader.LoadImage($"{_path}2.png"),
            ImageLoader.LoadImage($"{_path}3.png")
        };
    }
    
    /**
     * Change the frame based on the timer
     */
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