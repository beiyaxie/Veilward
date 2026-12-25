using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Items.Materials
{
	public class ColossusStitch : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.maxStack = 999;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(silver: 20);
		}
	}
}
