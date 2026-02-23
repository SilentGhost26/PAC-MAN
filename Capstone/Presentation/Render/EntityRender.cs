using System.Collections.Generic;
using Avalonia.Media.Imaging;
using Avalonia.Threading;

namespace Capstone.Presentation.Render;

public abstract class EntityRender : GameObject
{
    // Abstract method to update the visual object
    public abstract void Update();
}