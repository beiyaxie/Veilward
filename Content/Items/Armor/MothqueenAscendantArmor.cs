using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Head)]
	public class MothqueenVisor : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.defense = 32;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 7);
			Item.DamageType = DamageClass.Ranged;
		}

		public override void UpdateEquip(Player player)
		{
			player.GetCritChance(DamageClass.Ranged) += 6;
			player.GetDamage(DamageClass.Ranged) += 0.04f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<MothqueenScale>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Head)]
	public class MothqueenCowl : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.defense = 28;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 7);
			Item.DamageType = DamageClass.Summon;
		}

		public override void UpdateEquip(Player player)
		{
			player.GetDamage(DamageClass.Summon) += 0.08f;
			player.maxMinions += 1;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<MothqueenScale>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Body)]
	public class MothqueenBreastplate : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 24;
			Item.height = 24;
			Item.defense = 44;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 7, silver: 50);
		}

		public override void UpdateEquip(Player player)
		{
			player.GetDamage(DamageClass.Ranged) += 0.05f;
			player.GetDamage(DamageClass.Summon) += 0.05f;
		}

		public override bool IsArmorSet(Item head, Item body, Item legs)
		{
			bool validHead = head.type == ModContent.ItemType<MothqueenVisor>() || head.type == ModContent.ItemType<MothqueenCowl>();
			return validHead && body.type == Type && legs.type == ModContent.ItemType<MothqueenGreaves>();
		}

		public override void UpdateArmorSet(Player player)
		{
			player.setBonus = Language.GetTextValue("Mods.Veilward.Items.MothqueenBreastplate.SetBonus");
			player.GetDamage(DamageClass.Ranged) += 0.10f;
			player.GetDamage(DamageClass.Summon) += 0.10f;
			player.moveSpeed += 0.10f;
			player.statDefense += 8;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<MothqueenScale>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 6)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Legs)]
	public class MothqueenGreaves : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.defense = 36;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 7);
		}

		public override void UpdateEquip(Player player)
		{
			player.moveSpeed += 0.08f;
			player.GetCritChance(DamageClass.Ranged) += 3;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<MothqueenScale>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
