using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.Projectiles;

namespace Veilward.Content.Items.Weapons
{
	public class WardensLoomblade : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 46;
			Item.height = 46;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 24;
			Item.useTime = 24;
			Item.autoReuse = true;
			Item.damage = 34;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 5.5f;
			Item.scale = 1.2f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.LightPurple;
			Item.value = Item.buyPrice(gold: 2);
			Item.shoot = ModContent.ProjectileType<VeilPolishCrescent>();
			Item.shootSpeed = 11f;
		}

		public override bool AltFunctionUse(Player player)
		{
			return true;
		}

		public override bool CanUseItem(Player player)
		{
			if (player.altFunctionUse == 2)
			{
				return player.GetModPlayer<WeaponSecondaryPlayer>().WardensLoombladeHeavyCooldown <= 0;
			}
			return true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			if (player.altFunctionUse == 2)
			{
				// Right-click heavy crescent: 1.5x damage, wider, pierces 5 (1.5s cooldown).
				player.GetModPlayer<WeaponSecondaryPlayer>().WardensLoombladeHeavyCooldown = 90;
				int heavyDamage = System.Math.Max(1, (int)(damage * 1.5f));
				int index = Projectile.NewProjectile(source, position + direction * 18f, direction * velocity.Length() * 1.1f,
					ModContent.ProjectileType<VeilPolishCrescent>(), heavyDamage, knockback, player.whoAmI, 1f);
				if (index >= 0 && index < Main.maxProjectiles)
				{
					Main.projectile[index].scale = 1.65f;
					Main.projectile[index].penetrate = 5;
					Main.projectile[index].originalDamage = heavyDamage;
				}
				SoundEngine.PlaySound(SoundID.Item1, player.Center);
				for (int i = 0; i < 10; i++)
				{
					float angle = MathHelper.TwoPi * i / 10f;
					Vector2 offset = angle.ToRotationVector2() * 28f;
					Dust dust = Dust.NewDustPerfect(player.Center + offset, DustID.GemDiamond, offset.SafeNormalize(Vector2.Zero) * -1.5f, 110, default, 1.1f);
					dust.noGravity = true;
				}
				return false;
			}
			Projectile.NewProjectile(source, position + direction * 18f, direction * velocity.Length(), type, damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<WardensWeft>(), 1)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 3)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
