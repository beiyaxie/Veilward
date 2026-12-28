using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Projectiles;

namespace Veilward.Content.Items.Weapons
{
	/// <summary>
	/// Common summon staff base: left-click spawns the minion projectile with originalDamage preserved;
	/// right-click issues a Focus Command volley from all active minions (4s cooldown, 9AJ).
	/// </summary>
	public abstract class VeilwardSummonWeapon : ModItem
	{
		public override bool AltFunctionUse(Player player)
		{
			return true;
		}

		public override bool CanUseItem(Player player)
		{
			if (player.altFunctionUse == 2)
			{
				if (player.GetModPlayer<WeaponSecondaryPlayer>().SummonCommandCooldown > 0)
				{
					return false;
				}
				NPC target = FindEnemy(Main.MouseWorld, 1200f) ?? FindEnemy(player.Center, 1000f);
				return target != null && HasActiveMinion(player);
			}
			return true;
		}

		private static bool HasActiveMinion(Player player)
		{
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile minion = Main.projectile[i];
				if (minion != null && minion.active && minion.owner == player.whoAmI
					&& (minion.minion || minion.DamageType == DamageClass.Summon))
				{
					return true;
				}
			}
			return false;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			if (player.altFunctionUse == 2)
			{
				NPC target = FindEnemy(Main.MouseWorld, 1200f) ?? FindEnemy(player.Center, 1000f);
				if (target == null)
				{
					return false;
				}
				int fired = 0;
				int boltType = ModContent.ProjectileType<VeilPolishBolt>();
				int boltDamage = System.Math.Max(1, (int)player.GetTotalDamage(DamageClass.Summon).ApplyTo(12f));
				for (int i = 0; i < Main.maxProjectiles && fired < 8; i++)
				{
					Projectile minion = Main.projectile[i];
					if (minion == null || !minion.active || minion.owner != player.whoAmI)
					{
						continue;
					}
					if (!minion.minion && minion.DamageType != DamageClass.Summon)
					{
						continue;
					}
					Vector2 direction = (target.Center - minion.Center).SafeNormalize(Vector2.UnitX);
					int index = Projectile.NewProjectile(source, minion.Center, direction * 9f, boltType, boltDamage, 1f, player.whoAmI, target.whoAmI + 1);
					if (index >= 0 && index < Main.maxProjectiles)
					{
						Main.projectile[index].DamageType = DamageClass.Summon;
						Main.projectile[index].originalDamage = boltDamage;
					}
					fired++;
				}
				if (fired <= 0)
				{
					return false;
				}
				player.GetModPlayer<WeaponSecondaryPlayer>().SummonCommandCooldown = 4 * 60;
				if (player.whoAmI == Main.myPlayer)
				{
					SoundEngine.PlaySound(SoundID.Item44, target.Center);
					for (int i = 0; i < 10; i++)
					{
						float angle = MathHelper.TwoPi * i / 10f;
						Vector2 offset = angle.ToRotationVector2() * 28f;
						Dust dust = Dust.NewDustPerfect(target.Center + offset, DustID.GemAmethyst, offset.SafeNormalize(Vector2.Zero) * -1.4f, 110, default, 1.05f);
						dust.noGravity = true;
					}
				}
				return false;
			}

			player.AddBuff(Item.buffType, Item.buffTime);
			Projectile minionProjectile = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI);
			minionProjectile.originalDamage = Item.damage;
			return false;
		}

		private static NPC FindEnemy(Vector2 center, float maxRange)
		{
			NPC target = null;
			float best = maxRange * maxRange;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc == null || !npc.active || npc.friendly || npc.townNPC || npc.dontTakeDamage)
				{
					continue;
				}
				float distance = Vector2.DistanceSquared(npc.Center, center);
				if (distance < best)
				{
					best = distance;
					target = npc;
				}
			}
			return target;
		}
	}
}
