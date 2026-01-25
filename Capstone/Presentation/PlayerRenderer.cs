using System.Collections.Generic;
using Avalonia.Media.Imaging;
using Capstone.Game.Models;

namespace Capstone.Presentation;

public class PlayerRenderer
{
    public GameObject Player { get; set; }
    private List<Bitmap> _frames;

    public PlayerRenderer(Player player)
    {
        RenderFrames();
        Player = new GameObject(player.Pos.X, player.Pos.Y, player.Width, player.Height, _frames[0]);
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
}