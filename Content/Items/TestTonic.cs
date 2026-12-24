using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Buffs;

namespace Veilward.Content.Items
{
	public class TestTonic : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 16;
			Item.height = 16;
			Item.useStyle = ItemUseStyleID.DrinkLong;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.useTurn = true;
			Item.consumable = true;
			Item.maxStack = 30;
			Item.buffType = ModContent.BuffType<TestWeaveBuff>();
			Item.buffTime = 600;
			Item.UseSound = SoundID.Item3;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 10);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.BottledWater, 1)
				.AddIngredient(ItemID.Daybloom, 1)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}
}
