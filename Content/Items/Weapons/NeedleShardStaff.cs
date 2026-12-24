using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.Projectiles;

namespace Veilward.Content.Items.Weapons
{
	public class NeedleShardStaff : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 30;
			Item.height = 30;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 24;
			Item.useTime = 24;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 19;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 9;
			Item.knockBack = 3f;
			Item.shoot = ModContent.ProjectileType<NeedleShardProjectile>();
			Item.shootSpeed = 10f;
			Item.UseSound = SoundID.Item20;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 1);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			float baseAngle = direction.ToRotation();
			float speed = velocity.Length();

			for (int i = -1; i <= 1; i++)
			{
				float angle = baseAngle + i * 0.12f;
				Projectile.NewProjectile(source, position, angle.ToRotationVector2() * speed, type, damage, knockback, player.whoAmI);
			}

			return false;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<NeedleFang>(), 1)
				.AddIngredient(ModContent.ItemType<Veilbloom>(), 2)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
