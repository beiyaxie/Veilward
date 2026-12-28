using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.NPCs.Bosses;

namespace Veilward.Content.Projectiles
{
	/// <summary>
	/// PM7 final-phase field (9AE/9AF): the arena floor slowly shrinks from radius 900 to 420.
	/// A visible purple dust ring marks the edge; players outside are pulled inward and hurt gently
	/// on a 30-tick cadence. Boss attack cadence is intentionally NOT sped up for PM7.
	/// </summary>
	public class TapestryClosingField : ModProjectile
	{
		public const int ShrinkDurationTicks = 45 * 60;
		public const float StartRadius = 900f;
		public const float EndRadius = 420f;
		public const int EdgeDamageIntervalTicks = 30;

		public override void SetDefaults()
		{
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.aiStyle = -1;
			Projectile.friendly = false;
			Projectile.hostile = false;
			Projectile.penetrate = -1;
			// Long safety lifetime; the AI kills the field as soon as the boss dies instead of
			// refreshing timeLeft every tick (which could desync clients).
			Projectile.timeLeft = 60 * 60 * 20;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.netImportant = true;
		}

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;
			Projectile.localAI[0]++;

			bool bossAlive = false;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc != null && npc.active && npc.type == ModContent.NPCType<TheUnraveler>() && npc.life > 0)
				{
					bossAlive = true;
					break;
				}
			}
			if (!bossAlive)
			{
				Projectile.Kill();
				return;
			}
			float duration = Math.Max(60f, Projectile.ai[0] > 0f ? Projectile.ai[0] : ShrinkDurationTicks);
			float startRadius = Projectile.ai[1] > 0f ? Projectile.ai[1] : StartRadius;
			float endRadius = Projectile.ai[2] > 0f ? Projectile.ai[2] : EndRadius;
			float progress = Math.Clamp(Projectile.localAI[0] / duration, 0f, 1f);
			float radius = MathHelper.Lerp(startRadius, endRadius, progress);

			if (Main.netMode != NetmodeID.Server)
			{
				DrawRingDust(radius, progress);
			}

			if (Main.netMode != NetmodeID.MultiplayerClient && Projectile.localAI[0] % EdgeDamageIntervalTicks == 0f)
			{
				int damage = Main.masterMode ? 70 : (Main.expertMode ? 45 : 25);
				for (int i = 0; i < Main.maxPlayers; i++)
				{
					Player player = Main.player[i];
					if (player == null || !player.active || player.dead)
					{
						continue;
					}
					Vector2 fromCenter = player.Center - Projectile.Center;
					float distance = fromCenter.Length();
					if (distance <= radius + 8f)
					{
						continue;
					}
					Vector2 inward = fromCenter.SafeNormalize(Vector2.UnitX) * -1f;
					player.velocity += inward * 0.9f;
					int direction = inward.X >= 0f ? 1 : -1;
					if (!player.immune)
					{
						player.Hurt(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.Veilward.DeathMessages.TapestryClosing")), damage, direction, false, true, -1, false, 0f);
					}
				}
			}
		}

		private void DrawRingDust(float radius, float progress)
		{
			int samples = 40;
			int offset = (int)(Projectile.localAI[0] * 0.5f);
			for (int i = 0; i < samples; i++)
			{
				if ((i + offset) % 3 != 0)
				{
					continue;
				}
				float angle = MathHelper.TwoPi * i / samples + Projectile.localAI[0] * 0.008f;
				Vector2 direction = angle.ToRotationVector2();
				Vector2 position = Projectile.Center + direction * radius + Main.rand.NextVector2Circular(4f, 4f);
				Vector2 tangent = direction.RotatedBy(MathHelper.PiOver2) * 0.6f;
				Dust dust = Dust.NewDustPerfect(position, i % 2 == 0 ? DustID.GemAmethyst : DustID.GemDiamond, tangent, 120, default, 1.15f + progress * 0.25f);
				dust.noGravity = true;
			}
			Lighting.AddLight(Projectile.Center, 0.25f, 0.12f, 0.35f);
		}
	}
}
