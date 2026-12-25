using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Systems.Biomes
{
	public class UnwovenDepthsBiome : ModBiome
	{
		public override SceneEffectPriority Priority => SceneEffectPriority.BiomeMedium;

		public override int Music => MusicID.Underground;

		public override bool IsBiomeActive(Player player)
		{
			return UnwovenDepthsBiomeSystem.UnwovenDepthsTileCount >= 60 && Main.hardMode;
		}
	}
}
