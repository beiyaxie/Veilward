using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Head)]
	public class UnravelerHood : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.defense = 36;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 9);
		}

		public override void UpdateEquip(Player player)
		{
			player.GetCritChance(DamageClass.Melee) += 6;
			player.GetCritChance(DamageClass.Ranged) += 6;
			player.GetCritChance(DamageClass.Magic) += 6;
			player.GetCritChance(DamageClass.Summon) += 6;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<TheFinalFray>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Body)]
	public class UnravelerRobe : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 24;
			Item.height = 24;
			Item.defense = 50;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 9, silver: 50);
		}

		public override void UpdateEquip(Player player)
		{
			player.GetDamage(DamageClass.Melee) += 0.08f;
			player.GetDamage(DamageClass.Ranged) += 0.08f;
			player.GetDamage(DamageClass.Magic) += 0.08f;
			player.GetDamage(DamageClass.Summon) += 0.08f;
		}

		public override bool IsArmorSet(Item head, Item body, Item legs)
		{
			return head.type == ModContent.ItemType<UnravelerHood>() && body.type == Type && legs.type == ModContent.ItemType<UnravelerLeggings>();
		}

		public override void UpdateArmorSet(Player player)
		{
			player.setBonus = Language.GetTextValue("Mods.Veilward.Items.UnravelerRobe.SetBonus");
			player.GetDamage(DamageClass.Melee) += 0.12f;
			player.GetDamage(DamageClass.Ranged) += 0.12f;
			player.GetDamage(DamageClass.Magic) += 0.12f;
			player.GetDamage(DamageClass.Summon) += 0.12f;
			player.statDefense += 8;
			player.endurance += 0.05f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<TheFinalFray>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 6)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Legs)]
	public class UnravelerLeggings : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.defense = 40;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 9);
		}

		public override void UpdateEquip(Player player)
		{
			player.moveSpeed += 0.08f;
			player.GetCritChance(DamageClass.Melee) += 3;
			player.GetCritChance(DamageClass.Ranged) += 3;
			player.GetCritChance(DamageClass.Magic) += 3;
			player.GetCritChance(DamageClass.Summon) += 3;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<TheFinalFray>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
