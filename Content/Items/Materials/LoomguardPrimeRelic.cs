using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Items.Materials
{
	public class LoomguardPrimeRelic : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 22;
			Item.maxStack = 99;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 3);
		}
	}
}
