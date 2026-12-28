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
	public class EchoingSeverance : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 56;
			Item.height = 56;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 26;
			Item.useTime = 26;
			Item.autoReuse = true;
			Item.damage = 225;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 10f;
			Item.scale = 1.55f;
			Item.shoot = ModContent.ProjectileType<EchoSlashProjectile>();
			Item.shootSpeed = 15f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 25);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			Projectile.NewProjectile(source, position, direction * 15f, ModContent.ProjectileType<EchoSlashProjectile>(), (int)(damage * 0.7f), knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<EchoingFray>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class EchoingVolley : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 48;
			Item.height = 32;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 20;
			Item.useTime = 20;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 120;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 4f;
			Item.shoot = ModContent.ProjectileType<EchoVolleyProjectile>();
			Item.shootSpeed = 20f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 25);
		}

		public override bool AltFunctionUse(Player player)
		{
			return true;
		}

		public override bool CanUseItem(Player player)
		{
			if (player.altFunctionUse == 2)
			{
				return player.GetModPlayer<WeaponSecondaryPlayer>().EchoingVolleyFanCooldown <= 0;
			}
			return true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			float baseAngle = direction.ToRotation();
			if (player.altFunctionUse == 2)
			{
				// Right-click Echo Fan: 5 bolts at 46% damage each, wider fan (1.2s cooldown).
				player.GetModPlayer<WeaponSecondaryPlayer>().EchoingVolleyFanCooldown = 72;
				int fanDamage = System.Math.Max(1, (int)(damage * 0.46f));
				for (int i = -2; i <= 2; i++)
				{
					int index = Projectile.NewProjectile(source, position, (baseAngle + i * 0.14f).ToRotationVector2() * velocity.Length() * 1.08f,
						ModContent.ProjectileType<EchoVolleyProjectile>(), fanDamage, knockback, player.whoAmI);
					if (index >= 0 && index < Main.maxProjectiles)
					{
						Main.projectile[index].scale = 1.25f;
						Main.projectile[index].penetrate = 4;
						Main.projectile[index].originalDamage = fanDamage;
					}
				}
				SoundEngine.PlaySound(SoundID.Item5, player.Center);
				for (int i = 0; i < 10; i++)
				{
					float angle = baseAngle + (i - 4.5f) * 0.07f;
					Vector2 offset = angle.ToRotationVector2() * 24f;
					Dust dust = Dust.NewDustPerfect(player.Center + offset, DustID.GemAmethyst, -direction * 1.2f, 110, default, 0.95f);
					dust.noGravity = true;
				}
				return false;
			}
			for (int i = -1; i <= 1; i++)
			{
				Projectile.NewProjectile(source, position, (baseAngle + i * 0.12f).ToRotationVector2() * velocity.Length(), ModContent.ProjectileType<EchoVolleyProjectile>(), (int)(damage * 0.7f), knockback, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<EchoingFray>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class EchoingThreadStaff : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 44;
			Item.height = 44;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 26;
			Item.useTime = 26;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 170;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 36;
			Item.knockBack = 5f;
			Item.shoot = ModContent.ProjectileType<EchoThreadStaffProjectile>();
			Item.shootSpeed = 13f;
			Item.UseSound = SoundID.Item20;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 25);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<EchoingFray>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 5)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class EchoingSummons : VeilwardSummonWeapon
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
			Item.damage = 104;
			Item.DamageType = DamageClass.Summon;
			Item.mana = 36;
			Item.knockBack = 4f;
			Item.buffType = ModContent.BuffType<EchoSummonMinionBuff>();
			Item.buffTime = 3600;
			Item.shoot = ModContent.ProjectileType<EchoSummonMinionProjectile>();
			Item.shootSpeed = 10f;
			Item.UseSound = SoundID.Item44;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 25);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<EchoingFray>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 3)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class EchoingWeft : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 44;
			Item.height = 44;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 20;
			Item.useTime = 20;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 110;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 4f;
			Item.shoot = ModContent.ProjectileType<EchoingWeftProjectile>();
			Item.shootSpeed = 15f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 25);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			float baseAngle = direction.ToRotation();
			for (int i = -1; i <= 1; i += 2)
			{
				Projectile.NewProjectile(source, position, (baseAngle + i * 0.08f).ToRotationVector2() * velocity.Length(), ModContent.ProjectileType<EchoingWeftProjectile>(), damage, knockback, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<EchoingFray>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 4)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
