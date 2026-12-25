using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Buffs
{
	public class LoomguardSentinelMinionBuff : ModBuff
	{
		public override void SetStaticDefaults()
		{
			Main.buffNoSave[Type] = true;
			Main.buffNoTimeDisplay[Type] = true;
			BuffID.Sets.TimeLeftDoesNotDecrease[Type] = true;
		}
	}
}
