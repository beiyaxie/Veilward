using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Buffs;
using Veilward.Content.Items.Materials;
using Veilward.Content.Projectiles;

namespace Veilward.Content.Items.Weapons
{
	public class UnravelersEnd : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 60;
			Item.height = 60;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 24;
			Item.useTime = 24;
			Item.autoReuse = true;
			Item.damage = 280;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 12f;
			Item.scale = 1.65f;
			Item.shoot = ModContent.ProjectileType<UnravelersEndSlashProjectile>();
			Item.shootSpeed = 16f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 40);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			Projectile.NewProjectile(source, position, direction * 16f, ModContent.ProjectileType<UnravelersEndSlashProjectile>(), (int)(damage * 0.7f), knockback, player.whoAmI);
			return false;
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

	public class LastThreadBow : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 52;
			Item.height = 36;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 20;
			Item.useTime = 20;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 150;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 5f;
			Item.crit = 10;
			Item.shoot = ModContent.ProjectileType<LastThreadArrowProjectile>();
			Item.shootSpeed = 24f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 40);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<TheFinalFray>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class TheUnravelersStaff : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 48;
			Item.height = 48;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 24;
			Item.useTime = 24;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 195;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 40;
			Item.knockBack = 5f;
			Item.shoot = ModContent.ProjectileType<UnravelerStaffBoltProjectile>();
			Item.shootSpeed = 14f;
			Item.UseSound = SoundID.Item20;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 40);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<TheFinalFray>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 5)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class FinalTapestryStaff : VeilwardSummonWeapon
	{
		public override void SetDefaults()
		{
			Item.width = 48;
			Item.height = 48;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 38;
			Item.useTime = 38;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 122;
			Item.DamageType = DamageClass.Summon;
			Item.mana = 40;
			Item.knockBack = 4f;
			Item.buffType = ModContent.BuffType<FinalTapestryMinionBuff>();
			Item.buffTime = 3600;
			Item.shoot = ModContent.ProjectileType<FinalTapestryMinionProjectile>();
			Item.shootSpeed = 10f;
			Item.UseSound = SoundID.Item44;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 40);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<TheFinalFray>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 3)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class EndOfTheTapestry : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 48;
			Item.height = 48;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 20;
			Item.useTime = 20;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 130;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 4f;
			Item.shoot = ModContent.ProjectileType<EndOfTapestryProjectile>();
			Item.shootSpeed = 15f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 40);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<TheFinalFray>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 4)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
