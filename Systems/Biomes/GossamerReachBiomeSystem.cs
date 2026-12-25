using System;
using Terraria.ModLoader;
using Veilward.Content.Tiles;

namespace Veilward.Systems.Biomes
{
	public class GossamerReachBiomeSystem : ModSystem
	{
		public static int GossamerReachTileCount;

		public override void TileCountsAvailable(ReadOnlySpan<int> tileCounts)
		{
			GossamerReachTileCount =
				tileCounts[ModContent.TileType<GossamerGrass>()] +
				tileCounts[ModContent.TileType<Mothwood>()] +
				tileCounts[ModContent.TileType<MothwoodTree>()] +
				tileCounts[ModContent.TileType<GossamerLeaves>()] +
				tileCounts[ModContent.TileType<VeilbloomPlant>()] +
				tileCounts[ModContent.TileType<GossamerCocoon>()] +
				tileCounts[ModContent.TileType<MothlightNode>()];
		}

		public override void OnWorldUnload()
		{
			GossamerReachTileCount = 0;
		}
	}
}
