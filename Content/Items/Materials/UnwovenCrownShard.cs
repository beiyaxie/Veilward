using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Items.Materials
{
	public class UnwovenCrownShard : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.maxStack = 999;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 2, silver: 80);
		}
	}
}
