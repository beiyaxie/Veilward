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
	public class NeedlefangRepeater : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 40;
			Item.height = 30;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 14;
			Item.useTime = 14;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 18;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 2.5f;
			Item.shoot = ModContent.ProjectileType<NeedleBoltProjectile>();
			Item.shootSpeed = 14f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 1);
		}

		public override bool AltFunctionUse(Player player)
		{
			return true;
		}

		public override bool CanUseItem(Player player)
		{
			if (player.altFunctionUse == 2)
			{
				return player.GetModPlayer<WeaponSecondaryPlayer>().NeedlefangRepeaterLanceCooldown <= 0;
			}
			return true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			if (player.altFunctionUse == 2)
			{
				// Right-click piercing lance: 1.35x damage, faster, penetrates 3 (0.75s cooldown).
				player.GetModPlayer<WeaponSecondaryPlayer>().NeedlefangRepeaterLanceCooldown = 45;
				int heavyDamage = System.Math.Max(1, (int)(damage * 1.35f));
				int index = Projectile.NewProjectile(source, position, direction * velocity.Length() * 1.2f, type, heavyDamage, knockback, player.whoAmI);
				if (index >= 0 && index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = 3;
					Main.projectile[index].scale = 1.4f;
					Main.projectile[index].originalDamage = heavyDamage;
				}
				SoundEngine.PlaySound(SoundID.Item5, player.Center);
				return false;
			}
			Projectile.NewProjectile(source, position, direction * velocity.Length(), type, damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<NeedleFang>(), 1)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 3)
				.AddIngredient(ModContent.ItemType<MothAmber>(), 1)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
