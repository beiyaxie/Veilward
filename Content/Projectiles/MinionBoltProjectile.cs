using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	public class MinionBoltProjectile : ModProjectile
	{
		public override void SetStaticDefaults()
		{
			ProjectileID.Sets.MinionShot[Type] = true;
			ProjectileID.Sets.CultistIsResistantTo[Type] = true;
		}

		public override void SetDefaults()
		{
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.hostile = false;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 55;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.light = 0.45f;
			Projectile.extraUpdates = 1;
		}

		public override void AI()
		{
			NPC target = null;
			int targetIndex = (int)Projectile.ai[0];
			if (targetIndex >= 0 && targetIndex < Main.maxNPCs)
			{
				NPC candidate = Main.npc[targetIndex];
				if (candidate != null && candidate.active && !candidate.friendly && !candidate.townNPC &&
					candidate.life > 0 && !candidate.dontTakeDamage && !candidate.immortal)
				{
					target = candidate;
				}
			}
			if (target == null)
			{
				float bestDistance = 320f * 320f;
				for (int i = 0; i < Main.maxNPCs; i++)
				{
					NPC npc = Main.npc[i];
					if (npc == null || !npc.active || npc.friendly || npc.townNPC || npc.life <= 0 ||
						npc.dontTakeDamage || npc.immortal)
					{
						continue;
					}
					float distance = Vector2.DistanceSquared(npc.Center, Projectile.Center);
					if (distance < bestDistance)
					{
						bestDistance = distance;
						target = npc;
					}
				}
			}

			if (target != null)
			{
				Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 12f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.12f);
			}

			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.45f, 0.40f, 0.25f);
			if (Main.rand.NextBool(2))
			{
				Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.GemTopaz, -Projectile.velocity * 0.08f, 110, default, 0.8f);
				dust.noGravity = true;
			}
		}

		public override bool OnTileCollide(Vector2 oldVelocity)
		{
			return true;
		}
	}
}
