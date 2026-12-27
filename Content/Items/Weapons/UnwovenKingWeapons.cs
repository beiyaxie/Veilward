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
	public class UnwovenKingsEdge : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 58;
			Item.height = 58;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 26;
			Item.useTime = 26;
			Item.autoReuse = true;
			Item.damage = 250;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 11f;
			Item.scale = 1.6f;
			Item.shoot = ModContent.ProjectileType<UnwovenEdgeSlashProjectile>();
			Item.shootSpeed = 15f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 30);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			Projectile.NewProjectile(source, position, direction * 15f, ModContent.ProjectileType<UnwovenEdgeSlashProjectile>(), (int)(damage * 0.7f), knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<UnwovenCrownShard>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class UnwovenKingsArbalest : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 50;
			Item.height = 34;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 24;
			Item.useTime = 24;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 135;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 5f;
			Item.shoot = ModContent.ProjectileType<UnwovenArbalestBoltProjectile>();
			Item.shootSpeed = 22f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 30);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<UnwovenCrownShard>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class UnwovenCrownStaff : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 46;
			Item.height = 46;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 28;
			Item.useTime = 28;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 90;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 36;
			Item.knockBack = 5f;
			Item.shoot = ModContent.ProjectileType<UnwovenCrownBoltProjectile>();
			Item.shootSpeed = 12f;
			Item.UseSound = SoundID.Item20;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 30);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			float baseAngle = direction.ToRotation();
			for (int i = -1; i <= 1; i++)
			{
				Projectile.NewProjectile(source, position, (baseAngle + i * 0.18f).ToRotationVector2() * velocity.Length(), ModContent.ProjectileType<UnwovenCrownBoltProjectile>(), damage, knockback, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<UnwovenCrownShard>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 5)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class UnwovenKingsCourt : VeilwardSummonWeapon
	{
		public override void SetDefaults()
		{
			Item.width = 46;
			Item.height = 46;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 38;
			Item.useTime = 38;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 112;
			Item.DamageType = DamageClass.Summon;
			Item.mana = 36;
			Item.knockBack = 4f;
			Item.buffType = ModContent.BuffType<UnwovenCourtMinionBuff>();
			Item.buffTime = 3600;
			Item.shoot = ModContent.ProjectileType<UnwovenCourtMinionProjectile>();
			Item.shootSpeed = 10f;
			Item.UseSound = SoundID.Item44;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 30);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<UnwovenCrownShard>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 3)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class UnwovenThread : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 46;
			Item.height = 46;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 20;
			Item.useTime = 20;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 118;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 4f;
			Item.shoot = ModContent.ProjectileType<UnwovenThreadProjectile>();
			Item.shootSpeed = 15f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 30);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<UnwovenCrownShard>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 4)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
