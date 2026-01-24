using System;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Capstone.Game.enums;
using Capstone.Game.services;
using Capstone.Models;

namespace Capstone.Views;

public partial class GameView : UserControl
{
    public GameView()
    {
        try
        {
            InitializeComponent();

            MapLoader loader = new MapLoader
            {
                Width = 16, Height = 16
            };
            Tile[,] map = loader.LoadMap("Game/Files/Maps/Map1.csv"); ;
            for (int i = 0; i < map.GetLength(0); i++)
            {
                for (int j = 0; j < map.GetLength(1); j++)
                {
                    Tile tile = map[i, j];
                    if (tile is Obstacle obstacle)
                    {
                        Rectangle rectangle = new Rectangle();
                        rectangle.Width = obstacle.Width;
                        rectangle.Height = obstacle.Height;

                        ImageBrush image = FindImage(obstacle.Type);
                        rectangle.Fill = image;
                        
                        Canvas.SetTop(rectangle, obstacle.Pos.Y);
                        Canvas.SetLeft(rectangle, obstacle.Pos.X);
                        GameScene.Children.Add(rectangle);
                    }
                    
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
        
    }

    private ImageBrush FindImage(WallType type)
    {
        string path = $"avares://Capstone/Assets/obstacles/{type}.png";
        
        Uri resourceUri = new Uri(path);
        Bitmap image = new Bitmap(AssetLoader.Open(resourceUri));
        ImageBrush obstacleImage = new ImageBrush();
        obstacleImage.Source = image;
        
        return obstacleImage;
    }
}