using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	public class SpoolFangProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 32;
			Projectile.light = 0.25f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = true;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Projectile.velocity.Y += 0.08f;
		}
	}

	public class SpoolCannonProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 240;
			Projectile.light = 0.35f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = true;
		}

		public override void AI()
		{
			Projectile.rotation += 0.18f;
			Projectile.velocity.Y += 0.11f;
		}

		public override bool OnTileCollide(Vector2 oldVelocity)
		{
			Projectile.ai[0]++;
			if (Projectile.ai[0] > 4f)
			{
				return true;
			}

			if (Projectile.velocity.X != oldVelocity.X)
			{
				Projectile.velocity.X = -oldVelocity.X * 0.55f;
			}
			if (Projectile.velocity.Y != oldVelocity.Y)
			{
				Projectile.velocity.Y = -oldVelocity.Y * 0.55f;
			}
			if (Projectile.velocity.LengthSquared() < 2.2f * 2.2f)
			{
				return true;
			}
			return false;
		}
	}

	public class SpoolCoilBoltProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 170;
			Projectile.light = 0.4f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
		}

		public override void AI()
		{
			Projectile.rotation += 0.18f;
			if (Main.rand.NextBool(5))
			{
				Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.GemTopaz, Vector2.Zero, 90, default, 0.8f);
				dust.noGravity = true;
			}
		}
	}

	public class SpoolChainProjectile : ModProjectile
	{
		public override void SetStaticDefaults()
		{
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults()
		{
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 4;
			Projectile.timeLeft = 70;
			Projectile.light = 0.35f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 10;
		}

		public override void AI()
		{
			Projectile.rotation += 0.3f;
			Projectile.ai[0]++;
			Player player = Main.player[Projectile.owner];
			if (Projectile.ai[0] > 16f && player != null && player.active)
			{
				Vector2 desired = (player.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 18f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.09f);
				if (Vector2.Distance(Projectile.Center, player.Center) < 28f)
				{
					Projectile.Kill();
				}
			}
		}
	}
}
