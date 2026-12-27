# LevelEditorTopDownShooter

A small level editor for top-down games, built with C# and WPF. I made it as a personal project to learn data binding and how WPF apps fit together.

<img width="818" height="667" alt="image" src="https://github.com/user-attachments/assets/fb9b6f2a-317c-4a0c-afff-450ee3802689" />

## Features

- 20 x 15 tile grid
- Click or drag to place walls and enemies, or erase tiles
- Only one player start allowed, so placing a new one moves it
- Undo and redo, with a whole drag counting as one step
- Clear the level, with a confirmation first
- Save and load levels as JSON files

## Level format

Each level is saved as rows of text, so you can read it or edit it by hand:

```json
{ "Columns": 5, "Rows": 3, "Map": ["#####", "#P.E#", "#####"] }
```

| Character | Tile |
|---|---|
| `#` | Wall |
| `E` | Enemy |
| `P` | Player start |
| `.` | Empty |

The example is shortened. The editor only loads 20 x 15 levels.

## How it works

- The grid is an `ItemsControl` with a `UniformGrid`, bound to a collection of tiles
- Each tile uses `INotifyPropertyChanged`, so changing its type updates the screen
- Undo and redo use two stacks, each holding lists of tile changes

## Running it

Open the solution in Visual Studio on Windows and press F5.
