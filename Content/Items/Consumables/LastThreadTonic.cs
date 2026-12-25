using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Items.Consumables
{
	public class LastThreadTonic : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 24;
			Item.maxStack = 30;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.DrinkLiquid;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.UseSound = SoundID.Item3;
			Item.healLife = 150;
			Item.healMana = 100;
			Item.potion = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 2);
		}
	}
}
