using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace Veilward.Configs
{
	public class VeilwardClientConfig : ModConfig
	{
		public override ConfigScope Mode => ConfigScope.ClientSide;

		[DefaultValue(true)]
		public bool ShowWeaveMeter { get; set; }

		[DefaultValue(false)]
		public bool ReducedWeaveParticles { get; set; }
	}
}
