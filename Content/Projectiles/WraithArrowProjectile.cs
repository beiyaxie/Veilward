using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	public class WraithArrowProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 10;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 180;
			Projectile.light = 0.35f;
			Projectile.ignoreWater = true;
			Projectile.extraUpdates = 1;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}
	}

	public class WraithBoltProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 180;
			Projectile.light = 0.5f;
			Projectile.ignoreWater = true;
			Projectile.extraUpdates = 1;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}
	}

	public class WraithThreadProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 200;
			Projectile.light = 0.4f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
		}

		public override void AI()
		{
			Projectile.rotation += 0.25f;
			if (Projectile.ai[0] < 40f)
			{
				Projectile.ai[0]++;
				NPC target = null;
				float best = 500f * 500f;
				for (int i = 0; i < Main.maxNPCs; i++)
				{
					NPC npc = Main.npc[i];
					if (npc == null || !npc.active || npc.friendly || npc.townNPC || npc.dontTakeDamage)
					{
						continue;
					}
					float d = Vector2.DistanceSquared(npc.Center, Projectile.Center);
					if (d < best)
					{
						best = d;
						target = npc;
					}
				}
				if (target != null)
				{
					Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 12f;
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.05f);
				}
			}
		}
	}
}
