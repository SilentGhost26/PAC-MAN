using System;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Capstone.Presentation;

public partial class GameObject : ObservableObject
{
    [ObservableProperty] private float _x;
    [ObservableProperty] public float _y;
    [ObservableProperty] public float _width;
    [ObservableProperty] public float _height;
    [ObservableProperty] public Bitmap _image;

    public GameObject()
    {
        
    }

    public GameObject(float x, float y, float width, float height, Bitmap image)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
        Image = image;
    }
}