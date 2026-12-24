using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.Projectiles;

namespace Veilward.Content.Items.Weapons
{
	public class FrayedBoltLauncher : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 36;
			Item.height = 30;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 22;
			Item.useTime = 22;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 28;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 3f;
			Item.shoot = ModContent.ProjectileType<FrayedBoltProjectile>();
			Item.shootSpeed = 12f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.buyPrice(gold: 3);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			float baseAngle = direction.ToRotation();
			float speed = velocity.Length();

			for (int i = -1; i <= 1; i += 2)
			{
				float angle = baseAngle + i * 0.06f;
				Projectile.NewProjectile(source, position, angle.ToRotationVector2() * speed, type, damage, knockback, player.whoAmI);
			}

			return false;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<UnraveledKnot>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 2)
				.AddIngredient(ModContent.ItemType<MothAmber>(), 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
