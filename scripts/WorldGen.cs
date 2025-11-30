using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public enum TerrainType
{
	None,
	Turf,
	Snow,
	Water,
	Dirt,
	Sand,
	RedDirt,
}

public enum TileType
{
	None,
	Grass,
	Path,
	Tree,
	Bush,
	Grave,
	LillyPad,
	Knight,
	Sign,
	Ghost,
}

public enum SpawnerType
{
	Player,
	Knight,
	Sign,
	Ghost,
}

public enum BiomeType
{
	None,
	Grassland,
	Meadow,
	Forest,
	Lake,
	Ocean,
	Beach,
	Camp,
	Graveyard,
	Village,
	Farm,
	Grove,
}

public enum WeatherType
{
	Temperate,
	Snowy,
}

public class Biome
{
	public string Name = "[Default Biome Name]";
	public BiomeType Type = BiomeType.Grassland;
	public WeatherType Weather = WeatherType.Temperate;
	public Dictionary<Vector2I, Tuple<TerrainType, TileType>> Tiles = [];
	public Dictionary<Vector2I, SpawnerType> Spawners = [];
	List<Zone> Zones;
	WorldSettings Settings;
	public Biome(WorldSettings settings, List<Zone> zones)
	{
		Settings = settings;
		Zones = zones;
		Zone start = zones[0];
		Type = start.Type;
		if (Type == BiomeType.None) Type = BiomeType.Grassland;
		Weather = start.Weather;
		switch (Type)
		{
			case BiomeType.Ocean:
				Fill(TerrainType.Water);
				break;
			case BiomeType.Beach:
				Beach();
				break;
			case BiomeType.Camp:
				Camp();
				break;
			case BiomeType.Grove:
				Grove();
				break;
			case BiomeType.Lake:
				Lake();
				break;
			case BiomeType.Village:
				Village();
				break;
			case BiomeType.Farm:
				Farm();
				break;
			case BiomeType.Graveyard:
				Graveyard();
				break;
			case BiomeType.Meadow:
				Meadow();
				break;
			case BiomeType.Forest:
				Forest();
				break;
			case BiomeType.Grassland:
				Grassland();
				break;
			default:
				GD.PrintErr($"Unhandled biome type {Type}");
				break;
		}
	}
	void Fill(TerrainType terrainType, TileType tileType = TileType.None)
	{
		foreach (var zone in Zones)
		{
			foreach (var tile in zone.Tiles)
			{
				Tiles.Add(tile, new(terrainType, tileType));
			}
		}
	}
	List<Vector2I> GetEdges()
	{
		List<Vector2I> res = [];
		foreach (var pos in Tiles.Keys)
		{
			foreach (var n in WorldGen.GetAdj(pos))
			{
				if (!Tiles.ContainsKey(n))
				{
					res.Add(pos);
					break;
				}
			}
		}
		return res;
	}
	void Beach()
	{
		Fill(TerrainType.Sand);
		List<Vector2I> coords = [.. Tiles.Keys];
		int idx = Mathf.FloorToInt(GD.Randf() * coords.Count);
		Spawners.Add(coords[idx], SpawnerType.Player);
	}
	void Camp()
	{
		Fill(TerrainType.RedDirt);
		Tiles[Zones[0].FeaturePosition] = new(TerrainType.RedDirt, TileType.Knight);
	}
	void Grove()
	{
		Fill(TerrainType.Turf);
	}
	void Lake()
	{
		Fill(TerrainType.Water);
		foreach (var pos in GetEdges())
		{
			Tiles[pos] = new(TerrainType.Turf, TileType.None);
		}
		List<Vector2I> pads = [];
		foreach (var (pos, (terrain, _)) in Tiles)
		{
			if (terrain == TerrainType.Turf) continue;
			if (GD.Randf() < Settings.LillyPadChance)
			{
				pads.Add(pos);
			}
		}
		foreach (var pos in pads)
		{
			Tiles[pos] = new(TerrainType.Water, TileType.LillyPad);
		}
	}
	void Village()
	{
		Fill(TerrainType.Dirt);
		Tiles[Zones[0].FeaturePosition] = new(TerrainType.Dirt, TileType.Sign);
	}
	void Farm()
	{
		Fill(TerrainType.Dirt);
	}
	void Graveyard()
	{
		Fill(TerrainType.Dirt);
		var ghostCoord = Zones[0].FeaturePosition;
		Tiles[ghostCoord] = new(TerrainType.Dirt, TileType.Ghost);
		foreach (var coord in Tiles.Keys)
		{
			if (coord == ghostCoord) continue;
			if (GD.Randf() < 0.1f) Tiles[coord] = new(TerrainType.Dirt, TileType.Grave);
		}
	}
	void Meadow()
	{
		Fill(TerrainType.Turf);
	}
	void Forest()
	{
		Fill(TerrainType.Turf);
	}
	void Grassland()
	{
		Fill(TerrainType.Turf);
		foreach (var coord in Tiles.Keys)
		{
			if (GD.Randf() < 0.1f) Tiles[coord] = new(TerrainType.Turf, TileType.Grass);
			else if(GD.Randf() < 0.01f) Tiles[coord] = new(TerrainType.Turf, TileType.Bush);
		}
	}
}

public class Zone
{
	public BiomeType Type = BiomeType.None;
	public WeatherType Weather = WeatherType.Temperate;
	public Vector2I CellPosition = Vector2I.Zero;
	public Vector2I FeaturePosition = Vector2I.Zero;
	public HashSet<Vector2I> Tiles = [];
	public List<Vector2I> Neighbors = [];
	public Color DebugColor = Colors.Black;
	public override string ToString()
	{
		return $"Type: {Type}\nWeather: {Weather}\nCellPosition: {CellPosition}\nFeaturePosition: {FeaturePosition}\nNum Tiles: {Tiles.Count}\n";
	}
}

public class WorldSettings
{
	// The width of the world in cells.
	public int WorldWidth = 80;
	// The height of the world in cells.
	public int WorldHeight = 40;
	// The width (and height) of cells in tiles.
	public int CellWidth = 8;
	public int NumSmallCamps = 8;
	public int NumLargeCamps = 5;
	public int NumSmallVillages = 4;
	public int NumLargeVillages = 3;
	public int NumGroves = 9;
	public int SnowIterations = 3;
	public float SnowChance = 0.01f;
	public float SnowSpreadChance = 0.05f;
	public int LakeIterations = 5;
	public float LakeChance = 0.01f;
	public float LakeSpreadChance = 0.05f;
	public int ForestIterations = 3;
	public float ForestChance = 0.01f;
	public float ForestSpreadChance = 0.05f;
	public int MeadowIterations = 3;
	public float MeadowChance = 0.01f;
	public float MeadowSpreadChance = 0.05f;
	public float LillyPadChance = 0.01f;

}

public class WorldGen
{
	WorldSettings Settings;
	public List<Biome> Biomes = [];
	public Vector2I BossTile;
	public Dictionary<Vector2I, Zone> Zones;
	public WorldGen(WorldSettings settings)
	{
		Settings = settings;
		// Generate a world based on the given settings. World generation can fail if the algorithm cannot satisfy all the required biomes. It's possible for the map to be too small to contain them but given adequate space things should work fine. Favor larger, sparser maps for this reason.

		/* The algorithm used is Worley noise (thanks for the inspo Tantan).
		- Create a grid of cells. Each cell has a random point in it called the feature point.
		- For each tile in each cell determine the closest point or world edge.
		- The tile "belongs" to the zone around the feature point.
		- The zones should also know who their neighbors are. Should probably verify that they actually touch.
		- Given a list of zones we start to assign biome types.
		- All zones based on cells at the borders of the world are marked ocean.
		- Zones next to oceans are marked as beaches.
		- We start with the most specific and work to the most general.
		- Dot the map with groves. They should be pretty evenly distributed, not too close to beaches or each other.
		- Place village centers. Small villages will have an adjacent farm and may have a graveyard.
		- Large villages have a random number of village outskirts biomes. Those may have adjacent farms or graveyards.
		- Place camp centers. Larger camps have camp outskirts. Neither camps nor their outskirts can be adjacent to groves, villages, graveyards, or farms.
		- The largest camp is marked as the boss camp.
		- Mark zones around large camps as snowy.
		- Scan through unassigned zones. For each it has a small chance to be marked as snowy. If it's adjacent to a snowy biome this chance is higher. Do this for a couple rounds.
		- Perform a similar procedure to place lake biomes.
		- Do something similar for forests. They are more likely around camps and groves.
		- "Weld" adjacent biomes of the same type and weather together.
		- For each biome fill in details depending on its type.
		*/

		// Generate cells
		Dictionary<Vector2I, Vector2I> cells = new(settings.WorldHeight * settings.WorldWidth);
		for (int cx = 0; cx < settings.WorldWidth; cx++)
		{
			for (int cy = 0; cy < settings.WorldHeight; cy++)
			{
				int fx = Mathf.FloorToInt(GD.Randf() * settings.CellWidth);
				int fy = Mathf.FloorToInt(GD.Randf() * settings.CellWidth);
				cells.Add(new(cx, cy), new(fx, fy));
			}
		}
		Zones = GenZones(cells);
		Dictionary<Vector2I, Vector2I> zoneLookup = new(settings.WorldHeight * settings.WorldWidth * settings.CellWidth * settings.CellWidth);
		foreach (var zone in Zones.Values)
		{
			foreach (var tile in zone.Tiles)
			{
				zoneLookup[tile] = zone.CellPosition;
			}
		}
		// Find neighbors and assign oceans.
		foreach (var (cp, zone) in Zones)
		{
			bool isOcean = false;
			if (cp.X == 0 || cp.Y == 0 || cp.X == settings.WorldWidth - 1 || cp.Y == settings.WorldHeight - 1) isOcean = true;
			foreach (var tile in zone.Tiles)
			{
				foreach (var n in GetAdj(tile))
				{
					if (zoneLookup.TryGetValue(n, out Vector2I z))
					{
						if (z == cp) continue;
						else if (!zone.Neighbors.Contains(z)) zone.Neighbors.Add(z);
					}
					else isOcean = true;
				}
			}
			if (isOcean) zone.Type = BiomeType.Ocean;
		}
		// Assign beaches.
		foreach (var (cellPos, zone) in Zones)
		{
			if (zone.Type != BiomeType.None) continue;
			foreach (var cp in zone.Neighbors)
			{
				if (!Zones.TryGetValue(cp, out Zone value)) continue;
				else if (value.Type == BiomeType.Ocean) zone.Type = BiomeType.Beach;
			}
		}
		// Place groves
		var vectors = Zones.Values.AsEnumerable().
			Where(z => z.Type == BiomeType.None).
			Where(z =>
			{
				return !z.Neighbors.Select(cp => Zones[cp].Type).Any(t => t == BiomeType.Beach);
			}).
			Select(z => z.CellPosition).ToList();
		var segments = Segment(vectors, settings.NumGroves);
		List<Zone> groves = new(settings.NumGroves);
		while (groves.Count < settings.NumGroves)
		{
			int segIdx = Mathf.FloorToInt(GD.Randf() * segments.Count);
			var segment = segments[segIdx];
			if (segment.Count == 0) throw new Exception("Empty segment!");
			int zoneIdx = Mathf.FloorToInt(GD.Randf() * segment.Count);
			Vector2I cp = segment[zoneIdx];
			segment.RemoveAt(zoneIdx);
			if (Zones[cp].Neighbors.Select(p => Zones[p].Type).Any(t => t == BiomeType.Grove)) continue;
			segments.RemoveAt(segIdx);
			var z = Zones[cp];
			z.Type = BiomeType.Grove;
			groves.Add(z);
		}
		// Place Villages
		vectors = [.. Zones.Values.AsEnumerable().
			Where(z => z.Type == BiomeType.None).
			Select(z => z.CellPosition)];
		segments = Segment(vectors, settings.NumSmallVillages + settings.NumLargeVillages);
		List<Zone> villages = [];
		while (villages.Count < settings.NumSmallVillages + settings.NumLargeVillages)
		{
			int segIdx = Mathf.FloorToInt(GD.Randf() * segments.Count);
			var segment = segments[segIdx];
			if (segment.Count == 0) throw new Exception("Empty segment!");
			int zoneIdx = Mathf.FloorToInt(GD.Randf() * segment.Count);
			Vector2I cp = segment[zoneIdx];
			segment.RemoveAt(zoneIdx);
			var zone = Zones[cp];
			if (zone.Neighbors.Select(p => Zones[p].Type).Any(t => t == BiomeType.Village)) continue;
			segments.RemoveAt(segIdx);
			zone.Type = BiomeType.Village;
			villages.Add(zone);
		}
		villages.Sort((a, b) =>
		{
			int ac = a.Neighbors.Where(cp => Zones[cp].Type == BiomeType.None).Count();
			int bc = b.Neighbors.Where(cp => Zones[cp].Type == BiomeType.None).Count();
			return ac - bc;
		});
		List<Zone> smallVillages = villages.GetRange(0, settings.NumSmallVillages);
		List<Zone> largeVillages = villages.GetRange(settings.NumSmallVillages, settings.NumLargeVillages);
		// Fill out large villages
		foreach (var village in largeVillages)
		{
			List<Zone> neighborhood = [.. village.Neighbors.Select(cp => Zones[cp]).Where(z => z.Type == BiomeType.None && GD.Randf() < 0.5f)];
			HashSet<Vector2I> closed = [.. neighborhood.Select(z => z.CellPosition)];
			neighborhood.ForEach(z => z.Type = BiomeType.Village);
			HashSet<Vector2I> open = [];
			List<Zone> outskirts = [];
			foreach (var n in neighborhood)
			{
				foreach (var adj in n.Neighbors)
				{
					if (adj != village.CellPosition && !closed.Contains(adj) && !open.Contains(adj))
					{
						var zone = Zones[adj];
						if (zone.Type == BiomeType.None)
						{
							outskirts.Add(Zones[adj]);
							open.Add(adj);
						}
					}
				}
			}
			if (outskirts.Count < 3) throw new Exception("Not enough outskirts");
			int idx = Mathf.FloorToInt(GD.Randf() * outskirts.Count);
			Zone z = outskirts[idx];
			z.Type = BiomeType.Graveyard;
			foreach (var n in z.Neighbors)
			{
				if (open.Contains(n))
				{
					Zones[n].Type = BiomeType.Graveyard;
				}
			}
			//.ForEach(z => z.Type = BiomeType.Farm);
			foreach (var zone in outskirts.Where(z => z.Type == BiomeType.None && GD.Randf() < 0.66f))
			{
				zone.Type = BiomeType.Farm;
			}
		}
		// Fill out small villages
		foreach (var village in smallVillages)
		{
			var neighbors = village.Neighbors.Where(cp => Zones[cp].Type == BiomeType.None).Select(cp => Zones[cp]).ToList();
			if (neighbors.Count == 0)
			{
				GD.PrintErr("Small village did not have any empty neighboring cells!");
				continue;
			}
			// float graveyardChance = 0.5f; // Should probably be in settings or constants but idgaf.
			int idx = Mathf.FloorToInt(GD.Randf() * neighbors.Count);
			neighbors[idx].Type = BiomeType.Farm;
			neighbors.RemoveAt(idx);
			if (neighbors.Count > 0 /*&& GD.Randf() < graveyardChance*/)
			{
				idx = Mathf.FloorToInt(GD.Randf() * neighbors.Count);
				neighbors[idx].Type = BiomeType.Graveyard;
			}
		}
		// Place camps
		vectors = [.. Zones.Values.AsEnumerable().
			Where(z => z.Type == BiomeType.None).
			Where(z => z.Neighbors.All(n => Zones[n].Type == BiomeType.None)).
			Select(z => z.CellPosition)];
		segments = Segment(vectors, settings.NumSmallCamps + settings.NumLargeCamps);
		List<Zone> camps = [];
		while (camps.Count < settings.NumSmallCamps + settings.NumLargeCamps)
		{
			int segIdx = Mathf.FloorToInt(GD.Randf() * segments.Count);
			var segment = segments[segIdx];
			if (segment.Count == 0) throw new Exception("Empty segment!");
			int zoneIdx = Mathf.FloorToInt(GD.Randf() * segment.Count);
			Vector2I cp = segment[zoneIdx];
			segment.RemoveAt(zoneIdx);
			var zone = Zones[cp];
			if (zone.Neighbors.Select(p => Zones[p].Type).Any(t => t == BiomeType.Camp)) continue;
			segments.RemoveAt(segIdx);
			zone.Type = BiomeType.Camp;
			camps.Add(zone);
		}
		camps.Sort((a, b) =>
		{
			int ac = a.Neighbors.Where(cp => Zones[cp].Type == BiomeType.None).Count();
			int bc = b.Neighbors.Where(cp => Zones[cp].Type == BiomeType.None).Count();
			return ac - bc;
		});
		List<Zone> smallCamps = camps.GetRange(0, settings.NumSmallCamps);
		List<Zone> largeCamps = camps.GetRange(settings.NumSmallCamps, settings.NumLargeCamps);
		BossTile = largeCamps[^1].FeaturePosition;
		// Fill out large camps
		foreach (var camp in largeCamps)
		{
			var neighbors = camp.Neighbors.Where(cp => vectors.Contains(cp) && Zones[cp].Type == BiomeType.None).Select(cp => Zones[cp]).ToList();
			if (neighbors.Count == 0)
			{
				GD.PrintErr("Large camp did not have any empty neighboring cells!");
				continue;
			}
			neighbors.ForEach(n => n.Type = BiomeType.Camp);
			HashSet<Vector2I> outskirts = [];
			foreach (var n in neighbors)
			{
				foreach (var cp in n.Neighbors)
				{
					Zone zone = Zones[cp];
					if (zone.Type != BiomeType.None) continue;
					if (!vectors.Contains(cp)) continue;
					if (GD.Randf() >= 0.66f) continue;
					zone.Type = BiomeType.Camp;
					zone.Neighbors.ForEach(p => outskirts.Add(p));
				}
			}
			foreach (var cp in outskirts)
			{
				Zone zone = Zones[cp];
				if (zone.Type == BiomeType.None) zone.Weather = WeatherType.Snowy;
			}
		}
		// Make snow
		for (int i = 0; i < settings.SnowIterations; i++)
		{
			List<Zone> snowQueue = [];
			foreach (var zone in Zones.Values.Where(z => z.Type == BiomeType.None && z.Weather == WeatherType.Temperate))
			{
				float snowChance = zone.Neighbors.Select(cp => Zones[cp]).Any(z => z.Weather == WeatherType.Snowy) ? settings.SnowSpreadChance : settings.SnowChance;
				if (GD.Randf() < snowChance) snowQueue.Add(zone);
			}
			snowQueue.ForEach(z => z.Weather = WeatherType.Snowy);
		}
		foreach (var zone in Zones.Values.Where(z => z.Weather == WeatherType.Snowy))
		{
			if (!zone.Neighbors.Select(cp => Zones[cp]).Any(z => z.Weather == WeatherType.Snowy)) zone.Weather = WeatherType.Temperate;
		}
		// Place lakes
		for (int i = 0; i < settings.LakeIterations; i++)
		{
			List<Zone> lakeQueue = [];
			foreach (var zone in Zones.Values.Where(z => z.Type == BiomeType.None))
			{
				float lakeChance = zone.Neighbors.Select(cp => Zones[cp]).Any(z => z.Type == BiomeType.Lake) ? settings.LakeSpreadChance : settings.LakeChance;
				if (GD.Randf() < lakeChance) lakeQueue.Add(zone);
			}
			lakeQueue.ForEach(z => z.Type = BiomeType.Lake);
		}
		foreach (var zone in Zones.Values.Where(z => z.Type == BiomeType.Lake))
		{
			if (!zone.Neighbors.Select(cp => Zones[cp]).Any(z => z.Type == BiomeType.Lake)) zone.Type = BiomeType.None;
		}
		// Place forests
		for (int i = 0; i < settings.ForestIterations; i++)
		{
			List<Zone> forestQueue = [];
			foreach (var zone in Zones.Values.Where(z => z.Type == BiomeType.None))
			{
				float forestChance = zone.Neighbors.Select(cp => Zones[cp]).Any(z => z.Type == BiomeType.Forest || z.Type == BiomeType.Camp || z.Type == BiomeType.Grove) ? settings.ForestSpreadChance : settings.ForestChance;
				if (GD.Randf() < forestChance) forestQueue.Add(zone);
			}
			forestQueue.ForEach(z => z.Type = BiomeType.Forest);
		}
		foreach (var zone in Zones.Values.Where(z => z.Type == BiomeType.Forest))
		{
			if (!zone.Neighbors.Select(cp => Zones[cp]).Any(z => z.Type == BiomeType.Forest || z.Type == BiomeType.Camp || z.Type == BiomeType.Grove)) zone.Type = BiomeType.None;
		}
		// Place Meadows
		for (int i = 0; i < settings.MeadowIterations; i++)
		{
			List<Zone> meadowQueue = [];
			foreach (var zone in Zones.Values.Where(z => z.Type == BiomeType.None))
			{
				float meadowChance = zone.Neighbors.Select(cp => Zones[cp]).Any(z => z.Type == BiomeType.Meadow) ? settings.MeadowSpreadChance : settings.MeadowChance;
				if (GD.Randf() < meadowChance) meadowQueue.Add(zone);
			}
			meadowQueue.ForEach(z => z.Type = BiomeType.Meadow);
		}
		// "Weld" zones together into biomes.
		while(Zones.Count > 0)
		{
			foreach (var zone in Zones.Values)
			{
				var zs = ZoneBFS(zone);
				zs.ForEach(z => Zones.Remove(z.CellPosition));
				Biomes.Add(new(settings, zs));
				break;
			}
		}
		// foreach (var seg in segments)
		// {
		//     float h = GD.Randf();
		//     var color = Color.FromHsv(h, 1, 1);
		//     foreach (var cp in seg)
		//     {
		//         Zones[cp].DebugColor = color;
		//     }
		// }
	}

	List<Zone> ZoneBFS(Zone start)
	{
		List<Zone> res = [start];
		HashSet<Vector2I> closed = [start.CellPosition];
		HashSet<Vector2I> open = [.. start.Neighbors];
		while(open.Count > 0)
		{
			HashSet<Vector2I> nextOpen = [];
			foreach (var cp in open)
			{
				if (!Zones.ContainsKey(cp)) continue;
				Zone zone = Zones[cp];
				if (zone.Type != start.Type || zone.Weather != start.Weather) continue;
				closed.Add(cp);
				res.Add(zone);
				foreach (var n in zone.Neighbors)
				{
					if (closed.Contains(n) || open.Contains(n)) continue;
					nextOpen.Add(n);
				}
			}
			open = nextOpen;
		}
		return res;
	}

	Dictionary<Vector2I, Zone> GenZones(Dictionary<Vector2I, Vector2I> cells)
	{
		Dictionary<Vector2I, Zone> zones = [];
		foreach (var (cellPosition, featurePosition) in cells)
		{
			for (int x = 0; x < Settings.CellWidth; x++)
			{
				for (int y = 0; y < Settings.CellWidth; y++)
				{
					Vector2I tilePosition = new Vector2I(x, y) + cellPosition * Settings.CellWidth;
					var closestZonePosition = GetClosestCellPosition(cells, cellPosition, tilePosition);
					if (zones.TryGetValue(closestZonePosition, out Zone zone)) { }
					else
					{
						zone = new();
						zone.CellPosition = closestZonePosition;
						zone.FeaturePosition = featurePosition + closestZonePosition * Settings.CellWidth;
						zones.Add(closestZonePosition, zone);
					}
					zone.Tiles.Add(tilePosition);
				}
			}
		}
		return zones;
	}

	public static List<Vector2I> GetSelfAndAdj(Vector2I position)
	{
		List<Vector2I> res = [];
		for (int dx = -1; dx < 2; dx++)
		{
			for (int dy = -1; dy < 2; dy++)
			{
				res.Add(position + new Vector2I(dx, dy));
			}
		}
		return res;
	}
	public static List<Vector2I> GetAdj(Vector2I position)
	{
		List<Vector2I> res = [];
		for (int dx = -1; dx < 2; dx++)
		{
			for (int dy = -1; dy < 2; dy++)
			{
				if (dx == 0 && dy == 0) continue;
				res.Add(position + new Vector2I(dx, dy));
			}
		}
		return res;
	}

	Vector2I GetClosestCellPosition(Dictionary<Vector2I, Vector2I> cells, Vector2I cellPosition, Vector2I tilePosition)
	{
		float distance = int.MaxValue;
		Vector2I closest = Vector2I.Zero;
		var cellPositions = GetSelfAndAdj(cellPosition);
		foreach (var cp in cellPositions)
		{
			// if that cell doesn't exist (like it's off the map) then we skip it.
			if (!cells.ContainsKey(cp)) continue;
			// Todo: Experiment with manhattan distance? I guess?
			// Here fv is the feature point relative to its parent cell.
			Vector2I fp = cells[cp];
			// We need to translate fv into global tile coordinates.
			fp += cp * Settings.CellWidth;
			// Find distance from the tile to the feature point.
			float d = tilePosition.DistanceTo(fp);
			// int d = Math.Abs(tilePosition.X - fp.X) + Math.Abs(tilePosition.Y - fp.Y);
			if (d < distance)
			{
				distance = d;
				closest = cp;
			}
		}
		return closest;
	}
	
	static List<List<Vector2I>> Segment(List<Vector2I> vectors, int segments)
	{
		/* 
		Overcomplicated recursive binary split thingy.
		Basically we need to be able to evenly (ish) distribute points across a bunch of options.
		We want to avoid clumping. So we recursively subdivide the field of points into smaller segments of even size.
		*/
		if (segments > vectors.Count) throw new Exception("Not enough points for segments");
		if (segments <= 1) return [vectors];
		// Find the average position
		Vector2 avg = Vector2.Zero;
		foreach (var v in vectors)
		{
			avg += v;
		}
		avg /= vectors.Count;
		List<Vector2I> groupA = [];
		List<Vector2I> groupB = [];
		float angle = GD.Randf() * Mathf.Pi;
		foreach (var v in vectors)
		{
			Vector2 temp = v - avg;
			temp = temp.Rotated(angle);
			if (temp.X > 0) groupA.Add(v);
			else groupB.Add(v);
		}
		List<List<Vector2I>> res = [];
		foreach (var vs in Segment(groupA, Mathf.CeilToInt(segments * 0.5f)))
		{
			res.Add(vs);
		}
		foreach (var vs in Segment(groupB, Mathf.CeilToInt(segments * 0.5f)))
		{
			res.Add(vs);
		}
		return res;
	}
}
