using System;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace Capstone.Models;

public class GameObject
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Width { get; set; }
    public float Height { get; set; }
    public Bitmap Image { get; set; }

    public GameObject(float x, float y, float width, float height, string imagePath)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
        string path = $"avares://Capstone/Assets/{imagePath}.png";
        
        Uri resourceUri = new Uri(path);
        Image = new Bitmap(AssetLoader.Open(resourceUri));
    }
}