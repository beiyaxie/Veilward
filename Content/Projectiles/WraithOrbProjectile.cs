using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	public class WraithOrbProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 300;
			Projectile.light = 0.55f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
		}

		public override void AI()
		{
			if (Projectile.ai[0] < 180f)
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
					Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 5.5f;
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.03f);
				}
			}
			Projectile.rotation += 0.08f;
		}
	}
}
