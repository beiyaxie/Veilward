using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	/// <summary>
	/// Shared combat helper for Veilward minions. Minions without their own attack AI call this while
	/// they have a target; it periodically fires a homing summon bolt scaled from the minion's damage.
	/// </summary>
	public static class MinionCombatHelper
	{
		public static void Attack(Projectile minion, NPC target)
		{
			if (minion == null || target == null || !target.active || target.friendly || target.townNPC ||
				target.life <= 0 || target.dontTakeDamage || target.immortal)
			{
				return;
			}
			if (minion.owner != Main.myPlayer)
			{
				return;
			}

			minion.localAI[0]++;
			int interval = System.Math.Max(16, 46 - minion.width / 2);
			if (minion.localAI[0] < interval)
			{
				return;
			}
			minion.localAI[0] = 0;

			int baseDamage = minion.damage;
			if (baseDamage <= 0)
			{
				baseDamage = minion.originalDamage;
			}
			if (baseDamage <= 0)
			{
				return;
			}

			int shotDamage = System.Math.Max(1, (int)(baseDamage * 0.65f));
			Vector2 direction = (target.Center - minion.Center).SafeNormalize(Vector2.UnitX);
			Vector2 spawnPosition = minion.Center + direction * 10f;
			int boltIndex = Projectile.NewProjectile(minion.GetSource_FromThis(), spawnPosition, direction * 11f,
				ModContent.ProjectileType<MinionBoltProjectile>(), shotDamage, 2f, minion.owner, target.whoAmI);
			if (boltIndex >= 0 && boltIndex < Main.maxProjectiles)
			{
				Main.projectile[boltIndex].originalDamage = shotDamage;
			}
		}
	}
}
