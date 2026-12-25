using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	public class EchoBurstProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 120;
			Projectile.height = 120;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 14;
			Projectile.light = 0.5f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
		}

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;
			Projectile.rotation += 0.05f;
			if (Main.rand.NextBool(2))
			{
				Vector2 offset = Main.rand.NextVector2Circular(54f, 54f);
				Dust dust = Dust.NewDustPerfect(Projectile.Center + offset, DustID.GemAmethyst, offset * -0.03f, 100, default, 1.05f);
				dust.noGravity = true;
			}
		}
	}

	public class EchoBoltProjectile : ModProjectile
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
			Projectile.light = 0.5f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
		}

		public override void AI()
		{
			Projectile.rotation += 0.12f;
		}
	}

	public class EchoRushProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 100;
			Projectile.light = 0.5f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 2;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (Main.rand.NextBool(3))
			{
				Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.PurpleTorch, Vector2.Zero, 100, default, 1f);
				dust.noGravity = true;
			}
		}
	}

	public class EchoMarkProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 70;
			Projectile.height = 70;
			Projectile.hostile = false;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
			Projectile.light = 0.4f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
		}

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;
			Projectile.ai[0]++;
			Projectile.rotation += 0.03f;

			if (Main.rand.NextBool(2))
			{
				Vector2 offset = Main.rand.NextVector2Circular(32f, 32f);
				Dust dust = Dust.NewDustPerfect(Projectile.Center + offset, DustID.PinkTorch, offset * -0.03f, 100, default, 1f);
				dust.noGravity = true;
			}

			if (Projectile.ai[0] >= 110f && Main.netMode != NetmodeID.MultiplayerClient)
			{
				int type = ModContent.ProjectileType<EchoBurstProjectile>();
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, type, Projectile.damage, 0f);
				Projectile.Kill();
			}
		}
	}

	public class EchoWallProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 36;
			Projectile.height = 280;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
			Projectile.light = 0.5f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
		}

		public override void AI()
		{
			Projectile.rotation = 0f;
			if (Main.rand.NextBool(2))
			{
				Vector2 offset = new Vector2(Main.rand.Next(-14, 15), Main.rand.Next(-130, 131));
				Dust dust = Dust.NewDustPerfect(Projectile.Center + offset, DustID.GemAmethyst, Vector2.Zero, 100, default, 1f);
				dust.noGravity = true;
			}
		}
	}
}
