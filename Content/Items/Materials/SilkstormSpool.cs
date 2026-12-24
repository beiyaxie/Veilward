using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Items.Materials
{
	public class SilkstormSpool : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 16;
			Item.height = 16;
			Item.maxStack = 999;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(silver: 2);
		}
	}
}
