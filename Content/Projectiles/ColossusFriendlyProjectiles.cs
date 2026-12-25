using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	public class ColossusNeedleProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 24;
			Projectile.light = 0.35f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}
	}

	public class StitchworkCannonProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 220;
			Projectile.light = 0.4f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = true;
		}

		public override void AI()
		{
			Projectile.rotation += 0.11f;
			Projectile.velocity.Y += 0.08f;
			if (Main.rand.NextBool(4))
			{
				Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.GoldCoin, Vector2.Zero, 100, default, 0.9f);
				dust.noGravity = true;
			}
		}
	}

	public class StitchSigilProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 90;
			Projectile.height = 90;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 44;
			Projectile.light = 0.5f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.netImportant = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 60;
		}

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;
			Projectile.ai[0]++;

			if (Projectile.ai[0] < 30f)
			{
				Projectile.friendly = false;
				Projectile.alpha = 180;
				if (Main.rand.NextBool(3))
				{
					Vector2 offset = Main.rand.NextVector2Circular(40f, 40f);
					Dust dust = Dust.NewDustPerfect(Projectile.Center + offset, DustID.GemAmethyst, Vector2.Zero, 100, default, 0.9f);
					dust.noGravity = true;
				}
				return;
			}

			if (Projectile.localAI[0] == 0f)
			{
				Projectile.localAI[0] = 1f;
				Projectile.friendly = true;
				Projectile.alpha = 0;
				Projectile.timeLeft = 10;
				for (int i = 0; i < 18; i++)
				{
					Vector2 offset = Main.rand.NextVector2Circular(42f, 42f);
					Dust dust = Dust.NewDustPerfect(Projectile.Center + offset, DustID.PurpleTorch, offset * 0.06f, 100, default, 1.2f);
					dust.noGravity = true;
				}
			}
		}
	}

	public class ColossusAnchorProjectile : ModProjectile
	{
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
			Projectile.rotation += 0.22f;
			Projectile.ai[0]++;
			Player player = Main.player[Projectile.owner];
			if (Projectile.ai[0] > 18f && player != null && player.active)
			{
				Vector2 desired = (player.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 14f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.09f);
				if (Vector2.Distance(Projectile.Center, player.Center) < 28f)
				{
					Projectile.Kill();
				}
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			target.AddBuff(BuffID.Slow, 120);
			target.velocity *= 0.7f;
		}
	}
}
