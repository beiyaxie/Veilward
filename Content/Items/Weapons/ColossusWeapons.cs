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
	public class ColossusNeedle : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 48;
			Item.height = 48;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 38;
			Item.useTime = 38;
			Item.autoReuse = true;
			Item.damage = 92;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 8f;
			Item.scale = 1.4f;
			Item.shoot = ModContent.ProjectileType<ColossusNeedleProjectile>();
			Item.shootSpeed = 15f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 10);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			Projectile.NewProjectile(source, position, direction * 15f, ModContent.ProjectileType<ColossusNeedleProjectile>(), (int)(damage * 0.7f), knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<ColossusStitch>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 3)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class StitchworkCannon : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 48;
			Item.height = 30;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 34;
			Item.useTime = 34;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 68;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 6f;
			Item.shoot = ModContent.ProjectileType<StitchworkCannonProjectile>();
			Item.shootSpeed = 15f;
			Item.UseSound = SoundID.Item11;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 10);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<ColossusStitch>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 6)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 4)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class StitchworkSigilStaff : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 38;
			Item.height = 38;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 34;
			Item.useTime = 34;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 64;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 22;
			Item.knockBack = 4f;
			Item.shoot = ModContent.ProjectileType<StitchSigilProjectile>();
			Item.shootSpeed = 0f;
			Item.UseSound = SoundID.Item20;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 10);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 target = Main.MouseWorld;
			Vector2 offset = target - player.Center;
			if (offset.Length() > 520f)
			{
				target = player.Center + offset.SafeNormalize(Vector2.UnitX) * 520f;
			}
			Projectile.NewProjectile(source, target, Vector2.Zero, ModContent.ProjectileType<StitchSigilProjectile>(), damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<ColossusStitch>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 3)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class StitchedGuardianStaff : VeilwardSummonWeapon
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
			Item.damage = 44;
			Item.DamageType = DamageClass.Summon;
			Item.mana = 22;
			Item.knockBack = 4f;
			Item.buffType = ModContent.BuffType<StitchedGuardianMinionBuff>();
			Item.buffTime = 3600;
			Item.shoot = ModContent.ProjectileType<StitchedGuardianMinionProjectile>();
			Item.shootSpeed = 10f;
			Item.UseSound = SoundID.Item44;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 10);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<ColossusStitch>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 4)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class ColossusAnchor : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 38;
			Item.height = 38;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 30;
			Item.useTime = 30;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 48;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 6f;
			Item.shoot = ModContent.ProjectileType<ColossusAnchorProjectile>();
			Item.shootSpeed = 13f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 10);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<ColossusStitch>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 4)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
