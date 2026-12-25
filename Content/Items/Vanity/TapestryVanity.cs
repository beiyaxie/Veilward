using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Vanity
{
	[AutoloadEquip(EquipType.Head)]
	public class MothwhisperMask : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.vanity = true;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(gold: 1);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<GossamerCloth>(), 2)
				.AddIngredient(ModContent.ItemType<MothAmber>(), 1)
				.AddTile(TileID.Loom)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Body)]
	public class MothwhisperRobe : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 24;
			Item.height = 24;
			Item.vanity = true;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(gold: 1, silver: 50);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<GossamerCloth>(), 3)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 4)
				.AddTile(TileID.Loom)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Legs)]
	public class MothwhisperLeggings : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.vanity = true;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(gold: 1);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<GossamerCloth>(), 2)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 3)
				.AddTile(TileID.Loom)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Head)]
	public class LoomtenderMask : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.vanity = true;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 2);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<GossamerCloth>(), 3)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 2)
				.AddTile(TileID.Loom)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Body)]
	public class LoomtenderRobe : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 24;
			Item.height = 24;
			Item.vanity = true;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 2, silver: 50);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<GossamerCloth>(), 4)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 3)
				.AddTile(TileID.Loom)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Legs)]
	public class LoomtenderLeggings : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.vanity = true;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 2);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<GossamerCloth>(), 3)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 2)
				.AddTile(TileID.Loom)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Head)]
	public class StarweaverHood : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.vanity = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 3);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<StarwovenCloth>(), 3)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 2)
				.AddTile(TileID.Loom)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Body)]
	public class StarweaverRobe : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 24;
			Item.height = 24;
			Item.vanity = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 3, silver: 50);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<StarwovenCloth>(), 4)
				.AddIngredient(ModContent.ItemType<TapestryThread>(), 3)
				.AddTile(TileID.Loom)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Legs)]
	public class StarweaverLeggings : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.vanity = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 3);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<StarwovenCloth>(), 3)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 2)
				.AddTile(TileID.Loom)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Head)]
	public class TrialboundMask : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.vanity = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 5);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<TrialThread>(), 4)
				.AddIngredient(ModContent.ItemType<StarwovenCloth>(), 2)
				.AddIngredient(ModContent.ItemType<QuakeThread>(), 1)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Body)]
	public class TrialboundBreastplate : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 24;
			Item.height = 24;
			Item.vanity = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 5, silver: 50);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<TrialThread>(), 5)
				.AddIngredient(ModContent.ItemType<StarwovenCloth>(), 3)
				.AddIngredient(ModContent.ItemType<QuakeThread>(), 1)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Legs)]
	public class TrialboundGreaves : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.vanity = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 5);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<TrialThread>(), 4)
				.AddIngredient(ModContent.ItemType<StarwovenCloth>(), 2)
				.AddIngredient(ModContent.ItemType<QuakeThread>(), 1)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
