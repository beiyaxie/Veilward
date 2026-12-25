using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	public class MothqueenAscendantNeedleProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 160;
			Projectile.light = 0.4f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (Main.rand.NextBool(5))
			{
				Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.GemTopaz, Vector2.Zero, 100, default, 0.9f);
				dust.noGravity = true;
			}
		}
	}

	public class MothqueenScaleFieldProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 190;
			Projectile.height = 190;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 150;
			Projectile.light = 0.35f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.alpha = 80;
		}

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;
			Projectile.rotation += 0.02f;
			if (Main.rand.NextBool(2))
			{
				Vector2 offset = Main.rand.NextVector2Circular(88f, 88f);
				Dust dust = Dust.NewDustPerfect(Projectile.Center + offset, DustID.GemTopaz, offset * -0.02f, 100, default, 1.05f);
				dust.noGravity = true;
			}
		}
	}

	public class MothqueenHomingNeedleProjectile : ModProjectile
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
			if (Projectile.ai[0] < 150f)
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
					Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 5.4f;
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.028f);
				}
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}
	}
}
