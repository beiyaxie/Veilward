using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	public class VeilSpiralBolt : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 230;
			Projectile.light = 0.45f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
		}

		public override Color? GetAlpha(Color lightColor)
		{
			Color tint = VeilBossPalette.GetProjectileColor(Projectile);
			float alpha = (255 - Projectile.alpha) / 255f;
			return new Color(tint.R, tint.G, tint.B, (byte)(255 * alpha));
		}

		public override void AI()
		{
			if (Projectile.ai[0] == 0f)
			{
				Projectile.ai[0] = 0.032f;
			}
			Projectile.velocity = Projectile.velocity.RotatedBy(Projectile.ai[0]);
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (Main.rand.NextBool(3))
			{
				Dust dust = Dust.NewDustPerfect(Projectile.Center, VeilBossPalette.GetProjectileDust(Projectile), -Projectile.velocity * 0.12f, 100, default, 0.95f);
				dust.noGravity = true;
			}
		}
	}

	public class VeilHomingMote : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 190;
			Projectile.light = 0.5f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
		}

		public override Color? GetAlpha(Color lightColor)
		{
			Color tint = VeilBossPalette.GetProjectileColor(Projectile);
			float alpha = (255 - Projectile.alpha) / 255f;
			return new Color(tint.R, tint.G, tint.B, (byte)(255 * alpha));
		}

		public override void AI()
		{
			Projectile.localAI[0]++;
			if (Projectile.localAI[0] > 20f)
			{
				Player target = null;
				float best = float.MaxValue;
				for (int i = 0; i < Main.maxPlayers; i++)
				{
					Player player = Main.player[i];
					if (player == null || !player.active || player.dead)
					{
						continue;
					}
					float distance = Vector2.DistanceSquared(player.Center, Projectile.Center);
					if (distance < best)
					{
						best = distance;
						target = player;
					}
				}
				if (target != null)
				{
					Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 3.8f;
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.035f);
				}
			}
			Projectile.rotation += 0.12f;
			if (Main.rand.NextBool(2))
			{
				Dust dust = Dust.NewDustPerfect(Projectile.Center, VeilBossPalette.GetProjectileDust(Projectile), -Projectile.velocity * 0.1f, 100, default, 1f);
				dust.noGravity = true;
			}
		}
	}

	public class VeilSnakeBolt : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 210;
			Projectile.light = 0.45f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
		}

		public override Color? GetAlpha(Color lightColor)
		{
			Color tint = VeilBossPalette.GetProjectileColor(Projectile);
			float alpha = (255 - Projectile.alpha) / 255f;
			return new Color(tint.R, tint.G, tint.B, (byte)(255 * alpha));
		}

		public override void AI()
		{
			Projectile.localAI[0] += 0.16f;
			float sway = (float)Math.Sin(Projectile.localAI[0]) * 0.05f;
			Projectile.velocity = Projectile.velocity.RotatedBy(sway);
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (Main.rand.NextBool(4))
			{
				Dust dust = Dust.NewDustPerfect(Projectile.Center, VeilBossPalette.GetProjectileDust(Projectile), -Projectile.velocity * 0.12f, 100, default, 0.9f);
				dust.noGravity = true;
			}
		}
	}

	public class VeilThreadMine : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 22;
			Projectile.height = 22;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 110;
			Projectile.light = 0.55f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
		}

		public override Color? GetAlpha(Color lightColor)
		{
			Color tint = VeilBossPalette.GetProjectileColor(Projectile);
			float alpha = (255 - Projectile.alpha) / 255f;
			return new Color(tint.R, tint.G, tint.B, (byte)(255 * alpha));
		}

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;
			Projectile.rotation += 0.045f;
			Projectile.ai[0]++;
			float ringRadius = 26f + (float)Math.Sin(Projectile.ai[0] * 0.25f) * 8f;
			if (Main.rand.NextBool(2))
			{
				Vector2 offset = Main.rand.NextVector2Circular(ringRadius, ringRadius);
				Dust dust = Dust.NewDustPerfect(Projectile.Center + offset, VeilBossPalette.GetProjectileDust(Projectile), offset.SafeNormalize(Vector2.Zero) * -1.2f, 100, default, 0.95f);
				dust.noGravity = true;
			}

			if (Projectile.ai[0] >= 48f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int count = (int)Projectile.ai[1];
					if (count <= 0)
					{
						count = 6;
					}
					count = Math.Clamp(count, 4, 12);
					int type = ModContent.ProjectileType<VeilSpiralBolt>();
					float baseAngle = Main.rand.NextFloat(MathHelper.TwoPi);
					for (int i = 0; i < count; i++)
					{
						float angle = baseAngle + MathHelper.TwoPi * i / count;
						Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, angle.ToRotationVector2() * 3.8f, type, Projectile.damage, 0f, -1,
							(i % 2 == 0 ? 1f : -1f) * 0.032f, 0f, Projectile.ai[2]);
					}
				}
				Projectile.Kill();
			}
		}
	}
}
