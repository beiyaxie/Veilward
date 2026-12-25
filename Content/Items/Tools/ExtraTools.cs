using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Tools
{
	public class StarWeftLure : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 18;
			Item.height = 18;
			Item.maxStack = 999;
			Item.bait = 55;
			Item.rare = ItemRarityID.LightPurple;
			Item.value = Item.buyPrice(silver: 10);
		}

		public override void AddRecipes()
		{
			CreateRecipe(4)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 1)
				.AddIngredient(ModContent.ItemType<TapestryThread>(), 1)
				.AddTile(TileID.Loom)
				.Register();
		}
	}

	public class StarforgedPickaxe : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 40;
			Item.height = 40;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 10;
			Item.useTime = 10;
			Item.autoReuse = true;
			Item.damage = 85;
			Item.DamageType = DamageClass.Melee;
			Item.pick = 230;
			Item.knockBack = 6f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 20);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<StarWeft>(), 8)
				.AddIngredient(ModContent.ItemType<SpoolsteelBar>(), 4)
				.AddIngredient(ModContent.ItemType<LoomCore>(), 1)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class StarforgedHammer : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 40;
			Item.height = 40;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 14;
			Item.useTime = 14;
			Item.autoReuse = true;
			Item.damage = 90;
			Item.DamageType = DamageClass.Melee;
			Item.hammer = 115;
			Item.axe = 110;
			Item.knockBack = 8f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 20);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<StarWeft>(), 8)
				.AddIngredient(ModContent.ItemType<SpoolsteelBar>(), 4)
				.AddIngredient(ModContent.ItemType<LoomCore>(), 1)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
