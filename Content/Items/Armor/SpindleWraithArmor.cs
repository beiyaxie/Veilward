using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Head)]
	public class SpindleWraithMask : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.defense = 12;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.buyPrice(gold: 2);
			Item.DamageType = DamageClass.Melee;
		}

		public override void UpdateEquip(Player player)
		{
			player.GetCritChance(DamageClass.Melee) += 4;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<SpindleWraithCore>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 3)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Head)]
	public class SpindleWraithHood : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.defense = 10;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.buyPrice(gold: 2);
			Item.DamageType = DamageClass.Ranged;
		}

		public override void UpdateEquip(Player player)
		{
			player.GetCritChance(DamageClass.Ranged) += 4;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<SpindleWraithCore>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 3)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Body)]
	public class SpindleWraithBreastplate : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 24;
			Item.height = 24;
			Item.defense = 18;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.buyPrice(gold: 2, silver: 50);
		}

		public override void UpdateEquip(Player player)
		{
			player.GetDamage(DamageClass.Melee) += 0.05f;
			player.GetDamage(DamageClass.Ranged) += 0.05f;
		}

		public override bool IsArmorSet(Item head, Item body, Item legs)
		{
			bool validHead = head.type == ModContent.ItemType<SpindleWraithMask>() || head.type == ModContent.ItemType<SpindleWraithHood>();
			return validHead && body.type == Type && legs.type == ModContent.ItemType<SpindleWraithGreaves>();
		}

		public override void UpdateArmorSet(Player player)
		{
			player.setBonus = Language.GetTextValue("Mods.Veilward.Items.SpindleWraithBreastplate.SetBonus");
			player.GetCritChance(DamageClass.Melee) += 8;
			player.GetCritChance(DamageClass.Ranged) += 8;
			player.moveSpeed += 0.05f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<SpindleWraithCore>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 4)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}

	[AutoloadEquip(EquipType.Legs)]
	public class SpindleWraithGreaves : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.defense = 14;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.buyPrice(gold: 2);
		}

		public override void UpdateEquip(Player player)
		{
			player.moveSpeed += 0.05f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<SpindleWraithCore>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 3)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
