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

		public override bool AltFunctionUse(Player player)
		{
			return true;
		}

		public override bool CanUseItem(Player player)
		{
			if (player.altFunctionUse == 2)
			{
				return player.GetModPlayer<WeaponSecondaryPlayer>().UnravelersEndHeavyCooldown <= 0;
			}
			return true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			if (player.altFunctionUse == 2)
			{
				// Right-click End-Severing Slash: 1.45x damage, wider, pierces 8 (1.5s cooldown).
				player.GetModPlayer<WeaponSecondaryPlayer>().UnravelersEndHeavyCooldown = 90;
				int heavyDamage = System.Math.Max(1, (int)(damage * 1.45f));
				int index = Projectile.NewProjectile(source, position, direction * 20f, ModContent.ProjectileType<UnravelersEndSlashProjectile>(), heavyDamage, knockback, player.whoAmI);
				if (index >= 0 && index < Main.maxProjectiles)
				{
					Main.projectile[index].scale = 1.55f;
					Main.projectile[index].penetrate = 8;
					Main.projectile[index].timeLeft = 26;
					Main.projectile[index].originalDamage = heavyDamage;
				}
				SoundEngine.PlaySound(SoundID.Item1, player.Center);
				for (int i = 0; i < 12; i++)
				{
					float angle = MathHelper.TwoPi * i / 12f;
					Vector2 offset = angle.ToRotationVector2() * 30f;
					Dust dust = Dust.NewDustPerfect(player.Center + offset, i % 2 == 0 ? DustID.GemDiamond : DustID.PinkTorch,
						offset.SafeNormalize(Vector2.Zero) * -1.5f, 110, default, 1.1f);
					dust.noGravity = true;
				}
				return false;
			}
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

		public override bool AltFunctionUse(Player player)
		{
			return true;
		}

		public override bool CanUseItem(Player player)
		{
			if (player.altFunctionUse == 2)
			{
				return player.GetModPlayer<WeaponSecondaryPlayer>().LastThreadBowFanCooldown <= 0;
			}
			return true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			if (player.altFunctionUse == 2)
			{
				// Right-click Final Thread Fan: 3 piercing arrows at 65% damage each (1.2s cooldown).
				player.GetModPlayer<WeaponSecondaryPlayer>().LastThreadBowFanCooldown = 72;
				int fanDamage = System.Math.Max(1, (int)(damage * 0.65f));
				float baseAngle = direction.ToRotation();
				for (int i = -1; i <= 1; i++)
				{
					int index = Projectile.NewProjectile(source, position, (baseAngle + i * 0.14f).ToRotationVector2() * velocity.Length() * 1.1f,
						ModContent.ProjectileType<LastThreadArrowProjectile>(), fanDamage, knockback, player.whoAmI);
					if (index >= 0 && index < Main.maxProjectiles)
					{
						Main.projectile[index].penetrate = 5;
						Main.projectile[index].scale = 1.15f;
						Main.projectile[index].originalDamage = fanDamage;
					}
				}
				SoundEngine.PlaySound(SoundID.Item5, player.Center);
				for (int i = 0; i < 8; i++)
				{
					Vector2 offset = direction.RotatedBy((i - 3.5f) * 0.1f) * 26f;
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
