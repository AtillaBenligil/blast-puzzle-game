# Dream Games Software Engineering Case Study

A level-based blast puzzle game built with Unity and C#.

## Requirements

- Unity **6000.3.10f1** (built-in render pipeline)
- No third-party packages. Animations use a small coroutine tween helper in `Assets/Scripts/Core/Tween.cs`.

## How to run

1. Open the project folder with Unity 6000.3.10f1.
2. Set the Game view to a portrait **9:16** aspect (for example 1125x2000).
3. Press Play. The game always starts from `MainScene`, whichever scene is open in the editor.

The layout is designed for 9:16. Wider Game views still show the full board, with extra space at the sides.

## Editor tools

Under the **Dream Games** menu:

- **Set Last Played Level...** sets the saved level (1–10, or "all levels finished").
- **Reset Progress To Level 1** resets the saved level.
- **Setup** rebuilds the sprite import settings, the `GameAssets` catalogue and both scenes from code (`Assets/Scripts/Editor/ProjectSetup.cs`). It is only needed if those assets must be regenerated.

## Project structure

```
Assets/
  Art/                 Sprites supplied with the case study
  Fonts/               Fredoka Bold (SIL Open Font License, see Fredoka-OFL.txt)
  Resources/
    Levels/            level_01.json ... level_10.json
    GameAssets.asset   Sprite catalogue used by gameplay code
  Scenes/              MainScene, LevelScene
  Scripts/
    Core/              Level data, saved progress, tweens, sprite catalogue
    Board/             Grid, rules, falling, explosions, shuffle, level flow
    Board/Items/       Item class hierarchy
    UI/                Main menu, HUD, fail popup, win celebration
    Editor/            Editor menu items and project setup
```

## Architecture

### Items

Everything on the board derives from `BoardItem`, which defines how an item reacts to a tap, takes damage, and whether it falls.

```
BoardItem (abstract)
├── CubeItem
├── SpecialItem (abstract)
│   ├── RocketItem
│   └── TntItem
└── ObstacleItem (abstract)
    ├── VaseItem
    ├── StoneItem
    └── ChaliceBoxItem   (2x2)
```

`LevelController` never checks an item's type. It calls `CanBeTapped()`, `OnTapped()` and `TakeDamage()`, and each class supplies its own behaviour. Adding an item type means adding one class and one line to the code-to-creator table in `ItemFactory`.

### One move

`LevelController.PlayMove` runs a move as a sequence:

1. Lock input and spend a move.
2. Run the tapped item's `OnTapped()` (blast, special item creation, explosion or combo).
3. Wait until `ExplosionSystem` reports that every chained explosion has finished.
4. `FallSystem.CollapseAndFill()` drops items and spawns new cubes.
5. Refresh hints, then check for a win, a loss, or a board that needs shuffling.

### Systems

| Class | Responsibility |
|---|---|
| `Board` | Grid storage and cell/position conversion. Holds no rules. |
| `MatchFinder` | Flood fill for cube groups and special item groups; hint refresh. |
| `FallSystem` | Gravity. Targets are decided on the grid first, then animated with coded acceleration. No physics or Animator is used. |
| `ExplosionSystem` | Rockets, TNT and the three combos, each as its own coroutine so chains can overlap. |
| `BoardShuffler` | Rearranges cubes when no valid move exists. |
| `GoalTracker` | Remaining goals; notifies the HUD. |
| `GameRules` | Group sizes, blast radii and other numeric rules in one place. |
| `LevelContext` | The services passed to every item, instead of singletons or a DI library. |

### Damage

Each blast or explosion is a `DamageSource` object. Items compare the reference to tell a repeated hit from the same source apart from a new one. This is how a vase takes at most one damage per blast and how a chalice box door takes exactly one damage per source.

## Design decisions where the brief leaves room

- **Falling waits for explosions.** Items fall once every explosion in a chain has finished.
- **TNT-Rocket combo.** Each of the six rockets is a separate damage source.
- **Chalice goal.** The goal counter shows chalices left across all boxes (four boxes show 40).
- **No valid move.** The cubes shuffle so the level can continue. Obstacles and special items stay in place. If no two cubes are adjacent, the level is failed.
- **Level progress.** The saved value is the current level; 11 means all levels are finished.
