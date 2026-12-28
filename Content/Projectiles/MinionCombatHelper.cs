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
			bool isSpoolworm = minionType == ModContent.ProjectileType<SpoolwormMinionProjectile>();
			bool isSentinel = minionType == ModContent.ProjectileType<LoomguardSentinelMinionProjectile>();
			bool isStarling = minionType == ModContent.ProjectileType<StarlingMinionProjectile>();
			bool isCourt = minionType == ModContent.ProjectileType<UnwovenCourtMinionProjectile>();
			bool isBurrowFang = minionType == ModContent.ProjectileType<BurrowFangMinionProjectile>();
			bool isChoirling = minionType == ModContent.ProjectileType<ChoirlingMinionProjectile>();
			bool isEnvoy = minionType == ModContent.ProjectileType<HeraldEnvoyMinionProjectile>();
			bool isEchoSummon = minionType == ModContent.ProjectileType<EchoSummonMinionProjectile>();
			bool special = isMothling || isWisp || isBrood || isTapestry || isSpoolworm || isSentinel || isStarling || isCourt
				|| isBurrowFang || isChoirling || isEnvoy || isEchoSummon;
			int windup = isMothling ? 6 : isWisp ? 10 : isBrood ? 12 : isTapestry ? 20 : isSpoolworm ? 8 : isSentinel ? 16 : isStarling ? 8 : isCourt ? 12 : isBurrowFang ? 10 : isChoirling ? 10 : isEnvoy ? 14 : isEchoSummon ? 16 : 0;
			int noiseDust = isTapestry || isBrood || isChoirling || isEnvoy || isEchoSummon ? DustID.GemAmethyst : isSentinel || isBurrowFang ? DustID.GemDiamond : isStarling ? DustID.GemSapphire : DustID.GemTopaz;

			if (special && minion.localAI[1] > 0f)
			{
				minion.localAI[1]--;
				float charge = 1f - Math.Clamp(minion.localAI[1] / windup, 0f, 1f);
				minion.scale = 1f + 0.16f * charge;
				if (Main.rand.NextBool(2))
				{
					float angle = Main.rand.NextFloat(MathHelper.TwoPi);
					Vector2 offset = angle.ToRotationVector2() * 28f;
					Dust dust = Dust.NewDustPerfect(minion.Center + offset, noiseDust, -offset * 0.08f, 100, default, 1f);
					dust.noGravity = true;
				}
				if (minion.localAI[1] <= 0f)
				{
					minion.scale = 1f;
					FireSpecialAttack(minion, target, isMothling, isWisp, isBrood, isTapestry, isSpoolworm, isSentinel, isStarling, isCourt, isBurrowFang, isChoirling, isEnvoy, isEchoSummon);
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

		private static void FireSpecialAttack(Projectile minion, NPC target, bool isMothling, bool isWisp, bool isBrood, bool isTapestry, bool isSpoolworm, bool isSentinel, bool isStarling, bool isCourt, bool isBurrowFang, bool isChoirling, bool isEnvoy, bool isEchoSummon)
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
				return;
			}

			if (isSpoolworm)
			{
				// H2 Spoolworm: two bouncing coil bolts in a narrow fork.
				int damage = Math.Max(1, (int)(baseDamage * 0.48f));
				for (int i = -1; i <= 1; i += 2)
				{
					int index = SpawnMinionBolt(minion, target, minion.Center + direction * 8f, direction.RotatedBy(i * 0.12f) * 12.5f, damage);
					if (index >= 0 && index < Main.maxProjectiles)
					{
						Main.projectile[index].penetrate = 2;
						Main.projectile[index].scale = 1.1f;
					}
				}
				return;
			}

			if (isSentinel)
			{
				// PM1 Loomguard Sentinel: one heavy piercing light lance.
				int damage = Math.Max(1, (int)(baseDamage * 0.95f));
				int index = SpawnMinionBolt(minion, target, minion.Center + direction * 12f, direction * 16f, damage);
				if (index >= 0 && index < Main.maxProjectiles)
				{
					Projectile bolt = Main.projectile[index];
					bolt.scale = 1.4f;
					bolt.penetrate = 4;
					bolt.timeLeft = 70;
					bolt.originalDamage = damage;
				}
				for (int i = 0; i < 8; i++)
				{
					float angle = MathHelper.TwoPi * i / 8f;
					Dust dust = Dust.NewDustPerfect(minion.Center + angle.ToRotationVector2() * 18f, DustID.GemDiamond, angle.ToRotationVector2() * 2f, 100, default, 1.05f);
					dust.noGravity = true;
				}
				return;
			}

			if (isStarling)
			{
				// PM3 Starling: five-bolt star fan.
				int damage = Math.Max(1, (int)(baseDamage * 0.30f));
				for (int i = -2; i <= 2; i++)
				{
					SpawnMinionBolt(minion, target, minion.Center + direction * 8f, direction.RotatedBy(i * 0.18f) * 12.5f, damage);
				}
				for (int i = 0; i < 6; i++)
				{
					float angle = MathHelper.TwoPi * i / 6f;
					Dust dust = Dust.NewDustPerfect(minion.Center + angle.ToRotationVector2() * 15f, DustID.GemSapphire, angle.ToRotationVector2() * 1.8f, 100, default, 0.95f);
					dust.noGravity = true;
				}
				return;
			}

			if (isCourt)
			{
				// PM6 Unwoven King's Court: two heavy crown shots at a fork.
				int damage = Math.Max(1, (int)(baseDamage * 0.58f));
				for (int i = -1; i <= 1; i += 2)
				{
					int index = SpawnMinionBolt(minion, target, minion.Center + direction * 10f, direction.RotatedBy(i * 0.24f) * 10.5f, damage);
					if (index >= 0 && index < Main.maxProjectiles)
					{
						Projectile bolt = Main.projectile[index];
						bolt.scale = 1.35f;
						bolt.penetrate = 3;
						bolt.originalDamage = damage;
					}
				}
				for (int i = 0; i < 8; i++)
				{
					float angle = MathHelper.TwoPi * i / 8f;
					Dust dust = Dust.NewDustPerfect(minion.Center + angle.ToRotationVector2() * 16f, DustID.GoldCoin, angle.ToRotationVector2() * 1.8f, 100, default, 1.0f);
					dust.noGravity = true;
				}
				return;
			}

			if (isBurrowFang)
			{
				// P2 Burrow Fang: double bite in an S-curved fork.
				int damage = Math.Max(1, (int)(baseDamage * 0.44f));
				for (int i = -1; i <= 1; i += 2)
				{
					Vector2 side = direction.RotatedBy(MathHelper.PiOver2) * (i * 10f);
					int index = SpawnMinionBolt(minion, target, minion.Center + side + direction * 8f, direction.RotatedBy(i * 0.20f) * 11f, damage);
					if (index >= 0 && index < Main.maxProjectiles)
					{
						Main.projectile[index].scale = 1.15f;
					}
				}
				for (int i = 0; i < 6; i++)
				{
					float angle = MathHelper.TwoPi * i / 6f;
					Dust dust = Dust.NewDustPerfect(minion.Center + angle.ToRotationVector2() * 14f, DustID.GemDiamond, angle.ToRotationVector2() * 1.8f, 100, default, 0.95f);
					dust.noGravity = true;
				}
				return;
			}

			if (isChoirling)
			{
				// H3 Choirling: one piercing sound lance.
				int damage = Math.Max(1, (int)(baseDamage * 0.85f));
				int index = SpawnMinionBolt(minion, target, minion.Center + direction * 10f, direction * 14f, damage);
				if (index >= 0 && index < Main.maxProjectiles)
				{
					Projectile bolt = Main.projectile[index];
					bolt.scale = 1.18f;
					bolt.penetrate = 4;
					bolt.timeLeft = 70;
					bolt.originalDamage = damage;
				}
				for (int i = 0; i < 8; i++)
				{
					float angle = MathHelper.TwoPi * i / 8f;
					Dust dust = Dust.NewDustPerfect(minion.Center + angle.ToRotationVector2() * 16f, DustID.GemAmethyst, angle.ToRotationVector2() * 1.8f, 100, default, 0.95f);
					dust.noGravity = true;
				}
				return;
			}

			if (isEnvoy)
			{
				// H5 Herald Envoy: twin bolts from two opposite rift points.
				int damage = Math.Max(1, (int)(baseDamage * 0.46f));
				Vector2 side = direction.RotatedBy(MathHelper.PiOver2) * 26f;
				for (int i = -1; i <= 1; i += 2)
				{
					Vector2 from = minion.Center + side * i;
					Vector2 aim = (target.Center - from).SafeNormalize(direction);
					SpawnMinionBolt(minion, target, from, aim * 10.5f, damage);
				}
				for (int i = 0; i < 6; i++)
				{
					float angle = MathHelper.TwoPi * i / 6f;
					Dust dust = Dust.NewDustPerfect(minion.Center + angle.ToRotationVector2() * 18f, DustID.GemAmethyst, angle.ToRotationVector2() * 1.7f, 100, default, 0.95f);
					dust.noGravity = true;
				}
				return;
			}

			if (isEchoSummon)
			{
				// PM5 Echo Summon: fast shot followed by a slower larger echo shot.
				int fastDamage = Math.Max(1, (int)(baseDamage * 0.50f));
				int echoDamage = Math.Max(1, (int)(baseDamage * 0.56f));
				int fastIndex = SpawnMinionBolt(minion, target, minion.Center + direction * 10f, direction * 13f, fastDamage);
				if (fastIndex >= 0 && fastIndex < Main.maxProjectiles)
				{
					Main.projectile[fastIndex].scale = 0.95f;
				}
				Vector2 echoOrigin = minion.Center - direction * 22f;
				Vector2 echoAim = (target.Center - echoOrigin).SafeNormalize(direction);
				int echoIndex = SpawnMinionBolt(minion, target, echoOrigin, echoAim * 8.2f, echoDamage);
				if (echoIndex >= 0 && echoIndex < Main.maxProjectiles)
				{
					Projectile bolt = Main.projectile[echoIndex];
					bolt.scale = 1.3f;
					bolt.penetrate = 2;
					bolt.originalDamage = echoDamage;
				}
				for (int i = 0; i < 8; i++)
				{
					float angle = MathHelper.TwoPi * i / 8f;
					Dust dust = Dust.NewDustPerfect(minion.Center + angle.ToRotationVector2() * 17f, DustID.PurpleTorch, angle.ToRotationVector2() * 1.6f, 100, default, 1.0f);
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
