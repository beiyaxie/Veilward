using Terraria.ModLoader;

namespace Veilward.Content.Items.Weapons
{
	/// <summary>
	/// Cooldown storage for secondary-fire (right-click) weapon operations (9AE/9AF).
	/// </summary>
	public class WeaponSecondaryPlayer : ModPlayer
	{
		public int TensionWireDetonateCooldown;
		public int WardensWarpDetonateCooldown;
		public int SpindleVolleyBurstCooldown;

		public override void PostUpdateEquips()
		{
			if (TensionWireDetonateCooldown > 0)
			{
				TensionWireDetonateCooldown--;
			}
			if (WardensWarpDetonateCooldown > 0)
			{
				WardensWarpDetonateCooldown--;
			}
			if (SpindleVolleyBurstCooldown > 0)
			{
				SpindleVolleyBurstCooldown--;
			}
		}
	}
}
