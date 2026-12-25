using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Veilward.Content.NPCs.Bosses;

namespace Veilward.Content.Projectiles
{
	public class StarBeamProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 140;
			Projectile.light = 0.55f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 2;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}
	}

	public class StarOrbitProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 240;
			Projectile.light = 0.5f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.netImportant = true;
		}

		public override void AI()
		{
			NPC boss = null;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc != null && npc.active && npc.type == ModContent.NPCType<TheSpindleOfStars>())
				{
					boss = npc;
					break;
				}
			}

			if (boss == null)
			{
				Projectile.Kill();
				return;
			}

			float radius = Projectile.ai[1];
			float speed = Projectile.ai[2];
			float angle = Projectile.ai[0] + Main.GlobalTimeWrappedHourly * speed;
			Vector2 targetCenter = boss.Center + angle.ToRotationVector2() * radius;
			Vector2 next = boss.Center + (angle + speed * 0.5f).ToRotationVector2() * radius;
			Projectile.Center = targetCenter;
			Projectile.velocity = (next - targetCenter).SafeNormalize(Vector2.UnitX) * 4f;
			Projectile.rotation += 0.12f;

			if (Main.rand.NextBool(4))
			{
				Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.GemSapphire, Vector2.Zero, 100, default, 0.9f);
				dust.noGravity = true;
			}
		}
	}

	public class StarHomingProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 230;
			Projectile.light = 0.5f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
		}

		public override void AI()
		{
			if (Projectile.ai[0] < 140f)
			{
				Projectile.ai[0]++;
				Player target = null;
				float best = float.MaxValue;
				for (int i = 0; i < Main.maxPlayers; i++)
				{
					Player p = Main.player[i];
					if (p == null || !p.active || p.dead)
					{
						continue;
					}
					float d = Vector2.DistanceSquared(p.Center, Projectile.Center);
					if (d < best)
					{
						best = d;
						target = p;
					}
				}
				if (target != null)
				{
					Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 5.2f;
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.028f);
				}
			}
			Projectile.rotation += 0.1f;
		}
	}
}
