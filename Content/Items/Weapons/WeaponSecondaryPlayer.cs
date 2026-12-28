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
		public int WardensLoombladeHeavyCooldown;
		public int NeedlefangRepeaterLanceCooldown;
		public int StarspindleStaffBurstCooldown;
		public int SummonCommandCooldown;
		public int UnravelersEndHeavyCooldown;
		public int LastThreadBowFanCooldown;
		public int UnwovenArbalestLanceCooldown;
		public int UnwovenCrownStaffBurstCooldown;
		public int ChoirbreakerBladeHarmonicCooldown;
		public int StitchworkCannonHeavyCooldown;
		public int OraclesSeveringFateCooldown;
		public int EchoingVolleyFanCooldown;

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
			if (WardensLoombladeHeavyCooldown > 0)
			{
				WardensLoombladeHeavyCooldown--;
			}
			if (NeedlefangRepeaterLanceCooldown > 0)
			{
				NeedlefangRepeaterLanceCooldown--;
			}
			if (StarspindleStaffBurstCooldown > 0)
			{
				StarspindleStaffBurstCooldown--;
			}
			if (SummonCommandCooldown > 0)
			{
				SummonCommandCooldown--;
			}
			if (UnravelersEndHeavyCooldown > 0)
			{
				UnravelersEndHeavyCooldown--;
			}
			if (LastThreadBowFanCooldown > 0)
			{
				LastThreadBowFanCooldown--;
			}
			if (UnwovenArbalestLanceCooldown > 0)
			{
				UnwovenArbalestLanceCooldown--;
			}
			if (UnwovenCrownStaffBurstCooldown > 0)
			{
				UnwovenCrownStaffBurstCooldown--;
			}
			if (ChoirbreakerBladeHarmonicCooldown > 0)
			{
				ChoirbreakerBladeHarmonicCooldown--;
			}
			if (StitchworkCannonHeavyCooldown > 0)
			{
				StitchworkCannonHeavyCooldown--;
			}
			if (OraclesSeveringFateCooldown > 0)
			{
				OraclesSeveringFateCooldown--;
			}
			if (EchoingVolleyFanCooldown > 0)
			{
				EchoingVolleyFanCooldown--;
			}
		}
	}
}
