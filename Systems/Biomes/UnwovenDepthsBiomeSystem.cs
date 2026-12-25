using System;
using Terraria.ModLoader;
using Veilward.Content.Tiles;

namespace Veilward.Systems.Biomes
{
	public class UnwovenDepthsBiomeSystem : ModSystem
	{
		public static int UnwovenDepthsTileCount;

		public override void TileCountsAvailable(ReadOnlySpan<int> tileCounts)
		{
			UnwovenDepthsTileCount =
				tileCounts[ModContent.TileType<UnwovenStone>()] +
				tileCounts[ModContent.TileType<SpoolstoneOre>()] +
				tileCounts[ModContent.TileType<FrayedCrystalOre>()];
		}

		public override void OnWorldUnload()
		{
			UnwovenDepthsTileCount = 0;
		}
	}
}
