using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Buffs;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Consumables
{
	public class MothswarmElixir : ModItem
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
			Item.buffType = ModContent.BuffType<MothswarmBuff>();
			Item.buffTime = 60 * 60 * 4;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 1, silver: 20);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.BottledWater, 1)
				.AddIngredient(ModContent.ItemType<MothAmber>(), 1)
				.AddIngredient(ModContent.ItemType<MothfallWing>(), 1)
				.AddTile(TileID.Bottles)
				.Register();
		}
	}

	public class LoomResonanceTonic : ModItem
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
			Item.buffType = ModContent.BuffType<LoomResonanceBuff>();
			Item.buffTime = 60 * 60 * 4;
			Item.rare = ItemRarityID.LightPurple;
			Item.value = Item.buyPrice(gold: 2);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.BottledWater, 1)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 1)
				.AddIngredient(ModContent.ItemType<ChoirShard>(), 1)
				.AddTile(TileID.Bottles)
				.Register();
		}
	}

	public class LastStandTonic : ModItem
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
			Item.buffType = ModContent.BuffType<LastStandBuff>();
			Item.buffTime = 60 * 60 * 4;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 2);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.BottledWater, 1)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 2)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 2)
				.AddTile(TileID.Bottles)
				.Register();
		}
	}

	public class ResonantCallTonic : ModItem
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
			Item.buffType = ModContent.BuffType<ResonantCallBuff>();
			Item.buffTime = 60 * 60 * 4;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 1, silver: 50);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.BottledWater, 1)
				.AddIngredient(ModContent.ItemType<MothAmber>(), 1)
				.AddIngredient(ModContent.ItemType<SilkstormSpool>(), 1)
				.AddTile(TileID.Bottles)
				.Register();
		}
	}

	public class EventFocusTonic : ModItem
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
			Item.buffType = ModContent.BuffType<EventFocusBuff>();
			Item.buffTime = 60 * 60 * 4;
			Item.rare = ItemRarityID.LightPurple;
			Item.value = Item.buyPrice(gold: 1, silver: 50);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.BottledWater, 1)
				.AddIngredient(ModContent.ItemType<Veilbloom>(), 2)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 1)
				.AddTile(TileID.Bottles)
				.Register();
		}
	}
}
