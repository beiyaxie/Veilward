using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Items.Materials
{
	public class TornTapestryPage : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 18;
			Item.height = 20;
			Item.maxStack = 99;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 2);
		}
	}
}
