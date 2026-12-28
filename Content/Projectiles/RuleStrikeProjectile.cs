using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	/// <summary>
	/// 9AM rule telegraph strike used by PM1 (gold pillars) and PM4 (pink mirror mark).
	/// ai[0] = telegraph ticks, ai[1] = radius, ai[2] = style (0 pillar, 1 mirror ring).
	/// </summary>
	public class RuleStrikeProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 32;
			Projectile.height = 32;
			// Damage is resolved manually at the burst tick so the telegraph phase cannot touch players.
			Projectile.hostile = false;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 300;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.light = 0.55f;
			Projectile.netImportant = true;
		}

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;
			float delay = Math.Max(1f, Projectile.ai[0]);
			float radius = Math.Max(16f, Projectile.ai[1]);
			int style = (int)Projectile.ai[2];
			int dustBase = style == 1 ? DustID.PinkTorch : DustID.GemTopaz;
			int dustAccent = style == 1 ? DustID.GemAmethyst : DustID.GoldCoin;
			Projectile.localAI[0]++;
			float progress = Math.Clamp(Projectile.localAI[0] / delay, 0f, 1f);
			Projectile.scale = 0.55f + progress * 0.45f;
			if (Projectile.localAI[0] <= delay)
			{
				if (Main.rand.NextBool(2))
				{
					float angle = Main.rand.NextFloat(MathHelper.TwoPi);
					Vector2 offset = angle.ToRotationVector2() * radius * (0.82f + Main.rand.NextFloat(0.18f));
					Dust dust = Dust.NewDustPerfect(Projectile.Center + offset, Main.rand.NextBool(2) ? dustBase : dustAccent, -offset.SafeNormalize(Vector2.Zero) * 0.9f, 110, default, 1.15f);
					dust.noGravity = true;
				}
				if (style == 0 && Main.rand.NextBool(3))
				{
					Vector2 column = Projectile.Center + new Vector2(Main.rand.NextFloat(-10f, 10f), -Main.rand.NextFloat(20f, 210f));
					Dust dust = Dust.NewDustPerfect(column, dustBase, new Vector2(0f, -0.9f), 110, default, 1.05f);
					dust.noGravity = true;
				}
			}
			if (Projectile.localAI[0] >= delay && Projectile.localAI[1] == 0f)
			{
				Projectile.localAI[1] = 1f;
				Projectile.timeLeft = 10;
				SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
				if (Main.netMode != NetmodeID.Server)
				{
					for (int i = 0; i < 24; i++)
					{
						float angle = MathHelper.TwoPi * i / 24f;
						Vector2 offset = angle.ToRotationVector2() * radius * 0.85f;
						Dust dust = Dust.NewDustPerfect(Projectile.Center + offset, i % 2 == 0 ? dustBase : dustAccent, offset.SafeNormalize(Vector2.Zero) * 1.5f, 110, default, 1.25f);
						dust.noGravity = true;
					}
					if (style == 0)
					{
						for (int i = 0; i < 18; i++)
						{
							Vector2 column = Projectile.Center + new Vector2(Main.rand.NextFloat(-18f, 18f), -Main.rand.NextFloat(10f, 300f));
							Dust dust = Dust.NewDustPerfect(column, i % 2 == 0 ? dustBase : dustAccent, new Vector2(0f, -1.5f), 110, default, 1.35f);
							dust.noGravity = true;
						}
					}
				}
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					for (int i = 0; i < Main.maxPlayers; i++)
					{
						Player player = Main.player[i];
						if (player == null || !player.active || player.dead || player.immune)
						{
							continue;
						}
						if (Vector2.DistanceSquared(player.Center, Projectile.Center) <= radius * radius)
						{
							player.Hurt(PlayerDeathReason.ByProjectile(player.whoAmI, Projectile.whoAmI), Projectile.damage, 0);
						}
					}
				}
			}
		}
	}
}
