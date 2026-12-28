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
	public class TensionWire : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 30;
			Item.height = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 20;
			Item.useTime = 20;
			Item.autoReuse = false;
			Item.noMelee = true;
			Item.damage = 23;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 4f;
			Item.shoot = ModContent.ProjectileType<TensionWireProjectile>();
			Item.shootSpeed = 11.5f;
			Item.UseSound = SoundID.Item19;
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
				return player.GetModPlayer<WeaponSecondaryPlayer>().TensionWireDetonateCooldown <= 0;
			}
			return true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			// Right-click does not fire a new wire; it detonates placed wires in UseItem.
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
				if (secondary.TensionWireDetonateCooldown > 0)
				{
					return false;
				}
				int wireType = ModContent.ProjectileType<TensionWireProjectile>();
				int burstType = ModContent.ProjectileType<VeilPolishEchoBurst>();
				int detonated = 0;
				int burstDamage = System.Math.Max(1, (int)(player.GetWeaponDamage(Item) * 0.90f));
				for (int i = 0; i < Main.maxProjectiles; i++)
				{
					Projectile projectile = Main.projectile[i];
					if (projectile == null || !projectile.active || projectile.owner != player.whoAmI || projectile.type != wireType)
					{
						continue;
					}
					Vector2 center = projectile.Center;
					projectile.Kill();
					int index = Projectile.NewProjectile(player.GetSource_ItemUse(Item), center, Vector2.Zero, burstType, burstDamage, 2f, player.whoAmI);
					if (index >= 0 && index < Main.maxProjectiles)
					{
						Main.projectile[index].DamageType = DamageClass.Melee;
						Main.projectile[index].originalDamage = burstDamage;
					}
					detonated++;
				}
				if (detonated <= 0)
				{
					return false;
				}
				secondary.TensionWireDetonateCooldown = 3 * 60;
				SoundEngine.PlaySound(SoundID.Item14, player.Center);
				return true;
			}
			return null;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<NeedleFang>(), 1)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 2)
				.AddIngredient(ModContent.ItemType<MothAmber>(), 1)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
