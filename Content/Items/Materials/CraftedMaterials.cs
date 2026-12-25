using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Items.Materials
{
	public class SpoolsteelBar : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.maxStack = 999;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(silver: 40);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 2)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 1)
				.AddIngredient(ModContent.ItemType<MimicSpool>(), 1)
				.AddTile(TileID.Furnaces)
				.Register();
		}
	}

	public class GossamerCloth : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 18;
			Item.maxStack = 999;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 10);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 3)
				.AddTile(TileID.Loom)
				.Register();
		}
	}

	public class StarwovenCloth : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 18;
			Item.maxStack = 999;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(silver: 60);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<TapestryThread>(), 2)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 1)
				.AddTile(TileID.Loom)
				.Register();
		}
	}

	public class PrismThread : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 18;
			Item.height = 18;
			Item.maxStack = 999;
			Item.rare = ItemRarityID.LightPurple;
			Item.value = Item.buyPrice(silver: 25);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 2)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 1)
				.AddTile(TileID.Loom)
				.Register();
		}
	}
}
