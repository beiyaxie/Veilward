using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	public class HeraldBeamProjectile : ModProjectile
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
			Projectile.light = 0.5f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 2;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}
	}

	public class HeraldRiftProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 86;
			Projectile.height = 86;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 16;
			Projectile.light = 0.6f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
		}

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;
			Projectile.rotation += 0.06f;
			if (Main.rand.NextBool(2))
			{
				Vector2 offset = Main.rand.NextVector2Circular(38f, 38f);
				Dust dust = Dust.NewDustPerfect(Projectile.Center + offset, DustID.PurpleTorch, offset * -0.04f, 100, default, 1.1f);
				dust.noGravity = true;
			}
		}
	}

	public class HeraldTideProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 48;
			Projectile.height = 56;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
			Projectile.light = 0.3f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
		}

		public override void AI()
		{
			Projectile.rotation = 0f;
			if (Main.rand.NextBool(3))
			{
				Dust dust = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(20f, 24f), DustID.GemAmethyst, new Vector2(-Projectile.velocity.X * 0.1f, -1f), 100, default, 1f);
				dust.noGravity = true;
			}
		}
	}
}
