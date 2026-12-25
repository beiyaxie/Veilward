using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Buffs;

namespace Veilward.Content.Projectiles
{
	public class WraithSpindleProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 260;
			Projectile.light = 0.5f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
		}

		public override void AI()
		{
			if (Projectile.ai[0] < 150f)
			{
				Projectile.ai[0]++;
				Player target = FindPlayer();
				if (target != null)
				{
					Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 7.5f;
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.022f);
				}
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		private Player FindPlayer()
		{
			Player result = null;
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
					result = p;
				}
			}
			return result;
		}
	}
}
