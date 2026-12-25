using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Systems.Biomes
{
	public class TapestryBiome : ModBiome
	{
		public override SceneEffectPriority Priority => SceneEffectPriority.BiomeMedium;

		public override int Music => MusicID.Space;

		public override bool IsBiomeActive(Player player)
		{
			return TapestryBiomeSystem.TapestryTileCount >= 60;
		}
	}
}
