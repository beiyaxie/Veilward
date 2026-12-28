using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Configs;
using Veilward.Content.Tiles;
using Veilward.Systems.Biomes;
using Veilward.Systems.Progression;

namespace Veilward.Systems.Events
{
	/// <summary>
	/// Persistent world-state shifts after major boss/event milestones plus a visual marker
	/// around the Great Loom Core that reflects the highest cleared Weft Trial tier.
	///
	/// Player moments:
	/// - After P4, re-entering Gossamer Reach: indigo sky tint, drifting thread motes, extra night moths.
	/// - After H5, re-entering Unwoven Depths: brighter crack glints and slightly stronger Frayed enemies.
	/// - After PM3, re-entering The Tapestry: pale loom light, crack streaks and a core halo even before trials.
	/// - After event first clears: tidal traces in the Depths and loom embers in the Tapestry.
	/// </summary>
	public class WorldShiftSystem : ModSystem
	{
		private bool _coreSearched;
		private bool _coreFound;
		private int _coreTileX;
		private int _coreTileY;
		private int _ambientTimer;
		private bool _hintGossamerShown;
		private bool _hintDepthsShown;
		private bool _hintTapestryShown;

		public override void OnWorldUnload()
		{
			_coreSearched = false;
			_coreFound = false;
			_coreTileX = 0;
			_coreTileY = 0;
			_ambientTimer = 0;
			_hintGossamerShown = false;
			_hintDepthsShown = false;
			_hintTapestryShown = false;
		}

		public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor)
		{
			if (Main.gameMenu || Main.dedServ)
			{
				return;
			}
			VeilwardServerConfig config = ModContent.GetInstance<VeilwardServerConfig>();
			if (!config.EnableWorldStateChanges)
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
				tileColor = new Color(tileColor.R, (int)(tileColor.G * 0.93f), Math.Min(255, (int)(tileColor.B * 1.10f + 8f)));
				backgroundColor = new Color(backgroundColor.R, (int)(backgroundColor.G * 0.94f), Math.Min(255, (int)(backgroundColor.B * 1.12f + 10f)));
			}
			if (world.DownedUnravelingHerald && player.InModBiome<UnwovenDepthsBiome>())
			{
				tileColor = new Color(Math.Min(255, (int)(tileColor.R * 1.07f + 5f)), (int)(tileColor.G * 0.93f), Math.Min(255, (int)(tileColor.B * 1.09f + 7f)));
				backgroundColor = new Color(Math.Min(255, (int)(backgroundColor.R * 1.09f + 7f)), (int)(backgroundColor.G * 0.93f), Math.Min(255, (int)(backgroundColor.B * 1.12f + 9f)));
			}
			if (world.DownedSpindleOfStars && player.InModBiome<TapestryBiome>())
			{
				tileColor = new Color(Math.Min(255, (int)(tileColor.R * 1.05f + 5f)), Math.Min(255, (int)(tileColor.G * 1.06f + 6f)), Math.Min(255, (int)(tileColor.B * 1.07f + 9f)));
				backgroundColor = new Color(Math.Min(255, (int)(backgroundColor.R * 1.07f + 7f)), Math.Min(255, (int)(backgroundColor.G * 1.06f + 6f)), Math.Min(255, (int)(backgroundColor.B * 1.12f + 12f)));
			}
			if (world.LoomquakeCleared && player.InModBiome<TapestryBiome>())
			{
				// Loomquake aftermath: a cooler, pulsing loom-glow tint in The Tapestry.
				tileColor = new Color((int)(tileColor.R * 0.96f), Math.Min(255, (int)(tileColor.G * 1.05f + 4f)), Math.Min(255, (int)(tileColor.B * 1.08f + 6f)));
				backgroundColor = new Color((int)(backgroundColor.R * 0.97f), Math.Min(255, (int)(backgroundColor.G * 1.04f + 4f)), Math.Min(255, (int)(backgroundColor.B * 1.10f + 8f)));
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

			VeilwardServerConfig config = ModContent.GetInstance<VeilwardServerConfig>();
			if (!config.EnableWorldStateChanges)
			{
				return;
			}
			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();

			if (!_hintGossamerShown && world.DownedUnravelingHand && player.InModBiome<GossamerReachBiome>())
			{
				_hintGossamerShown = true;
				ShowHint("Mods.Veilward.WorldShift.GossamerHint", new Color(196, 178, 255));
			}
			if (!_hintDepthsShown && world.DownedUnravelingHerald && player.InModBiome<UnwovenDepthsBiome>())
			{
				_hintDepthsShown = true;
				ShowHint("Mods.Veilward.WorldShift.DepthsHint", new Color(255, 180, 230));
			}
			if (!_hintTapestryShown && world.DownedSpindleOfStars && player.InModBiome<TapestryBiome>())
			{
				_hintTapestryShown = true;
				ShowHint("Mods.Veilward.WorldShift.TapestryHint", new Color(190, 232, 255));
			}

			_ambientTimer++;
			if (_ambientTimer % 7 == 0)
			{
				if (world.DownedUnravelingHand && player.InModBiome<GossamerReachBiome>())
				{
					Vector2 position = player.Center + Main.rand.NextVector2Circular(580f, 380f);
					Vector2 drift = new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), Main.rand.NextFloat(0.2f, 0.8f));
					Dust dust = Dust.NewDustPerfect(position, Main.rand.NextBool(2) ? DustID.GemAmethyst : DustID.GemDiamond, drift, 120, default, 1.0f);
					dust.noGravity = true;
				}
				if (world.DownedUnravelingHerald && player.InModBiome<UnwovenDepthsBiome>())
				{
					// Crack glints: a short bright streak that fades in place visually suggests veins of light.
					Vector2 glint = player.Center + Main.rand.NextVector2Circular(520f, 340f);
					Vector2 streak = Main.rand.NextVector2Unit() * Main.rand.NextFloat(0.8f, 1.6f);
					for (int i = 0; i < 3; i++)
					{
						Dust dust = Dust.NewDustPerfect(glint + streak * (i * 7f), i == 0 ? DustID.PurpleTorch : DustID.GemAmethyst, streak * 0.4f, 110, default, 1.0f - i * 0.15f);
						dust.noGravity = true;
					}
				}
				if (config.EnableEventAftermath && world.UnravelingTideCleared && player.InModBiome<UnwovenDepthsBiome>())
				{
					// Tidal traces left behind after the first clear of the Unraveling Tide.
					Vector2 trace = player.Center + Main.rand.NextVector2Circular(480f, 300f);
					Vector2 flow = new Vector2(Main.rand.NextFloat(-0.15f, 0.15f), Main.rand.NextFloat(0.9f, 1.7f));
					Dust dust = Dust.NewDustPerfect(trace, Main.rand.NextBool(2) ? DustID.BlueTorch : DustID.GemSapphire, flow, 110, default, 0.9f);
					dust.noGravity = true;
				}
				if (world.DownedSpindleOfStars && player.InModBiome<TapestryBiome>())
				{
					// Loom cracks: short radial streaks around the player's view.
					Vector2 crack = player.Center + Main.rand.NextVector2Circular(640f, 400f);
					float crackAngle = Main.rand.NextFloat(MathHelper.TwoPi);
					for (int i = 0; i < 4; i++)
					{
						Vector2 offset = (crackAngle + i * 0.35f).ToRotationVector2() * (i * 5f);
						Dust dust = Dust.NewDustPerfect(crack + offset, Main.rand.NextBool(2) ? DustID.GemSapphire : DustID.GemDiamond, offset.SafeNormalize(Vector2.Zero) * 0.35f, 100, default, 0.95f);
						dust.noGravity = true;
					}
				}
				if (config.EnableEventAftermath && world.LoomquakeCleared && player.InModBiome<TapestryBiome>())
				{
					Vector2 ember = player.Center + Main.rand.NextVector2Circular(560f, 360f);
					Dust dust = Dust.NewDustPerfect(ember, Main.rand.NextBool(2) ? DustID.GemTopaz : DustID.GemAmethyst, new Vector2(0f, Main.rand.NextFloat(-0.6f, -0.2f)), 120, default, 0.9f);
					dust.noGravity = true;
				}
			}

			WeftTrialSystem trial = ModContent.GetInstance<WeftTrialSystem>();
			if (!player.InModBiome<TapestryBiome>())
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

			int tier = Math.Clamp(trial.HighestClearedTier, 0, WeftTrialSystem.TierCount);
			if (tier <= 0 && !world.DownedSpindleOfStars)
			{
				return;
			}
			// The Great Loom Core always shows a pale loom ring after PM3; cleared trial tiers add
			// more spokes, wider radius, faster rotation and richer colours (permanent record marker).
			int spokes = tier <= 0 ? 6 : tier * 2 + 2;
			float radius = tier <= 0 ? 62f : 68f + tier * 12f;
			float angle = Main.GlobalTimeWrappedHourly * (tier <= 0 ? 0.35f : 0.55f + tier * 0.1f) + Main.rand.NextFloat(0.4f);
			int iterations = Math.Max(spokes * 2, 12);
			for (int i = 0; i < iterations; i++)
			{
				if (Main.rand.NextBool(3))
				{
					continue;
				}
				float spokeIndex = i % spokes;
				float spokeAngle = angle + MathHelper.TwoPi * spokeIndex / spokes;
				Vector2 position = coreCenter + spokeAngle.ToRotationVector2() * radius + Main.rand.NextVector2Circular(5f, 5f);
				int dustType = tier <= 0 ? DustID.GemDiamond
					: tier >= 5 ? DustID.GemAmethyst
					: tier >= 3 ? DustID.GemSapphire
					: DustID.GemTopaz;
				Dust dust = Dust.NewDustPerfect(position, dustType, spokeAngle.ToRotationVector2().RotatedBy(MathHelper.PiOver2) * 0.9f, 110, default, tier <= 0 ? 0.9f : 1.05f);
				dust.noGravity = true;
			}
		}

		private static void ShowHint(string key, Color color)
		{
			if (Main.netMode == NetmodeID.Server)
			{
				return;
			}
			Main.NewText(Language.GetTextValue(key), color);
		}
	}
}
