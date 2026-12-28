using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Buffs;
using Veilward.Content.Items.Materials;
using Veilward.Content.Projectiles;

namespace Veilward.Content.Items.Weapons
{
	public class OraclesSeveringEdge : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 54;
			Item.height = 54;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 28;
			Item.useTime = 28;
			Item.autoReuse = true;
			Item.damage = 205;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 10f;
			Item.scale = 1.5f;
			Item.shoot = ModContent.ProjectileType<OracleSeveringSlashProjectile>();
			Item.shootSpeed = 15f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 22);
		}

		public override bool AltFunctionUse(Player player)
		{
			return true;
		}

		public override bool CanUseItem(Player player)
		{
			if (player.altFunctionUse == 2)
			{
				return player.GetModPlayer<WeaponSecondaryPlayer>().OraclesSeveringFateCooldown <= 0;
			}
			return true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			if (player.altFunctionUse == 2)
			{
				// Right-click Foreseen Edge: 1.55x damage, wider, pierces 10 (1.4s cooldown).
				player.GetModPlayer<WeaponSecondaryPlayer>().OraclesSeveringFateCooldown = 84;
				int heavyDamage = System.Math.Max(1, (int)(damage * 1.55f));
				int index = Projectile.NewProjectile(source, position, direction * 18f, ModContent.ProjectileType<OracleSeveringSlashProjectile>(), heavyDamage, knockback, player.whoAmI);
				if (index >= 0 && index < Main.maxProjectiles)
				{
					Main.projectile[index].scale = 1.6f;
					Main.projectile[index].penetrate = 10;
					Main.projectile[index].timeLeft = 24;
					Main.projectile[index].originalDamage = heavyDamage;
				}
				SoundEngine.PlaySound(SoundID.Item1, player.Center);
				for (int i = 0; i < 12; i++)
				{
					float angle = MathHelper.TwoPi * i / 12f;
					Vector2 offset = angle.ToRotationVector2() * 28f;
					Dust dust = Dust.NewDustPerfect(player.Center + offset, i % 2 == 0 ? DustID.PinkTorch : DustID.GemAmethyst,
						offset.SafeNormalize(Vector2.Zero) * -1.5f, 110, default, 1.05f);
					dust.noGravity = true;
				}
				return false;
			}
			Projectile.NewProjectile(source, position, direction * 15f, ModContent.ProjectileType<OracleSeveringSlashProjectile>(), (int)(damage * 0.7f), knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<OraclesEye>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class OraclesGaze : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 48;
			Item.height = 32;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 34;
			Item.useTime = 34;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 130;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 5f;
			Item.crit = 12;
			Item.shoot = ModContent.ProjectileType<OracleGazeProjectile>();
			Item.shootSpeed = 24f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 22);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<OraclesEye>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class OraclesProphecyStaff : ModItem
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
			Item.damage = 155;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 34;
			Item.knockBack = 5f;
			Item.shoot = ModContent.ProjectileType<OracleProphecyBurstProjectile>();
			Item.shootSpeed = 0f;
			Item.UseSound = SoundID.Item20;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 22);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 target = Main.MouseWorld;
			Vector2 offset = target - player.Center;
			if (offset.Length() > 540f)
			{
				target = player.Center + offset.SafeNormalize(Vector2.UnitX) * 540f;
			}
			Projectile.NewProjectile(source, target, Vector2.Zero, ModContent.ProjectileType<OracleProphecyBurstProjectile>(), damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<OraclesEye>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 5)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class OraclesEchoStaff : VeilwardSummonWeapon
	{
		public override void SetDefaults()
		{
			Item.width = 44;
			Item.height = 44;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 38;
			Item.useTime = 38;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 96;
			Item.DamageType = DamageClass.Summon;
			Item.mana = 34;
			Item.knockBack = 4f;
			Item.buffType = ModContent.BuffType<OracleEchoMinionBuff>();
			Item.buffTime = 3600;
			Item.shoot = ModContent.ProjectileType<OracleEchoMinionProjectile>();
			Item.shootSpeed = 10f;
			Item.UseSound = SoundID.Item44;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 22);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<OraclesEye>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 3)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class OraclesWeave : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 44;
			Item.height = 44;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 22;
			Item.useTime = 22;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 102;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 4f;
			Item.shoot = ModContent.ProjectileType<OracleWeaveProjectile>();
			Item.shootSpeed = 14f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 22);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<OraclesEye>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 4)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
