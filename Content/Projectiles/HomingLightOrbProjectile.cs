using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	public class HomingLightOrbProjectile : ModProjectile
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
			Projectile.light = 0.7f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
		}

		public override void AI()
		{
			Player target = null;
			float bestDistance = float.MaxValue;
			for (int i = 0; i < Main.maxPlayers; i++)
			{
				Player player = Main.player[i];
				if (player == null || !player.active || player.dead)
				{
					continue;
				}

				float distance = Vector2.DistanceSquared(player.Center, Projectile.Center);
				if (distance < bestDistance)
				{
					bestDistance = distance;
					target = player;
				}
			}

			if (target != null && Projectile.ai[0] < 150f)
			{
				Projectile.ai[0]++;
				Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 3.2f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.022f);
			}

			Projectile.rotation += 0.08f;
			Lighting.AddLight(Projectile.Center, 0.85f, 0.75f, 0.4f);

			if (Main.rand.NextBool(4))
			{
				Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.GemTopaz, -Projectile.velocity * 0.15f, 120, default, 0.8f);
				dust.noGravity = true;
			}
		}
	}
}
