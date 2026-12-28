using Terraria;
using Terraria.ModLoader;

namespace Veilward.Content.Buffs
{
	public class MothswarmBuff : ModBuff
	{
	}

	public class LoomResonanceBuff : ModBuff
	{
	}

	public class LastStandBuff : ModBuff
	{
	}

	public class ResonantCallBuff : ModBuff
	{
	}

	public class EventFocusBuff : ModBuff
	{
	}

	public class HuntMarkBuff : ModBuff
	{
		public override void SetStaticDefaults()
		{
			Main.debuff[Type] = true;
		}
	}

	public class GuardOpeningBuff : ModBuff
	{
	}

	public class HuntMomentumBuff : ModBuff
	{
	}

	public class CommandersOrdersBuff : ModBuff
	{
	}
}
