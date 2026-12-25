using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	public class OracleSeveringSlashProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 64;
			Projectile.height = 64;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 8;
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

	public class OracleGazeProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 70;
			Projectile.light = 0.5f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 2;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (Main.rand.NextBool(4))
			{
				Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.PinkTorch, Vector2.Zero, 100, default, 0.9f);
				dust.noGravity = true;
			}
		}
	}

	public class OracleProphecyBurstProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 130;
			Projectile.height = 130;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 44;
			Projectile.light = 0.55f;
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

			if (Projectile.ai[0] < 28f)
			{
				Projectile.friendly = false;
				Projectile.alpha = 180;
				if (Main.rand.NextBool(3))
				{
					Vector2 offset = Main.rand.NextVector2Circular(58f, 58f);
					Dust dust = Dust.NewDustPerfect(Projectile.Center + offset, DustID.PinkTorch, Vector2.Zero, 100, default, 0.9f);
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
				for (int i = 0; i < 22; i++)
				{
					Vector2 offset = Main.rand.NextVector2Circular(60f, 60f);
					Dust dust = Dust.NewDustPerfect(Projectile.Center + offset, DustID.GemAmethyst, offset * 0.06f, 100, default, 1.2f);
					dust.noGravity = true;
				}
			}
		}
	}

	public class OracleWeaveProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 5;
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
			Projectile.rotation += 0.26f;
			if (Projectile.ai[0] < 55f)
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
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.06f);
				}
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			target.AddBuff(BuffID.Daybreak, 180);
			NPC next = null;
			float best = 520f * 520f;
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
				Projectile.velocity = (next.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 14f;
				Projectile.timeLeft = System.Math.Max(Projectile.timeLeft, 30);
				Projectile.netUpdate = true;
			}
		}
	}
}
