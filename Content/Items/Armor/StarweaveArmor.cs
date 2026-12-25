using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Head)]
	public class StarweaveHood : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.defense = 34;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 8);
			Item.DamageType = DamageClass.Magic;
		}

		public override void UpdateEquip(Player player)
		{
			player.GetCritChance(DamageClass.Magic) += 7;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<StarSpindleCore>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Body)]
	public class StarweaveRobe : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 24;
			Item.height = 24;
			Item.defense = 46;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 8, silver: 50);
		}

		public override void UpdateEquip(Player player)
		{
			player.GetDamage(DamageClass.Magic) += 0.08f;
		}

		public override bool IsArmorSet(Item head, Item body, Item legs)
		{
			return head.type == ModContent.ItemType<StarweaveHood>() && body.type == Type && legs.type == ModContent.ItemType<StarweaveLeggings>();
		}

		public override void UpdateArmorSet(Player player)
		{
			player.setBonus = Language.GetTextValue("Mods.Veilward.Items.StarweaveRobe.SetBonus");
			player.GetDamage(DamageClass.Magic) += 0.12f;
			player.GetCritChance(DamageClass.Magic) += 8;
			player.statManaMax2 += 40;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<StarSpindleCore>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 6)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Legs)]
	public class StarweaveLeggings : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.defense = 38;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 8);
		}

		public override void UpdateEquip(Player player)
		{
			player.manaCost -= 0.08f;
			player.moveSpeed += 0.06f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<StarSpindleCore>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
