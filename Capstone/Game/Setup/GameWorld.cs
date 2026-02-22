using System.Collections.Generic;
using Capstone.Game.services;
using Capstone.Game.Utils;
using Capstone.Presentation.Render;

namespace Capstone.Game.Setup;

public record GameWorld(
    GameEngine              Engine,
    GameContext             Context,
    List<MapObjectRender>   MapObjects,
    List<EntityRender>      Entities,
    List<PointRender>       Points
    );