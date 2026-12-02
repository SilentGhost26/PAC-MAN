# PAC-MAN

This project is a Pac-Man–style desktop maze game built as a university capstone project. Guide the player through the maze, collect pellets and power-ups, and avoid four ghosts with different movement strategies. The game tracks your score and remaining lives, and you can save your score to a local leaderboard.

![Gameplay showing the maze, ghosts, score, and remaining lives](docs/inGame.png)

## Key features

- [MVVM architecture with Avalonia UI](#how-mvvm-is-used).
- [Four ghosts with distinct movement strategies](#movement-strategies).
- [Configurable levels using JSON and CSV files](#level-creation).
- [Local leaderboard with SQLite persistence](#scores-and-leaderboard).
- [Event-driven gameplay](#how-mvvm-is-used) and [collision detection](#collisions-and-scoring).
- [Power-ups](#using-power-ups), [scoring, and life management](#collisions-and-scoring).
- [Background music, sound effects, and a main-menu sound toggle](#music-and-sound-effects).
- [Pause, resume, restart, and exit controls](#pause-and-game-state).
- [Replay the maze after clearing it and carry your score forward](#level-creation).
- [Keyboard controls with queued turns](#running-the-game-and-controls).

## Technologies

| Technology | Role |
| --- | --- |
| C# and .NET 10 | Application and game logic |
| Avalonia UI and AXAML | Desktop views, the game canvas, and data binding |
| CommunityToolkit.Mvvm | Observable properties and commands for the view models |
| Microsoft.Data.Sqlite and SQLite | Local storage for player names and scores |
| LibVLCSharp | Background music and sound effects |
| JSON and CSV | Level settings and maze layout |

## Architecture

The application is organized into desktop views, view models, gameplay logic, rendering, and local persistence.

| Area | Responsibility |
| --- | --- |
| `Views/` | Defines the main menu, game screen, and leaderboard. The game view forwards keyboard input to its view model. |
| `ViewModels/` | Manages screen state and navigation. The game view model drives the game loop and connects gameplay events to the UI and audio. |
| `Game/` | Loads level data, builds the game world, and handles movement, ghost behavior, collisions, and scoring. The score service uses a repository to access SQLite. |
| `Presentation/` | Adapts maze tiles, characters, and collectibles into objects the game view can display. |

### How MVVM is used

The **Model** holds the gameplay state and rules. The engine advances the simulation and raises events when the score or lives change, a collectible is eaten, or the game ends.

The **ViewModel** turns those events into observable properties and collections. For example, when the engine reports a score change, the game view model updates the score property that the game screen displays. It also exposes commands for actions such as pausing, restarting, and saving a score. The main window view model holds the active screen, and Avalonia's view locator selects its corresponding view.

The **View** defines the interface in AXAML and binds controls to those properties and commands. The game view forwards key presses to the view model, which passes directional requests to the engine.

## Level creation

Each level combines a CSV maze with a JSON configuration. The shipped level pairs [Map1.csv](Capstone/Game/Files/Maps/Map1.csv) with [level1.json](Capstone/Game/Files/levelData/level1.json).

1. **Lay out the maze in CSV.** Each cell represents a tile. Use `0` for a corridor, `1`–`6` for wall shapes, and `8` for the ghost house door.
2. **Configure the level in JSON.** Reference the CSV and define the player's starting tile, lives, speed, and size. Set the ghosts' starting conditions and specify collectible values and positions. Coordinates use zero-based `[row, column]` order.
3. **Generate collectibles from the layout.** The game places regular pellets on corridor tiles outside the configured exclusion areas. Designated tiles receive power-ups. The fruit has a configured location and can appear every 100 collectibles eaten while no fruit is already on the board.

The game loads `level1.json` when you select **Play**. Clearing the remaining collectibles unlocks **Continue**, which reloads the same maze's collectibles and keeps your score. To use a different level file, update which JSON file the game view model loads.

## Ghosts

### Initial configuration

Each ghost's JSON entry supplies its starting tile, return tile, house door tile, speed, size, and whether it starts inside the house and can move immediately. The game reads the entries in this order: Blinky, Pinky, Inky, Clyde. All four initially face left, as set by the ghost model.

### Release timing

| Ghost | Release in the shipped level |
| --- | --- |
| Blinky | Moves immediately and starts outside the house |
| Pinky | Starts moving after about 10 seconds of active play |
| Inky | Starts moving after about 20 seconds of active play |
| Clyde | Starts moving after about 30 seconds of active play |

The release timer starts when play begins and pauses with the game. Each interval releases the next waiting ghost, which then heads toward the house door. Losing a life restores the starting positions and restarts the release schedule.

### Movement strategies

For target-based movement, a ghost compares its available directions and chooses the next step that brings it closest to its target in straight-line distance. The decision checks for obstacles and excludes an immediate U-turn.

| Ghost | Strategy outside the house |
| --- | --- |
| **Blinky** | Targets the player's current position. |
| **Pinky** | Targets a tile four spaces ahead of the player. If that tile is outside the playable grid, Pinky targets the player directly. |
| **Inky** | Uses both the player and Blinky. Its target is the point opposite Blinky across the player's position. |
| **Clyde** | Chases the player within an eight-tile radius. Farther away, Clyde chooses randomly between the directions perpendicular to its current heading. |

A frightened ghost reverses when it enters that state, slows down, and attempts random turns. An eaten ghost heads back to its configured return tile, revives, and then makes for the house door.

## Collisions and scoring

Walls and the house door restrict movement through the maze. The door lets active ghosts leave the house and eaten ghosts return. For contact between the player, ghosts, and collectibles, the game checks whether their hitboxes overlap. Collectibles are checked before ghost contact, so a power-up can change the result of a collision during the same update.

- **Pellets and fruit** add points and disappear when collected. Fruit can also award an extra life, up to two extra lives per run.
- **Contact with a normal ghost** costs one life. If you have lives left, the characters return to their starting positions and you can keep playing. **If you lose your last life, you lose the game.** The current run ends and the Game Over menu appears.

![Game Over menu with Save and Exit, Restart, and Exit options](docs/game%20over.png)

### Using power-ups

Move over one of the four large pellets in the maze to activate a power-up. It awards 50 points and makes normal ghosts frightened for eight seconds. During that window, you can use the opening to clear nearby pellets safely or chase frightened ghosts for 200 points each. Collecting another power-up resets the eight-second timer. A ghost that has been eaten is harmless while returning to the house.

![Frightened blue ghosts and a fruit near the ghost house](docs/afraid.png)

## Music and sound effects

Background music plays during the game, and sound effects mark events such as collecting pellets, losing a life, earning an extra life, or clearing the maze. To turn both music and sound effects off or on before starting a game, select the speaker icon in the lower-right corner of the main menu.

![Main menu with Play, Scores, and the sound toggle in the lower-right corner](docs/mainMenu.png)

## Pause and game state

Press **Esc** or select the menu button during play to pause the game. Movement, gameplay timers, and background music stop until you resume. Select **Return** or press **Esc** again to resume from where you paused. You can also select **Restart** to start a fresh run, **Save and Exit** to record your current score, or **Exit** to go back to the main menu.

![Pause menu showing Return, Restart, Save and Exit, and Exit](docs/pause.png)

## Scores and leaderboard

Select **Save and Exit** from the pause or Game Over menu to save a positive score. Enter your name and select **Save**. The game stores your score, name, and date in a local SQLite database and returns you to the main menu.

![Save Your Score dialog with the current score and a name field](docs/saveScore.png)

Select **Scores** from the main menu to view up to five saved scores, ordered from highest to lowest. The leaderboard shows the player name and date alongside each score.

![Leaderboard showing a saved score, player name, and date](docs/scores.png)

## Running the game and controls

With the .NET 10 SDK installed, run these commands from the repository root. Start the game from the project folder so its relative paths can find the level, maze, audio, and score database.

```bash
# Enter the directory that contains Capstone.csproj.
cd Capstone

# Build and launch the desktop game from this directory.
dotnet run
```

| Input | Action |
| --- | --- |
| **Esc** | Start play after selecting **Play** or after a position reset. During play, toggle pause. |
| **Arrow keys** | Request an up, down, left, or right turn. The player turns when the requested direction is open. |
| **Menu button** | Open the pause menu during play. |

## Author

Luis Barajas
