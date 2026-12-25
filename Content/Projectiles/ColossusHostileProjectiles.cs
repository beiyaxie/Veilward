using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	public class ColossusFistProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 36;
			Projectile.height = 36;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 90;
			Projectile.light = 0.3f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = true;
		}

		public override void AI()
		{
			Projectile.velocity.Y = MathHelper.Min(Projectile.velocity.Y + 0.9f, 18f);
			Projectile.rotation += 0.08f;
			if (Main.rand.NextBool(3))
			{
				Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.Stone, new Vector2(0f, -1.5f), 100, default, 1f);
				dust.noGravity = true;
			}
		}

		public override bool OnTileCollide(Vector2 oldVelocity)
		{
			if (Main.netMode != NetmodeID.MultiplayerClient)
			{
				int type = ModContent.ProjectileType<ColossusShockwaveProjectile>();
				int damage = System.Math.Max(1, (int)(Projectile.damage * 0.7f));
				Vector2 spawn = Projectile.Center + new Vector2(0f, 8f);
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), spawn, new Vector2(-7.5f, 0f), type, damage, 0f);
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), spawn, new Vector2(7.5f, 0f), type, damage, 0f);
			}
			return true;
		}
	}

	public class ColossusShockwaveProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 24;
			Projectile.height = 20;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 55;
			Projectile.light = 0.25f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
		}

		public override void AI()
		{
			Projectile.velocity.X *= 0.96f;
			Projectile.rotation = 0f;
		}
	}

	public class ColossusStitchProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 170;
			Projectile.light = 0.4f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}
	}

	public class ColossusRayProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 110;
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
