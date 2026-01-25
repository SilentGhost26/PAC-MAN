using System;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace Capstone.Presentation;

public class GameObject
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Width { get; set; }
    public float Height { get; set; }
    public Bitmap Image { get; set; }

    public GameObject(float x, float y, float width, float height, Bitmap image)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
        Image = image;
    }
}