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
	public class ChoirbreakerBlade : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 44;
			Item.height = 44;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 30;
			Item.useTime = 30;
			Item.autoReuse = true;
			Item.damage = 74;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 6f;
			Item.scale = 1.25f;
			Item.shoot = ModContent.ProjectileType<ChoirSlashProjectile>();
			Item.shootSpeed = 12f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 8);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			Projectile.NewProjectile(source, position, direction * 12f, ModContent.ProjectileType<ChoirSlashProjectile>(), (int)(damage * 0.7f), knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<ChoirShard>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 4)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 3)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class Hymnbow : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 40;
			Item.height = 40;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 26;
			Item.useTime = 26;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 46;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 2.5f;
			Item.shoot = ModContent.ProjectileType<HymnNoteArrowProjectile>();
			Item.shootSpeed = 14f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 8);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			float baseAngle = direction.ToRotation();
			for (int i = -2; i <= 2; i++)
			{
				float angle = baseAngle + i * 0.11f;
				Projectile.NewProjectile(source, position, angle.ToRotationVector2() * velocity.Length(), ModContent.ProjectileType<HymnNoteArrowProjectile>(), (int)(damage * 0.65f), knockback, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<ChoirShard>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 3)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 3)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class RequiemStaff : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 36;
			Item.height = 36;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 32;
			Item.useTime = 32;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 58;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 20;
			Item.knockBack = 4f;
			Item.shoot = ModContent.ProjectileType<RequiemBoltProjectile>();
			Item.shootSpeed = 11f;
			Item.UseSound = SoundID.Item20;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 8);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<ChoirShard>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 4)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class ChoirlingStaff : VeilwardSummonWeapon
	{
		public override void SetDefaults()
		{
			Item.width = 36;
			Item.height = 36;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 36;
			Item.useTime = 36;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 38;
			Item.DamageType = DamageClass.Summon;
			Item.mana = 20;
			Item.knockBack = 3f;
			Item.buffType = ModContent.BuffType<ChoirlingMinionBuff>();
			Item.buffTime = 3600;
			Item.shoot = ModContent.ProjectileType<ChoirlingMinionProjectile>();
			Item.shootSpeed = 10f;
			Item.UseSound = SoundID.Item44;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 8);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<ChoirShard>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 2)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class DissonantThread : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 36;
			Item.height = 36;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 24;
			Item.useTime = 24;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 44;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 3f;
			Item.shoot = ModContent.ProjectileType<DissonantThreadProjectile>();
			Item.shootSpeed = 13f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 8);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<ChoirShard>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 3)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 3)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
