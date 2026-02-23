using System;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace Capstone.Presentation.Utils;

public static class ImageLoader
{
    /**
     * Search and load an image from the assets
     */
    public static Bitmap LoadImage(string imagePath)
    {
        string path = $"avares://Capstone/Assets/{imagePath}";
        Uri resourceUri = new Uri(path);
        return new Bitmap(AssetLoader.Open(resourceUri));
    }
}