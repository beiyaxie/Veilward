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

		public override bool AltFunctionUse(Player player)
		{
			return true;
		}

		public override bool CanUseItem(Player player)
		{
			if (player.altFunctionUse == 2)
			{
				return player.GetModPlayer<WeaponSecondaryPlayer>().UnwovenArbalestLanceCooldown <= 0;
			}
			return true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			if (player.altFunctionUse == 2)
			{
				// Right-click Crown Lance: 1.5x damage, faster, penetrates 5 (1s cooldown).
				player.GetModPlayer<WeaponSecondaryPlayer>().UnwovenArbalestLanceCooldown = 60;
				int heavyDamage = System.Math.Max(1, (int)(damage * 1.5f));
				int index = Projectile.NewProjectile(source, position, direction * velocity.Length() * 1.25f, type, heavyDamage, knockback, player.whoAmI);
				if (index >= 0 && index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = 5;
					Main.projectile[index].scale = 1.3f;
					Main.projectile[index].originalDamage = heavyDamage;
				}
				SoundEngine.PlaySound(SoundID.Item5, player.Center);
				for (int i = 0; i < 8; i++)
				{
					Vector2 offset = direction.RotatedBy((i - 3.5f) * 0.12f) * 24f;
					Dust dust = Dust.NewDustPerfect(player.Center + offset, DustID.GemAmethyst, -direction * 1.2f, 110, default, 0.95f);
					dust.noGravity = true;
				}
				return false;
			}
			Projectile.NewProjectile(source, position, direction * velocity.Length(), type, damage, knockback, player.whoAmI);
			return false;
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

		public override bool AltFunctionUse(Player player)
		{
			return true;
		}

		public override bool CanUseItem(Player player)
		{
			if (player.altFunctionUse == 2)
			{
				return player.GetModPlayer<WeaponSecondaryPlayer>().UnwovenCrownStaffBurstCooldown <= 0;
			}
			return true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			float baseAngle = direction.ToRotation();
			if (player.altFunctionUse == 2)
			{
				// Right-click Unwoven Ring: 4 homing crown bolts at 55% damage each (1.4s cooldown).
				player.GetModPlayer<WeaponSecondaryPlayer>().UnwovenCrownStaffBurstCooldown = 84;
				int boltDamage = System.Math.Max(1, (int)(damage * 0.55f));
				for (int i = 0; i < 4; i++)
				{
					float angle = baseAngle + (i - 1.5f) * 0.26f;
					int index = Projectile.NewProjectile(source, position, angle.ToRotationVector2() * velocity.Length() * 0.95f,
						ModContent.ProjectileType<VeilPolishBolt>(), boltDamage, knockback, player.whoAmI);
					if (index >= 0 && index < Main.maxProjectiles)
					{
						Main.projectile[index].DamageType = DamageClass.Magic;
						Main.projectile[index].originalDamage = boltDamage;
					}
				}
				SoundEngine.PlaySound(SoundID.Item20, player.Center);
				for (int i = 0; i < 10; i++)
				{
					float angle = MathHelper.TwoPi * i / 10f;
					Vector2 offset = angle.ToRotationVector2() * 28f;
					Dust dust = Dust.NewDustPerfect(player.Center + offset, i % 2 == 0 ? DustID.GemAmethyst : DustID.GemDiamond,
						offset.SafeNormalize(Vector2.Zero) * -1.3f, 110, default, 1f);
					dust.noGravity = true;
				}
				return false;
			}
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
