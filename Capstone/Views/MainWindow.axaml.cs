using Avalonia.Controls;
using LibVLCSharp.Shared;

namespace Capstone.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Core.Initialize();
    }
}