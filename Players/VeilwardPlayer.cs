using Terraria.ModLoader;

namespace Veilward.Players
{
	public class VeilwardPlayer : ModPlayer
	{
		public bool TestWeaveBuffActive { get; set; }

		public override void ResetEffects()
		{
			TestWeaveBuffActive = false;
		}
	}
}
