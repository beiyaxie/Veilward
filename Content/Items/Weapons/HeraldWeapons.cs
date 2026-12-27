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
	public class HeraldsSeverance : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 50;
			Item.height = 50;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 34;
			Item.useTime = 34;
			Item.autoReuse = true;
			Item.damage = 110;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 8f;
			Item.scale = 1.35f;
			Item.shoot = ModContent.ProjectileType<HeraldsSeveranceProjectile>();
			Item.shootSpeed = 13f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 12);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			Projectile.NewProjectile(source, position, direction * 13f, ModContent.ProjectileType<HeraldsSeveranceProjectile>(), (int)(damage * 0.7f), knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<HeraldsFray>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class HeraldsLongbow : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 44;
			Item.height = 44;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 30;
			Item.useTime = 30;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 84;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 4f;
			Item.shoot = ModContent.ProjectileType<HeraldsArrowProjectile>();
			Item.shootSpeed = 16f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 12);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<HeraldsFray>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 4)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class HeraldsUnraveling : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 40;
			Item.height = 40;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 30;
			Item.useTime = 30;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 82;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 24;
			Item.knockBack = 4f;
			Item.shoot = ModContent.ProjectileType<HeraldsUnravelingProjectile>();
			Item.shootSpeed = 12f;
			Item.UseSound = SoundID.Item20;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 12);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<HeraldsFray>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 5)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class HeraldsEnvoyStaff : VeilwardSummonWeapon
	{
		public override void SetDefaults()
		{
			Item.width = 40;
			Item.height = 40;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 38;
			Item.useTime = 38;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 48;
			Item.DamageType = DamageClass.Summon;
			Item.mana = 24;
			Item.knockBack = 4f;
			Item.buffType = ModContent.BuffType<HeraldEnvoyMinionBuff>();
			Item.buffTime = 3600;
			Item.shoot = ModContent.ProjectileType<HeraldEnvoyMinionProjectile>();
			Item.shootSpeed = 10f;
			Item.UseSound = SoundID.Item44;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 12);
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

	public class HeraldsWarp : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 42;
			Item.height = 42;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 28;
			Item.useTime = 28;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 54;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 5f;
			Item.shoot = ModContent.ProjectileType<HeraldsWarpProjectile>();
			Item.shootSpeed = 16f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 12);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<HeraldsFray>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 4)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
