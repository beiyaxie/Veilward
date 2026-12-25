using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Items.Materials
{
	public class StitchboundPlate : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 18;
			Item.height = 18;
			Item.maxStack = 999;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(silver: 10);
		}
	}
}
