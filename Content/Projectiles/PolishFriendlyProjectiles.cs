using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	public class VeilPolishBolt : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 130;
			Projectile.light = 0.4f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
		}

		public override void AI()
		{
			NPC target = null;
			int forcedTarget = (int)Projectile.ai[0] - 1;
			if (forcedTarget >= 0 && forcedTarget < Main.maxNPCs)
			{
				NPC forcedNpc = Main.npc[forcedTarget];
				if (forcedNpc != null && forcedNpc.active && !forcedNpc.friendly && !forcedNpc.townNPC && !forcedNpc.dontTakeDamage)
				{
					target = forcedNpc;
				}
			}
			target ??= FindTarget(Projectile.Center, 620f);
			if (target != null)
			{
				Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 7.2f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.075f);
			}
			Projectile.rotation += 0.22f;
			if (Main.rand.NextBool(3))
			{
				Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.GemTopaz, -Projectile.velocity * 0.1f, 100, default, 0.85f);
				dust.noGravity = true;
			}
		}

		internal static NPC FindTarget(Vector2 center, float maxRange)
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

	public class VeilPolishNeedle : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 4;
			Projectile.timeLeft = 70;
			Projectile.light = 0.35f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 2;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (Main.rand.NextBool(4))
			{
				Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.PinkTorch, Vector2.Zero, 100, default, 0.8f);
				dust.noGravity = true;
			}
		}
	}

	public class VeilPolishEchoBurst : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 16;
			Projectile.light = 0.5f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 999;
		}

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;
			Projectile.localAI[0]++;
			Vector2 center = Projectile.Center;
			float scale = 0.55f + Projectile.localAI[0] * 0.11f;
			Projectile.scale = scale;
			Projectile.width = (int)(24f * scale);
			Projectile.height = (int)(24f * scale);
			Projectile.position = center - new Vector2(Projectile.width * 0.5f, Projectile.height * 0.5f);
			Projectile.rotation += 0.12f;
			for (int i = 0; i < 2; i++)
			{
				float angle = Main.rand.NextFloat(MathHelper.TwoPi);
				Vector2 offset = angle.ToRotationVector2() * (18f * scale);
				Dust dust = Dust.NewDustPerfect(Projectile.Center + offset, DustID.GemAmethyst, offset.SafeNormalize(Vector2.Zero) * -0.7f, 100, default, 0.9f);
				dust.noGravity = true;
			}
		}
	}

	public class VeilPolishCrescent : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 28;
			Projectile.height = 28;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 26;
			Projectile.light = 0.45f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
		}

		public override void AI()
		{
			if (Projectile.localAI[0] == 0f && Projectile.ai[0] != 1f)
			{
				// Crescent slashes are the crowd-clear add-on for these four melee weapons,
				// so normal slashes are kept at 68% to preserve single-target weapon niches.
				// Heavy right-click slashes (ai[0] = 1) keep their explicit 1.5x damage.
				Projectile.damage = Math.Max(1, (int)(Projectile.damage * 0.68f));
				Projectile.originalDamage = Math.Max(1, (int)(Projectile.originalDamage * 0.68f));
			}
			Projectile.localAI[0]++;
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Projectile.velocity *= 0.965f;
			if (Projectile.velocity.LengthSquared() < 1.2f)
			{
				Projectile.Kill();
				return;
			}
			if (Main.rand.NextBool(3))
			{
				Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.GoldCoin, -Projectile.velocity * 0.1f, 100, default, 0.85f);
				dust.noGravity = true;
			}
		}
	}
}
