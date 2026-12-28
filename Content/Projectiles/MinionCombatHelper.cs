using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Buffs;

namespace Veilward.Content.Projectiles
{
	/// <summary>
	/// Shared combat helper for Veilward minions. Standard minions fire a homing summon bolt;
	/// four representative minions have distinct attack shapes and visible wind-up animations.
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

			int minionType = minion.type;
			bool isMothling = minionType == ModContent.ProjectileType<MothlingMinionProjectile>();
			bool isWisp = minionType == ModContent.ProjectileType<SpindleWispMinionProjectile>();
			bool isBrood = minionType == ModContent.ProjectileType<MothqueenBroodMinionProjectile>();
			bool isTapestry = minionType == ModContent.ProjectileType<FinalTapestryMinionProjectile>();
			bool special = isMothling || isWisp || isBrood || isTapestry;
			int windup = isMothling ? 6 : isWisp ? 10 : isBrood ? 12 : isTapestry ? 20 : 0;

			if (special && minion.localAI[1] > 0f)
			{
				minion.localAI[1]--;
				float charge = 1f - Math.Clamp(minion.localAI[1] / windup, 0f, 1f);
				minion.scale = 1f + 0.16f * charge;
				if (Main.rand.NextBool(2))
				{
					float angle = Main.rand.NextFloat(MathHelper.TwoPi);
					Vector2 offset = angle.ToRotationVector2() * 28f;
					Dust dust = Dust.NewDustPerfect(minion.Center + offset, isTapestry ? DustID.GemAmethyst : DustID.GemTopaz, -offset * 0.08f, 100, default, 1f);
					dust.noGravity = true;
				}
				if (minion.localAI[1] <= 0f)
				{
					minion.scale = 1f;
					FireSpecialAttack(minion, target, isMothling, isWisp, isBrood, isTapestry);
				}
				return;
			}

			minion.localAI[0]++;
			int interval = Math.Max(16, 46 - minion.width / 2);
			if (isTapestry)
			{
				interval += 24;
			}
			else if (isMothling)
			{
				interval = Math.Max(20, interval - 4);
			}
			Player owner = minion.owner >= 0 && minion.owner < Main.maxPlayers ? Main.player[minion.owner] : null;
			if (owner != null && owner.active && owner.HasBuff(ModContent.BuffType<CommandersOrdersBuff>()))
			{
				// Command feedback: Weavers Command Whistle focus order grants 20% minion attack speed for 3 seconds.
				interval = Math.Max(10, (int)Math.Round(interval * 0.80f));
			}
			if (minion.localAI[0] < interval)
			{
				return;
			}
			minion.localAI[0] = 0;

			if (special)
			{
				minion.localAI[1] = windup;
				return;
			}

			int baseDamage = GetBaseDamage(minion);
			if (baseDamage <= 0)
			{
				return;
			}
			int shotDamage = Math.Max(1, (int)(baseDamage * 0.65f));
			Vector2 direction = (target.Center - minion.Center).SafeNormalize(Vector2.UnitX);
			Vector2 spawnPosition = minion.Center + direction * 10f;
			SpawnMinionBolt(minion, target, spawnPosition, direction * 11f, shotDamage);
		}

		private static void FireSpecialAttack(Projectile minion, NPC target, bool isMothling, bool isWisp, bool isBrood, bool isTapestry)
		{
			int baseDamage = GetBaseDamage(minion);
			if (baseDamage <= 0)
			{
				return;
			}
			Vector2 direction = (target.Center - minion.Center).SafeNormalize(Vector2.UnitX);

			if (isMothling)
			{
				// P1 Mothling: melee lunge through the target with a bright dust streak.
				minion.velocity = direction * 17f;
				for (int i = 0; i < 8; i++)
				{
					Dust dust = Dust.NewDustPerfect(minion.Center - direction * (i * 4f), DustID.GemTopaz, -direction * 1.6f, 100, default, 1.05f);
					dust.noGravity = true;
				}
				return;
			}

			if (isWisp)
			{
				// H1 Spindle Wisp: 3-bolt fan volley.
				int damage = Math.Max(1, (int)(baseDamage * 0.42f));
				for (int i = -1; i <= 1; i++)
				{
					Vector2 velocity = direction.RotatedBy(i * 0.22f) * 11f;
					SpawnMinionBolt(minion, target, minion.Center + direction * 8f, velocity, damage);
				}
				return;
			}

			if (isBrood)
			{
				// PM2 Mothqueen Brood: ring of four curving bolts that converge on the target.
				int damage = Math.Max(1, (int)(baseDamage * 0.35f));
				float offsetAngle = Main.rand.NextFloat(MathHelper.TwoPi);
				for (int i = 0; i < 4; i++)
				{
					Vector2 velocity = (offsetAngle + MathHelper.TwoPi * i / 4f).ToRotationVector2() * 5.5f;
					SpawnMinionBolt(minion, target, minion.Center, velocity, damage);
				}
				return;
			}

			if (isTapestry)
			{
				// PM7 Final Tapestry: slow charged heavy piercing bolt.
				int damage = Math.Max(1, (int)(baseDamage * 1.15f));
				int index = SpawnMinionBolt(minion, target, minion.Center + direction * 12f, direction * 13f, damage);
				if (index >= 0 && index < Main.maxProjectiles)
				{
					Projectile bolt = Main.projectile[index];
					bolt.scale = 1.7f;
					bolt.penetrate = 3;
					bolt.timeLeft = 80;
					bolt.originalDamage = damage;
				}
				for (int i = 0; i < 10; i++)
				{
					float angle = MathHelper.TwoPi * i / 10f;
					Dust dust = Dust.NewDustPerfect(minion.Center + angle.ToRotationVector2() * 18f, DustID.GemAmethyst, angle.ToRotationVector2() * 2f, 100, default, 1.1f);
					dust.noGravity = true;
				}
			}
		}

		private static int GetBaseDamage(Projectile minion)
		{
			int baseDamage = minion.damage;
			if (baseDamage <= 0)
			{
				baseDamage = minion.originalDamage;
			}
			return baseDamage;
		}

		private static int SpawnMinionBolt(Projectile minion, NPC target, Vector2 position, Vector2 velocity, int damage)
		{
			if (damage <= 0)
			{
				return -1;
			}
			int boltIndex = Projectile.NewProjectile(minion.GetSource_FromThis(), position, velocity,
				ModContent.ProjectileType<MinionBoltProjectile>(), damage, 2f, minion.owner, target.whoAmI);
			if (boltIndex >= 0 && boltIndex < Main.maxProjectiles)
			{
				Main.projectile[boltIndex].originalDamage = damage;
			}
			return boltIndex;
		}
	}
}
