using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Items.Vanity
{
	[AutoloadEquip(EquipType.Head)]
	public class SpindleWraithBossMask : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.vanity = true;
			Item.rare = ItemRarityID.LightPurple;
			Item.value = Item.buyPrice(gold: 2);
		}
	}
}
