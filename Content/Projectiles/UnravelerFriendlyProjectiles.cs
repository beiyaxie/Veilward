using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	public class UnravelersEndSlashProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 72;
			Projectile.height = 72;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 10;
			Projectile.timeLeft = 20;
			Projectile.light = 0.55f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation();
			Projectile.velocity *= 0.96f;
		}
	}

	public class LastThreadArrowProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 4;
			Projectile.timeLeft = 90;
			Projectile.light = 0.5f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = true;
			Projectile.extraUpdates = 2;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Projectile.velocity.Y += 0.01f;
		}
	}

	public class UnravelerStaffBoltProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 22;
			Projectile.height = 22;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 4;
			Projectile.timeLeft = 110;
			Projectile.light = 0.6f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
		}

		public override void AI()
		{
			Projectile.rotation += 0.13f;
			if (Projectile.ai[0] < 40f)
			{
				Projectile.ai[0]++;
				NPC target = null;
				float best = 580f * 580f;
				for (int i = 0; i < Main.maxNPCs; i++)
				{
					NPC npc = Main.npc[i];
					if (npc == null || !npc.active || npc.friendly || npc.townNPC || npc.life <= 0 || npc.dontTakeDamage || npc.immortal)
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
					Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 14f;
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.055f);
				}
			}
			if (Main.rand.NextBool(4))
			{
				Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.GemAmethyst, Vector2.Zero, 100, default, 0.9f);
				dust.noGravity = true;
			}
		}
	}

	public class EndOfTapestryProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 6;
			Projectile.timeLeft = 90;
			Projectile.light = 0.5f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 8;
		}

		public override void AI()
		{
			Projectile.rotation += 0.28f;
			if (Projectile.ai[0] < 60f)
			{
				Projectile.ai[0]++;
				NPC target = null;
				float best = 620f * 620f;
				for (int i = 0; i < Main.maxNPCs; i++)
				{
					NPC npc = Main.npc[i];
					if (npc == null || !npc.active || npc.friendly || npc.townNPC || npc.life <= 0 || npc.dontTakeDamage || npc.immortal)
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
					Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 15f;
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.06f);
				}
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			target.AddBuff(BuffID.Daybreak, 180);
			NPC next = null;
			float best = 560f * 560f;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc == null || !npc.active || npc.whoAmI == target.whoAmI || npc.friendly || npc.townNPC || npc.life <= 0 || npc.dontTakeDamage || npc.immortal)
				{
					continue;
				}
				float d = Vector2.DistanceSquared(npc.Center, Projectile.Center);
				if (d < best)
				{
					best = d;
					next = npc;
				}
			}
			if (next != null)
			{
				Projectile.velocity = (next.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 15f;
				Projectile.timeLeft = System.Math.Max(Projectile.timeLeft, 30);
				Projectile.netUpdate = true;
			}
		}
	}
}
