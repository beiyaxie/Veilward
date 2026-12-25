using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	public class UnwovenEdgeSlashProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 68;
			Projectile.height = 68;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 9;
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

	public class UnwovenArbalestBoltProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 80;
			Projectile.light = 0.5f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = true;
			Projectile.extraUpdates = 1;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}
	}

	public class UnwovenCrownBoltProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 100;
			Projectile.light = 0.55f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
		}

		public override void AI()
		{
			Projectile.rotation += 0.12f;
			if (Projectile.ai[0] < 45f)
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
					Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 12f;
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.055f);
				}
			}
		}
	}

	public class UnwovenThreadProjectile : ModProjectile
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
			Projectile.rotation += 0.26f;
			if (Projectile.ai[0] < 55f)
			{
				Projectile.ai[0]++;
				NPC target = null;
				float best = 600f * 600f;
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
			target.AddBuff(BuffID.BetsysCurse, 180);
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
