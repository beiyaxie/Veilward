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
	public class WardensWarp : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 30;
			Item.height = 30;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 18;
			Item.useTime = 18;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 28;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 12;
			Item.knockBack = 3.5f;
			Item.shoot = ModContent.ProjectileType<WardensWarpProjectile>();
			Item.shootSpeed = 13f;
			Item.UseSound = SoundID.Item20;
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
				return player.GetModPlayer<WeaponSecondaryPlayer>().WardensWarpDetonateCooldown <= 0;
			}
			return true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			return player.altFunctionUse != 2;
		}

		public override bool? UseItem(Player player)
		{
			if (player.altFunctionUse == 2)
			{
				if (player.whoAmI != Main.myPlayer)
				{
					return false;
				}
				WeaponSecondaryPlayer secondary = player.GetModPlayer<WeaponSecondaryPlayer>();
				if (secondary.WardensWarpDetonateCooldown > 0)
				{
					return false;
				}
				int warpType = ModContent.ProjectileType<WardensWarpProjectile>();
				int burstType = ModContent.ProjectileType<VeilPolishEchoBurst>();
				int detonated = 0;
				int burstDamage = System.Math.Max(1, (int)(player.GetWeaponDamage(Item) * 0.85f));
				for (int i = 0; i < Main.maxProjectiles; i++)
				{
					Projectile projectile = Main.projectile[i];
					if (projectile == null || !projectile.active || projectile.owner != player.whoAmI || projectile.type != warpType)
					{
						continue;
					}
					Vector2 center = projectile.Center;
					projectile.Kill();
					int index = Projectile.NewProjectile(player.GetSource_ItemUse(Item), center, Vector2.Zero, burstType, burstDamage, 2f, player.whoAmI);
					if (index >= 0 && index < Main.maxProjectiles)
					{
						Main.projectile[index].DamageType = DamageClass.Magic;
						Main.projectile[index].originalDamage = burstDamage;
					}
					detonated++;
				}
				if (detonated <= 0)
				{
					return false;
				}
				secondary.WardensWarpDetonateCooldown = 4 * 60;
				SoundEngine.PlaySound(SoundID.Item14, player.Center);
				return true;
			}
			return null;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<WardensWeft>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 2)
				.AddIngredient(ModContent.ItemType<MothAmber>(), 1)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
