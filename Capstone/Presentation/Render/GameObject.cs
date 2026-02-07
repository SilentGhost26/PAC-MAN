using System;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Capstone.Presentation.Render;

public abstract partial class GameObject : ObservableObject
{
    [ObservableProperty] private float _x;
    [ObservableProperty] private float _y;
    [ObservableProperty] private float _width;
    [ObservableProperty] private float _height;
    [ObservableProperty] private Bitmap _image;
    
}