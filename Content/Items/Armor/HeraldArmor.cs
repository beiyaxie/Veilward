using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Head)]
	public class HeraldHelm : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.defense = 20;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 4);
		}

		public override void UpdateEquip(Player player)
		{
			player.GetCritChance(DamageClass.Melee) += 3;
			player.GetCritChance(DamageClass.Ranged) += 3;
			player.GetCritChance(DamageClass.Magic) += 3;
			player.GetCritChance(DamageClass.Summon) += 3;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<HeraldsFray>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 4)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 3)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Body)]
	public class HeraldBreastplate : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 24;
			Item.height = 24;
			Item.defense = 26;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 4, silver: 50);
		}

		public override void UpdateEquip(Player player)
		{
			player.GetDamage(DamageClass.Melee) += 0.04f;
			player.GetDamage(DamageClass.Ranged) += 0.04f;
			player.GetDamage(DamageClass.Magic) += 0.04f;
			player.GetDamage(DamageClass.Summon) += 0.04f;
		}

		public override bool IsArmorSet(Item head, Item body, Item legs)
		{
			return head.type == ModContent.ItemType<HeraldHelm>() && body.type == Type && legs.type == ModContent.ItemType<HeraldGreaves>();
		}

		public override void UpdateArmorSet(Player player)
		{
			player.setBonus = Language.GetTextValue("Mods.Veilward.Items.HeraldBreastplate.SetBonus");
			player.GetDamage(DamageClass.Melee) += 0.08f;
			player.GetDamage(DamageClass.Ranged) += 0.08f;
			player.GetDamage(DamageClass.Magic) += 0.08f;
			player.GetDamage(DamageClass.Summon) += 0.08f;
			player.statDefense += 8;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<HeraldsFray>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 3)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Legs)]
	public class HeraldGreaves : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.defense = 22;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 4);
		}

		public override void UpdateEquip(Player player)
		{
			player.moveSpeed += 0.06f;
			player.GetCritChance(DamageClass.Melee) += 2;
			player.GetCritChance(DamageClass.Ranged) += 2;
			player.GetCritChance(DamageClass.Magic) += 2;
			player.GetCritChance(DamageClass.Summon) += 2;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<HeraldsFray>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 4)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 3)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
