using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	public class AscendantOrbProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 220;
			Projectile.light = 0.55f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
		}

		public override void AI()
		{
			float turn = Projectile.ai[0] >= 0f ? 0.011f : -0.011f;
			Projectile.velocity = Projectile.velocity.RotatedBy(turn);
			Projectile.rotation += 0.16f;
			if (Main.rand.NextBool(5))
			{
				Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.GemTopaz, Vector2.Zero, 100, default, 0.9f);
				dust.noGravity = true;
			}
		}
	}

	public class AscendantBeamProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 130;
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
}
