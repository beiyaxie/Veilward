using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Consumables
{
	public class GossamerSalve : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 24;
			Item.maxStack = 30;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.DrinkLiquid;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.UseSound = SoundID.Item3;
			Item.healLife = 80;
			Item.potion = true;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 50);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.BottledWater, 1)
				.AddIngredient(ModContent.ItemType<Veilbloom>(), 2)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 1)
				.AddTile(TileID.Bottles)
				.Register();
		}
	}

	public class TapestryElixir : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 24;
			Item.maxStack = 30;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.DrinkLiquid;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.UseSound = SoundID.Item3;
			Item.healLife = 180;
			Item.potion = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 2);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.BottledWater, 1)
				.AddIngredient(ModContent.ItemType<Veilbloom>(), 2)
				.AddIngredient(ModContent.ItemType<TapestryThread>(), 1)
				.AddTile(TileID.Bottles)
				.Register();
		}
	}

	public class MothlightBrew : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 24;
			Item.maxStack = 30;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.DrinkLiquid;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.UseSound = SoundID.Item3;
			Item.buffType = BuffID.Ironskin;
			Item.buffTime = 60 * 60 * 4;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 60);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.BottledWater, 1)
				.AddIngredient(ModContent.ItemType<Veilbloom>(), 1)
				.AddIngredient(ModContent.ItemType<MothAmber>(), 1)
				.AddTile(TileID.Bottles)
				.Register();
		}
	}

	public class SilkstepDraught : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 24;
			Item.maxStack = 30;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.DrinkLiquid;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.UseSound = SoundID.Item3;
			Item.buffType = BuffID.Swiftness;
			Item.buffTime = 60 * 60 * 4;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 60);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.BottledWater, 1)
				.AddIngredient(ModContent.ItemType<Veilbloom>(), 1)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 1)
				.AddTile(TileID.Bottles)
				.Register();
		}
	}

	public class StitchworkTonic : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 24;
			Item.maxStack = 30;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.DrinkLiquid;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.UseSound = SoundID.Item3;
			Item.buffType = BuffID.Endurance;
			Item.buffTime = 60 * 60 * 4;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(silver: 80);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.BottledWater, 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 2)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 1)
				.AddTile(TileID.Bottles)
				.Register();
		}
	}

	public class FrayedWrathPotion : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 24;
			Item.maxStack = 30;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.DrinkLiquid;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.UseSound = SoundID.Item3;
			Item.buffType = BuffID.Wrath;
			Item.buffTime = 60 * 60 * 4;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(silver: 90);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.BottledWater, 1)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 1)
				.AddIngredient(ModContent.ItemType<Veilbloom>(), 1)
				.AddTile(TileID.Bottles)
				.Register();
		}
	}

	public class LoomragePotion : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 24;
			Item.maxStack = 30;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.DrinkLiquid;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.UseSound = SoundID.Item3;
			Item.buffType = BuffID.Rage;
			Item.buffTime = 60 * 60 * 4;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(silver: 90);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.BottledWater, 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 2)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 1)
				.AddTile(TileID.Bottles)
				.Register();
		}
	}

	public class StarweaveElixir : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 24;
			Item.maxStack = 30;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.DrinkLiquid;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.UseSound = SoundID.Item3;
			Item.buffType = BuffID.MagicPower;
			Item.buffTime = 60 * 60 * 4;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(silver: 90);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.BottledWater, 1)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 1)
				.AddIngredient(ModContent.ItemType<TapestryThread>(), 1)
				.AddTile(TileID.Bottles)
				.Register();
		}
	}

	public class PrismManaTonic : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 24;
			Item.maxStack = 30;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.DrinkLiquid;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.UseSound = SoundID.Item3;
			Item.buffType = BuffID.ManaRegeneration;
			Item.buffTime = 60 * 60 * 4;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(silver: 80);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.BottledWater, 1)
				.AddIngredient(ModContent.ItemType<PrismThread>(), 1)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 1)
				.AddTile(TileID.Bottles)
				.Register();
		}
	}

	public class QuakeguardTonic : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 24;
			Item.maxStack = 30;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.DrinkLiquid;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.UseSound = SoundID.Item3;
			Item.buffType = BuffID.Lifeforce;
			Item.buffTime = 60 * 60 * 4;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 1);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.BottledWater, 1)
				.AddIngredient(ModContent.ItemType<TapestryThread>(), 2)
				.AddIngredient(ModContent.ItemType<QuakeThread>(), 1)
				.AddTile(TileID.Bottles)
				.Register();
		}
	}

	public class StarfinderDraught : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 24;
			Item.maxStack = 30;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.DrinkLiquid;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.UseSound = SoundID.Item3;
			Item.buffType = BuffID.Spelunker;
			Item.buffTime = 60 * 60 * 4;
			Item.rare = ItemRarityID.LightPurple;
			Item.value = Item.buyPrice(silver: 80);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.BottledWater, 1)
				.AddIngredient(ModContent.ItemType<MothAmber>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 1)
				.AddTile(TileID.Bottles)
				.Register();
		}
	}

	public class WeftfeatherPotion : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 24;
			Item.maxStack = 30;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.DrinkLiquid;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.UseSound = SoundID.Item3;
			Item.buffType = BuffID.Featherfall;
			Item.buffTime = 60 * 60 * 4;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(silver: 80);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.BottledWater, 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 1)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 1)
				.AddIngredient(ModContent.ItemType<MothfallWing>(), 1)
				.AddTile(TileID.Bottles)
				.Register();
		}
	}

	public class SummonersDraught : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 24;
			Item.maxStack = 30;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.DrinkLiquid;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.UseSound = SoundID.Item3;
			Item.buffType = BuffID.Summoning;
			Item.buffTime = 60 * 60 * 4;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(silver: 90);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.BottledWater, 1)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 1)
				.AddTile(TileID.Bottles)
				.Register();
		}
	}

	public class AmmoReserveTonic : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 24;
			Item.maxStack = 30;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.DrinkLiquid;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.UseSound = SoundID.Item3;
			Item.buffType = BuffID.AmmoReservation;
			Item.buffTime = 60 * 60 * 4;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(silver: 90);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.BottledWater, 1)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 1)
				.AddTile(TileID.Bottles)
				.Register();
		}
	}
}
