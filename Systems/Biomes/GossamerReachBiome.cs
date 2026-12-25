using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Systems.Biomes
{
	public class GossamerReachBiome : ModBiome
	{
		public override SceneEffectPriority Priority => SceneEffectPriority.BiomeMedium;

		public override int Music => MusicID.OverworldDay;

		public override bool IsBiomeActive(Player player)
		{
			return GossamerReachBiomeSystem.GossamerReachTileCount >= 40;
		}
	}
}
