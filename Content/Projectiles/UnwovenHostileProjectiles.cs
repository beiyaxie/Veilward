using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	public class UnwovenBeamProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 90;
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

	public class UnwovenDomainProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 260;
			Projectile.height = 260;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 300;
			Projectile.light = 0.35f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.alpha = 70;
		}

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;
			Projectile.rotation += 0.01f;
			if (Main.rand.NextBool(2))
			{
				Vector2 offset = Main.rand.NextVector2Circular(122f, 122f);
				Dust dust = Dust.NewDustPerfect(Projectile.Center + offset, DustID.GoldCoin, offset * -0.02f, 100, default, 1.05f);
				dust.noGravity = true;
			}
		}
	}
}
