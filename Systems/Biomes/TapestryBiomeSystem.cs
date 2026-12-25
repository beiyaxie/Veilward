using System;
using Terraria.ModLoader;
using Veilward.Content.Tiles;

namespace Veilward.Systems.Biomes
{
	public class TapestryBiomeSystem : ModSystem
	{
		public static int TapestryTileCount;

		public override void TileCountsAvailable(ReadOnlySpan<int> tileCounts)
		{
			TapestryTileCount =
				tileCounts[ModContent.TileType<TapestryStone>()] +
				tileCounts[ModContent.TileType<StarWeftOre>()] +
				tileCounts[ModContent.TileType<GreatLoomPillar>()] +
				tileCounts[ModContent.TileType<GreatLoomCore>()] +
				tileCounts[ModContent.TileType<TapestryBloom>()];
		}

		public override void OnWorldUnload()
		{
			TapestryTileCount = 0;
		}
	}
}
