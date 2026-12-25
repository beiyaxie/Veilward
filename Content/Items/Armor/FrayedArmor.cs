using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Head)]
	public class FrayedMask : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.defense = 16;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 3);
			Item.DamageType = DamageClass.Magic;
		}

		public override void UpdateEquip(Player player)
		{
			player.GetCritChance(DamageClass.Magic) += 4;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<ChoirShard>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 3)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 2)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Head)]
	public class FrayedCirclet : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.defense = 14;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 3);
			Item.DamageType = DamageClass.Summon;
		}

		public override void UpdateEquip(Player player)
		{
			player.GetDamage(DamageClass.Summon) += 0.04f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<ChoirShard>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 3)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 2)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Body)]
	public class FrayedRobe : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 24;
			Item.height = 24;
			Item.defense = 22;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 3, silver: 50);
		}

		public override void UpdateEquip(Player player)
		{
			player.GetDamage(DamageClass.Magic) += 0.05f;
			player.GetDamage(DamageClass.Summon) += 0.05f;
		}

		public override bool IsArmorSet(Item head, Item body, Item legs)
		{
			bool validHead = head.type == ModContent.ItemType<FrayedMask>() || head.type == ModContent.ItemType<FrayedCirclet>();
			return validHead && body.type == Type && legs.type == ModContent.ItemType<FrayedLeggings>();
		}

		public override void UpdateArmorSet(Player player)
		{
			player.setBonus = Language.GetTextValue("Mods.Veilward.Items.FrayedRobe.SetBonus");
			player.GetDamage(DamageClass.Magic) += 0.08f;
			player.GetDamage(DamageClass.Summon) += 0.08f;
			player.GetCritChance(DamageClass.Magic) += 8;
			player.moveSpeed += 0.05f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<ChoirShard>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 4)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 2)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Legs)]
	public class FrayedLeggings : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.defense = 18;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 3);
		}

		public override void UpdateEquip(Player player)
		{
			player.statManaMax2 += 20;
			player.moveSpeed += 0.05f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<ChoirShard>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 3)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 2)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
