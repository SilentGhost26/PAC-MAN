using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Capstone.Game.Models.entity;
using Capstone.Game.Models.enums;
using Capstone.Presentation.Utils;

namespace Capstone.Presentation.Render;

public class EnemyRender : EntityRender
{
    public Enemy Enemy { get; }
    
    private Dictionary<EnemyState, Dictionary<Direction, List<Bitmap>>> _frames; // Contains the different frames of the enemy in its different states and directions
    private int _frameCounter;
    private readonly DispatcherTimer _frameTimer;
    private readonly string _path = "phantoms/";

    public EnemyRender(Enemy enemy)
    {
        Enemy = enemy;
        X = enemy.Tile.Pos.X;
        Y = enemy.Tile.Pos.Y;
        Width = enemy.Tile.Width;
        Height = enemy.Tile.Height;
        _path += enemy.Name;
        _frames = new Dictionary<EnemyState, Dictionary<Direction, List<Bitmap>>>();
        RenderFrames();
        Image = _frames[EnemyState.Alive][Direction.Left][0];
        _frameTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        _frameTimer.Tick += UpdateFrame;
    }
    
    /**
     * Render all frames that could be needed during the game
     */
    private void RenderFrames()
    {
       var  normalFrames = new Dictionary<Direction, List<Bitmap>>();
        normalFrames.Add(Direction.Left, LoadImages($"{_path}/left"));
        normalFrames.Add(Direction.Down, LoadImages($"{_path}/down")); 
        normalFrames.Add(Direction.Right, LoadImages($"{_path}/right"));
        normalFrames.Add(Direction.Up, LoadImages($"{_path}/up"));

        var afraidFrames = new Dictionary<Direction, List<Bitmap>>();
        var died = LoadImages("phantoms/scared");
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

    /**
     * Load the frames that are in pairs
     * return : A list of images
     */
    private List<Bitmap> LoadImages(string path)
    {
        return new List<Bitmap>
        {
            ImageLoader.LoadImage($"{path}1.png"),
            ImageLoader.LoadImage($"{path}2.png"),
        };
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
        X = Enemy.Tile.Pos.X;
        Y = Enemy.Tile.Pos.Y;
    }
    
    /**
     * Change the frame based on the timer
     */
    private void UpdateFrame(object? sender, EventArgs e)
    {
        var state = _frames.Any(d => d.Key == Enemy.State) ? Enemy.State : EnemyState.Alive;
        var images = _frames[state][Enemy.Direction];
        if (images.Count <= _frameCounter)
        {
            _frameCounter = 0;
        }
        Image = images[_frameCounter];
        _frameCounter++;
        if (_frameCounter >= images.Count)
        {
            _frameCounter = 0;
        }
        OnPropertyChanged(nameof(Image));
    }
}