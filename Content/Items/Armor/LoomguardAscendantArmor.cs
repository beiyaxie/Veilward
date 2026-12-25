using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Head)]
	public class AscendantHelm : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.defense = 30;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 6);
			Item.DamageType = DamageClass.Melee;
		}

		public override void UpdateEquip(Player player)
		{
			player.GetCritChance(DamageClass.Melee) += 6;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<AscendantLoomcore>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Body)]
	public class AscendantBreastplate : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 24;
			Item.height = 24;
			Item.defense = 42;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 7);
		}

		public override void UpdateEquip(Player player)
		{
			player.GetDamage(DamageClass.Melee) += 0.08f;
		}

		public override bool IsArmorSet(Item head, Item body, Item legs)
		{
			return head.type == ModContent.ItemType<AscendantHelm>() && body.type == Type && legs.type == ModContent.ItemType<AscendantGreaves>();
		}

		public override void UpdateArmorSet(Player player)
		{
			player.setBonus = Language.GetTextValue("Mods.Veilward.Items.AscendantBreastplate.SetBonus");
			player.statDefense += 10;
			player.endurance += 0.07f;
			player.GetDamage(DamageClass.Melee) += 0.10f;
			player.GetAttackSpeed(DamageClass.Melee) += 0.08f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<AscendantLoomcore>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 6)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Legs)]
	public class AscendantGreaves : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.defense = 34;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 6);
		}

		public override void UpdateEquip(Player player)
		{
			player.moveSpeed += 0.08f;
			player.GetCritChance(DamageClass.Melee) += 3;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<AscendantLoomcore>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
