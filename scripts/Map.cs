using Godot;
using System;

public partial class Map : Control
{
    WorldGen World;
    int TileWidth = 1;

    public override void _Draw()
    {
        if (World == null) return;
        Vector2 size = Vector2.One * TileWidth;
        /*Color color = Colors.Black;
        foreach (var zone in World.Zones.Values)
        {
            switch (zone.Type)
            {
                case BiomeType.Ocean:
                    color = Colors.Blue;
                    break;
                case BiomeType.Beach:
                    color = Colors.Yellow;
                    break;
                case BiomeType.Grove:
                    color = Colors.DarkGreen;
                    break;
                case BiomeType.Village:
                    color = Colors.Brown;
                    break;
                case BiomeType.Farm:
                    color = Colors.SaddleBrown;
                    break;
                case BiomeType.Graveyard:
                    color = Colors.DarkGray;
                    break;
                case BiomeType.Camp:
                    color = Colors.Red;
                    break;
                case BiomeType.Lake:
                    color = Colors.Blue;
                    break;
                case BiomeType.Forest:
                    color = Colors.Green;
                    break;
                case BiomeType.Meadow:
                    color = Colors.Pink;
                    break;
                default:
                    color = zone.DebugColor;
                    // float h = GD.Randf();
                    // color = Color.FromHsv(h, 1, 1);
                    break;
            }
            // if(zone.Weather == WeatherType.Snowy)
            // {
            //     color = Colors.White;
            // }
            foreach (var tile in zone.Tiles)
            {
                Vector2 position = (Vector2)tile * TileWidth;
                DrawRect(new(position, size), color);
            }
            // break;
        }*/
        foreach (var biome in World.Biomes)
        {
            Color color = Colors.Black;
            foreach (var (pos, (terrainType, _)) in biome.Tiles)
            {
                switch (terrainType)
                {
                    case TerrainType.Water:
                        color = Colors.Blue;
                        break;
                    case TerrainType.Sand:
                        color = Colors.Yellow;
                        break;
                    case TerrainType.Dirt:
                        color = Colors.SaddleBrown;
                        break;
                    case TerrainType.RedDirt:
                        color = Colors.Brown;
                        break;
                    case TerrainType.Turf:
                        color = Colors.DarkGreen;
                        break;
                    default:
                        GD.PrintErr($"Unknown terrain type {terrainType}");
                        break;
                }
                Vector2 position = (Vector2)pos * TileWidth;
                DrawRect(new(position, size), color);
            }
        }
    }

    public void SetWorld(WorldGen world)
    {
        World = world;
        QueueRedraw();
    }
}
