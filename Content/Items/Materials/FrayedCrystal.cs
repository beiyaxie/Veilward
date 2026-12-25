using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Items.Materials
{
	public class FrayedCrystal : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 16;
			Item.height = 16;
			Item.maxStack = 999;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.buyPrice(silver: 2);
		}
	}
}
