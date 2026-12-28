using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.Projectiles;

namespace Veilward.Content.Items.Weapons
{
	public class SpindleVolley : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 36;
			Item.height = 32;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 20;
			Item.useTime = 20;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 24;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 3f;
			Item.shoot = ModContent.ProjectileType<SpindleVolleyProjectile>();
			Item.shootSpeed = 11f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.LightPurple;
			Item.value = Item.buyPrice(gold: 2);
		}

		public override bool AltFunctionUse(Player player)
		{
			return true;
		}

		public override bool CanUseItem(Player player)
		{
			if (player.altFunctionUse == 2)
			{
				return player.GetModPlayer<WeaponSecondaryPlayer>().SpindleVolleyBurstCooldown <= 0;
			}
			return true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			float baseAngle = direction.ToRotation();
			float speed = velocity.Length();

			if (player.altFunctionUse == 2)
			{
				// Right-click: tight 3-bolt piercing burst with +25% damage (short internal cooldown).
				player.GetModPlayer<WeaponSecondaryPlayer>().SpindleVolleyBurstCooldown = 45;
				int burstDamage = System.Math.Max(1, (int)(damage * 1.25f));
				for (int i = -1; i <= 1; i++)
				{
					int index = Projectile.NewProjectile(source, position, (baseAngle + i * 0.05f).ToRotationVector2() * speed * 1.2f, type, burstDamage, knockback, player.whoAmI);
					if (index >= 0 && index < Main.maxProjectiles)
					{
						Main.projectile[index].penetrate = 3;
						Main.projectile[index].originalDamage = burstDamage;
					}
				}
				return false;
			}

			for (int i = -2; i <= 2; i++)
			{
				float angle = baseAngle + i * 0.12f;
				Projectile.NewProjectile(source, position, angle.ToRotationVector2() * speed, type, damage, knockback, player.whoAmI);
			}

			return false;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<WardensWeft>(), 1)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 2)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
