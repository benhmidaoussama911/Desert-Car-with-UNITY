# Desert Drive

A 3D off-road driving game made with Unity. Drive your truck across the desert, collect all 10 hidden cars as fast as you can, and don't fall into the lake.

**Play it on itch.io:** [add your game link here]

## Features

- Off-road driving across hills and dunes
- 10 collectible cars placed randomly each game
- Minimap that follows the truck
- Timer and best time
- Game over when you fall into water or off the map
- Main menu, engine sounds and background music

## Controls

| Key | Action |
| --- | --- |
| W / S or ↑ / ↓ | Drive forward / reverse |
| A / D or ← / → | Steer |
| Space | Brake |
| R | Restart after winning or losing |

## Built with

- Unity 6 (Universal Render Pipeline)
- C#
- TextMeshPro

## Main scripts

| Script | Role |
| --- | --- |
| `WheelCarController` | Driving, steering and stability |
| `CoinSpawner` | Places the collectible cars on the terrain |
| `Coin` | Detects when the truck collects a car |
| `GameManager` | Counter, timer, win and game over |
| `MinimapFollow` | Keeps the minimap camera above the truck |
| `EngineSound` | Blends idle and driving sounds |
| `MainMenu` | Start button |

## Run the project

1. Clone the repository.
2. Open the folder with Unity Hub, using Unity 6.
3. Open the `gamemenu` scene and press **Play**.

Some third-party asset packs may not be included in this repository. If objects are missing, import them into the project first.

## Author

Oussama Ben Hmida

## Credits

Third-party models, terrain textures and music belong to their respective authors. [List the asset names and authors here]
