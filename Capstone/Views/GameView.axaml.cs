using Avalonia.Controls;
using Avalonia.Input;
using Capstone.ViewModels;

namespace Capstone.Views;

public partial class GameView : UserControl
{
    public GameView()
    {
        InitializeComponent();
        AttachedToVisualTree += (_, _) => Focus();
    }

    private void InputElement_OnKeyDown(object? sender, KeyEventArgs e)
    {
        ((GameViewModel)this.DataContext).OnKeyPressed(e.Key);
    }
}