using Terraria;
using Terraria.ModLoader;

namespace Veilward.Content.Buffs
{
	public class Woven : ModBuff
	{
		public override void SetStaticDefaults()
		{
			Main.debuff[Type] = true;
			Main.buffNoSave[Type] = true;
		}
	}
}
