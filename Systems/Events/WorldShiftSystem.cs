using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Tiles;
using Veilward.Systems.Biomes;
using Veilward.Systems.Progression;

namespace Veilward.Systems.Events
{
	/// <summary>
	/// Lightweight persistent world-state shifts after major boss milestones plus a visual marker
	/// around the Great Loom Core that reflects the highest cleared Weft Trial tier.
	/// </summary>
	public class WorldShiftSystem : ModSystem
	{
		private bool _coreSearched;
		private bool _coreFound;
		private int _coreTileX;
		private int _coreTileY;
		private int _ambientTimer;

		public override void OnWorldUnload()
		{
			_coreSearched = false;
			_coreFound = false;
			_coreTileX = 0;
			_coreTileY = 0;
			_ambientTimer = 0;
		}

		public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor)
		{
			if (Main.gameMenu || Main.dedServ)
			{
				return;
			}
			Player player = Main.LocalPlayer;
			if (player == null || !player.active)
			{
				return;
			}
			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
			if (world.DownedUnravelingHand && player.InModBiome<GossamerReachBiome>())
			{
				tileColor = new Color(tileColor.R, (int)(tileColor.G * 0.95f), Math.Min(255, (int)(tileColor.B * 1.08f + 6f)));
				backgroundColor = new Color(backgroundColor.R, (int)(backgroundColor.G * 0.96f), Math.Min(255, (int)(backgroundColor.B * 1.10f + 8f)));
			}
			if (world.DownedUnravelingHerald && player.InModBiome<UnwovenDepthsBiome>())
			{
				tileColor = new Color(Math.Min(255, (int)(tileColor.R * 1.06f + 4f)), (int)(tileColor.G * 0.94f), Math.Min(255, (int)(tileColor.B * 1.08f + 6f)));
				backgroundColor = new Color(Math.Min(255, (int)(backgroundColor.R * 1.08f + 6f)), (int)(backgroundColor.G * 0.94f), Math.Min(255, (int)(backgroundColor.B * 1.10f + 8f)));
			}
			if (world.DownedSpindleOfStars && player.InModBiome<TapestryBiome>())
			{
				tileColor = new Color(Math.Min(255, (int)(tileColor.R * 1.04f + 4f)), Math.Min(255, (int)(tileColor.G * 1.05f + 5f)), Math.Min(255, (int)(tileColor.B * 1.06f + 8f)));
				backgroundColor = new Color(Math.Min(255, (int)(backgroundColor.R * 1.06f + 6f)), Math.Min(255, (int)(backgroundColor.G * 1.05f + 5f)), Math.Min(255, (int)(backgroundColor.B * 1.10f + 10f)));
			}
		}

		public override void PostUpdateEverything()
		{
			if (Main.gameMenu || Main.dedServ || Main.netMode == NetmodeID.Server)
			{
				return;
			}
			Player player = Main.LocalPlayer;
			if (player == null || !player.active || player.dead)
			{
				return;
			}

			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
			_ambientTimer++;
			if (_ambientTimer % 9 == 0)
			{
				if (world.DownedUnravelingHand && player.InModBiome<GossamerReachBiome>())
				{
					Vector2 position = player.Center + Main.rand.NextVector2Circular(560f, 360f);
					Dust dust = Dust.NewDustPerfect(position, Main.rand.NextBool(2) ? DustID.GemAmethyst : DustID.GemDiamond, new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), Main.rand.NextFloat(0.2f, 0.7f)), 120, default, 0.95f);
					dust.noGravity = true;
				}
				if (world.DownedUnravelingHerald && player.InModBiome<UnwovenDepthsBiome>())
				{
					Vector2 position = player.Center + Main.rand.NextVector2Circular(520f, 340f);
					Dust dust = Dust.NewDustPerfect(position, Main.rand.NextBool(2) ? DustID.PurpleTorch : DustID.GemAmethyst, new Vector2(Main.rand.NextFloat(-0.35f, 0.35f), Main.rand.NextFloat(-0.5f, -0.1f)), 110, default, 0.9f);
					dust.noGravity = true;
				}
				if (world.DownedSpindleOfStars && player.InModBiome<TapestryBiome>())
				{
					Vector2 position = player.Center + Main.rand.NextVector2Circular(620f, 380f);
					Dust dust = Dust.NewDustPerfect(position, Main.rand.NextBool(2) ? DustID.GemSapphire : DustID.GemDiamond, new Vector2(Main.rand.NextFloat(-0.25f, 0.25f), Main.rand.NextFloat(-0.6f, -0.15f)), 100, default, 0.85f);
					dust.noGravity = true;
				}
			}

			WeftTrialSystem trial = ModContent.GetInstance<WeftTrialSystem>();
			if (trial.HighestClearedTier <= 0 || !player.InModBiome<TapestryBiome>())
			{
				return;
			}
			if (!_coreSearched)
			{
				_coreSearched = true;
				_coreFound = GreatLoomCore.TryFind(out _coreTileX, out _coreTileY);
			}
			if (!_coreFound)
			{
				return;
			}
			Vector2 coreCenter = new Vector2((_coreTileX + 1) * 16f, (_coreTileY + 1) * 16f);
			if (Vector2.DistanceSquared(player.Center, coreCenter) > 1500f * 1500f)
			{
				return;
			}

			int tier = Math.Clamp(trial.HighestClearedTier, 1, WeftTrialSystem.TierCount);
			int spokes = tier * 2;
			float radius = 68f + tier * 12f;
			float angle = Main.GlobalTimeWrappedHourly * (0.55f + tier * 0.1f) + Main.rand.NextFloat(0.4f);
			for (int i = 0; i < spokes; i++)
			{
				if (Main.rand.NextBool(3))
				{
					continue;
				}
				float spokeAngle = angle + MathHelper.TwoPi * i / spokes;
				Vector2 position = coreCenter + spokeAngle.ToRotationVector2() * radius + Main.rand.NextVector2Circular(5f, 5f);
				int dustType = tier >= 5 ? DustID.GemAmethyst : tier >= 3 ? DustID.GemSapphire : DustID.GemTopaz;
				Dust dust = Dust.NewDustPerfect(position, dustType, spokeAngle.ToRotationVector2().RotatedBy(MathHelper.PiOver2) * 0.9f, 110, default, 1.05f);
				dust.noGravity = true;
			}
		}
	}
}
