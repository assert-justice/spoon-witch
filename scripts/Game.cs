using Godot;
using System;
using System.Collections.Generic;

public partial class Game : Node
{
	TileMapLayer terrainMap;
	TileMapLayer tileMap;
	Player player;
	const int ghost = 0;
	const int grave = 1;
	const int knight = 2;
	const int sign = 3;
	const int plant = 4;
	List<Vector2I> grassCoords = [];
	List<Vector2I> bushCoords = [new(1,6), new(3,6)];
	public override void _Ready()
	{
		base._Ready();
		terrainMap = GetNode<TileMapLayer>("Terrain");
		tileMap = GetNode<TileMapLayer>("Tiles");
		player = GetNode<Player>("Player");
		for (int x = 0; x < 4; x++)
		{
			for (int y = 0; y < 4; y++)
			{
				grassCoords.Add(new(x, y + 12));
			}
		}
	}

	public void SetMap(WorldGen worldGen)
	{
		foreach (var biome in worldGen.Biomes)
		{
			foreach (var (coord, (terrain, tile)) in biome.Tiles)
			{
				terrainMap.SetCell(coord, 0, new((int)terrain - 1, 0));
				Vector2I atlasCoord = Vector2I.Zero;
				switch (tile)
				{
					case TileType.Bush:
						atlasCoord = bushCoords[Mathf.FloorToInt(GD.Randf() * bushCoords.Count)];
						tileMap.SetCell(coord, plant, atlasCoord);
						break;
					case TileType.Grass:
						atlasCoord = grassCoords[Mathf.FloorToInt(GD.Randf() * grassCoords.Count)];
						tileMap.SetCell(coord, plant, atlasCoord);
						break;
					case TileType.Grave:
						tileMap.SetCell(coord, grave, Vector2I.Zero);
						break;
					case TileType.Sign:
						tileMap.SetCell(coord, sign, Vector2I.Zero);
						break;
					case TileType.Ghost:
						tileMap.SetCell(coord, ghost, Vector2I.Zero);
						break;
					case TileType.Knight:
						tileMap.SetCell(coord, knight, Vector2I.Zero);
						break;
					default:
						break;
				}
			}
			foreach (var (coord, spawner) in biome.Spawners)
			{
				switch (spawner)
				{
					case SpawnerType.Player:
						player.Position = coord * 32 + Vector2.One * 0.5f;
						break;
					default:
						break;
				}
			}
		}
	}
}
