using Terraria;
using Terraria.ModLoader;

namespace Veilward.Systems.Biomes
{
	public class TapestryBiome : ModBiome
	{
		public override SceneEffectPriority Priority => SceneEffectPriority.BiomeMedium;

		public override int Music => -1;

		public override bool IsBiomeActive(Player player)
		{
			return TapestryBiomeSystem.TapestryTileCount >= 60;
		}
	}
}
