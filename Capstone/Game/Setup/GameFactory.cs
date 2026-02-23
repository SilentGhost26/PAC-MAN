using System.Collections.Generic;
using System.Linq;
using Capstone.Game.Data;
using Capstone.Game.Models;
using Capstone.Game.Models.entity;
using Capstone.Game.services;
using Capstone.Game.Utils;
using Capstone.Presentation.Render;
using Capstone.Presentation.Renderer;

namespace Capstone.Game.Setup;

public static class GameFactory
{
    /**
     * Build the game world
     * return : a record of gameWorld
     */
    public static GameWorld Build(LevelData data)
    {
        var map = new MapLoader().LoadMap(data.Map);
        
        var player = new Player(map, data.Player);
        var blinky = new Blinky(map, data.Enemies[0]);
        var pinky  = new Pinky(map,  data.Enemies[1]);
        var inky   = new Inky(map,   data.Enemies[2]);
        var clyde  = new Clyde(map,  data.Enemies[3]);
        
        var enemyHandler = new EnemyHandler();
        enemyHandler.AddEnemy(blinky);
        enemyHandler.AddEnemy(pinky);
        enemyHandler.AddEnemy(inky);
        enemyHandler.AddEnemy(clyde);
        
        var context = new GameContext(player, blinky);
        var pointHandler = new PointHandler();
        var pointList    = pointHandler.LoadPoints(map, data.Points);
        var engine = new GameEngine(player, enemyHandler, pointHandler, context);
        var mapObjects = new MapRenderer().RenderMap(map);
        var entities = new List<EntityRender> { new PlayerRender(player) };
        entities.AddRange(enemyHandler.Enemies.Select(e => (EntityRender)new EnemyRender(e)));
        var points = pointList.Select(p => new PointRender(p)).ToList();

        return new GameWorld(engine, context, mapObjects, entities, points);
    }
}