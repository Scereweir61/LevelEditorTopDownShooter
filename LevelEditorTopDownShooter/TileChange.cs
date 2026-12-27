using System;
namespace LevelEditorTopDownShooter;

public record TileChange(Tile Tile, TileType OldType, TileType NewType);
