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
	public class SpoolwyrmFangs : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 40;
			Item.height = 40;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 22;
			Item.useTime = 22;
			Item.autoReuse = true;
			Item.damage = 62;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 5f;
			Item.scale = 1.2f;
			Item.shoot = ModContent.ProjectileType<SpoolFangProjectile>();
			Item.shootSpeed = 14f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 6);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			float baseAngle = direction.ToRotation();
			for (int i = -1; i <= 1; i += 2)
			{
				float angle = baseAngle + i * 0.1f;
				Projectile.NewProjectile(source, position, angle.ToRotationVector2() * 14f, ModContent.ProjectileType<SpoolFangProjectile>(), (int)(damage * 0.55f), knockback, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<SpoolwyrmScale>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 4)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 2)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class SpoolCannon : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 46;
			Item.height = 28;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 30;
			Item.useTime = 30;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 52;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 4f;
			Item.shoot = ModContent.ProjectileType<SpoolCannonProjectile>();
			Item.shootSpeed = 14f;
			Item.UseSound = SoundID.Item11;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 6);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<SpoolwyrmScale>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 3)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class SpoolwyrmCoilStaff : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 34;
			Item.height = 34;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 24;
			Item.useTime = 24;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 30;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 18;
			Item.knockBack = 3f;
			Item.shoot = ModContent.ProjectileType<SpoolCoilBoltProjectile>();
			Item.shootSpeed = 13f;
			Item.UseSound = SoundID.Item20;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 6);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			float baseAngle = direction.ToRotation();
			for (int i = -1; i <= 1; i++)
			{
				float angle = baseAngle + i * 0.16f;
				Projectile.NewProjectile(source, position, angle.ToRotationVector2() * velocity.Length(), ModContent.ProjectileType<SpoolCoilBoltProjectile>(), damage, knockback, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<SpoolwyrmScale>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 3)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class SpoolwormStaff : VeilwardSummonWeapon
	{
		public override void SetDefaults()
		{
			Item.width = 34;
			Item.height = 34;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 36;
			Item.useTime = 36;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 34;
			Item.DamageType = DamageClass.Summon;
			Item.mana = 18;
			Item.knockBack = 3f;
			Item.buffType = ModContent.BuffType<SpoolwormMinionBuff>();
			Item.buffTime = 3600;
			Item.shoot = ModContent.ProjectileType<SpoolwormMinionProjectile>();
			Item.shootSpeed = 10f;
			Item.UseSound = SoundID.Item44;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 6);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<SpoolwyrmScale>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 4)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 4)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class SpoolChain : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 34;
			Item.height = 34;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 28;
			Item.useTime = 28;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 56;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 4.5f;
			Item.shoot = ModContent.ProjectileType<SpoolChainProjectile>();
			Item.shootSpeed = 16f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 6);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<SpoolwyrmScale>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 3)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 3)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
