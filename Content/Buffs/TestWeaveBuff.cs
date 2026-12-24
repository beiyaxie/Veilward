using Terraria;
using Terraria.ModLoader;
using Veilward.Players;

namespace Veilward.Content.Buffs
{
	public class TestWeaveBuff : ModBuff
	{
		public override void Update(Player player, ref int buffIndex)
		{
			player.GetModPlayer<VeilwardPlayer>().TestWeaveBuffActive = true;
			player.lifeRegen += 1;
		}
	}
}
