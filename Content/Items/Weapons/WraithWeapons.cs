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
	public class WraithSpindleblade : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 46;
			Item.height = 46;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 18;
			Item.useTime = 18;
			Item.autoReuse = true;
			Item.damage = 48;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 4.5f;
			Item.scale = 1.15f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.buyPrice(gold: 4);
			Item.shoot = ModContent.ProjectileType<VeilPolishCrescent>();
			Item.shootSpeed = 12f;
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

	public class SpindleWraithBow : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 36;
			Item.height = 36;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 18;
			Item.useTime = 18;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 36;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 2.5f;
			Item.shoot = ModContent.ProjectileType<WraithArrowProjectile>();
			Item.shootSpeed = 14f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.buyPrice(gold: 4);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			float baseAngle = direction.ToRotation();
			float speed = velocity.Length();

			for (int i = -1; i <= 1; i += 2)
			{
				float angle = baseAngle + i * 0.05f;
				Projectile.NewProjectile(source, position, angle.ToRotationVector2() * speed, type, damage, knockback, player.whoAmI);
			}

			return false;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<SpindleWraithCore>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 3)
				.AddIngredient(ModContent.ItemType<MothAmber>(), 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}

	public class WraithSpindleStaff : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 30;
			Item.height = 30;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 24;
			Item.useTime = 24;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 44;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 16;
			Item.knockBack = 3.5f;
			Item.shoot = ModContent.ProjectileType<WraithBoltProjectile>();
			Item.shootSpeed = 14f;
			Item.UseSound = SoundID.Item20;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.buyPrice(gold: 4);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<SpindleWraithCore>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 3)
				.AddIngredient(ModContent.ItemType<Veilbloom>(), 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}

	public class SpindleWispStaff : VeilwardSummonWeapon
	{
		public override void SetDefaults()
		{
			Item.width = 30;
			Item.height = 30;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 36;
			Item.useTime = 36;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 30;
			Item.DamageType = DamageClass.Summon;
			Item.mana = 16;
			Item.knockBack = 3f;
			Item.buffType = ModContent.BuffType<SpindleWispMinionBuff>();
			Item.buffTime = 3600;
			Item.shoot = ModContent.ProjectileType<SpindleWispMinionProjectile>();
			Item.shootSpeed = 10f;
			Item.UseSound = SoundID.Item44;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.buyPrice(gold: 4);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<SpindleWraithCore>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 4)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}

	public class WraithThread : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 32;
			Item.height = 32;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 18;
			Item.useTime = 18;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 36;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 3f;
			Item.shoot = ModContent.ProjectileType<WraithThreadProjectile>();
			Item.shootSpeed = 12f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.buyPrice(gold: 4);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<SpindleWraithCore>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 2)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
