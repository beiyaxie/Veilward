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
		private bool _markerHintSilkstorm;
		private bool _markerHintTide;
		private bool _markerHintLoomquake;
		private bool _markerHintMothfall;
		private bool _checkedSilkMarker;
		private bool _checkedTideMarker;
		private bool _checkedLoomMarker;
		private bool _checkedGossamerRelic;
		private bool _checkedDepthsRelic;
		private bool _checkedTapestryRelic;
		private bool _checkedMothfallRelic;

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
			_markerHintSilkstorm = false;
			_markerHintTide = false;
			_markerHintLoomquake = false;
			_markerHintMothfall = false;
			_checkedSilkMarker = false;
			_checkedTideMarker = false;
			_checkedLoomMarker = false;
			_checkedGossamerRelic = false;
			_checkedDepthsRelic = false;
			_checkedTapestryRelic = false;
			_checkedMothfallRelic = false;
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
			if (Main.gameMenu)
			{
				return;
			}
			VeilwardServerConfig config = ModContent.GetInstance<VeilwardServerConfig>();
			if (!config.EnableWorldStateChanges)
			{
				return;
			}
			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
			if (Main.netMode != NetmodeID.MultiplayerClient)
			{
				EnsureWorldMarkersServerSide(world, config);
			}
			if (Main.dedServ || Main.netMode == NetmodeID.Server)
			{
				return;
			}
			Player player = Main.LocalPlayer;
			if (player == null || !player.active || player.dead)
			{
				return;
			}
			UpdateEventMarkers(player, world);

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
			if (_ambientTimer % 5 == 0)
			{
				if (world.DownedUnravelingHand && player.InModBiome<GossamerReachBiome>())
				{
					Vector2 position = player.Center + Main.rand.NextVector2Circular(580f, 380f);
					Vector2 drift = new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), Main.rand.NextFloat(0.2f, 0.8f));
					Dust dust = Dust.NewDustPerfect(position, Main.rand.NextBool(2) ? DustID.GemAmethyst : DustID.GemDiamond, drift, 120, default, 1.05f);
					dust.noGravity = true;
					Lighting.AddLight(position, 0.26f, 0.16f, 0.38f);
				}
				if (world.DownedUnravelingHerald && player.InModBiome<UnwovenDepthsBiome>())
				{
					// Crack glints: a short bright streak that fades in place visually suggests veins of light.
					Vector2 glint = player.Center + Main.rand.NextVector2Circular(520f, 340f);
					Vector2 streak = Main.rand.NextVector2Unit() * Main.rand.NextFloat(0.8f, 1.6f);
					for (int i = 0; i < 4; i++)
					{
						Dust dust = Dust.NewDustPerfect(glint + streak * (i * 7f), i == 0 ? DustID.PurpleTorch : DustID.GemAmethyst, streak * 0.45f, 110, default, 1.05f - i * 0.12f);
						dust.noGravity = true;
					}
					Lighting.AddLight(glint, 0.42f, 0.12f, 0.30f);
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
					for (int i = 0; i < 5; i++)
					{
						Vector2 offset = (crackAngle + i * 0.35f).ToRotationVector2() * (i * 5f);
						Dust dust = Dust.NewDustPerfect(crack + offset, Main.rand.NextBool(2) ? DustID.GemSapphire : DustID.GemDiamond, offset.SafeNormalize(Vector2.Zero) * 0.4f, 100, default, 1.0f);
						dust.noGravity = true;
					}
					Lighting.AddLight(crack, 0.18f, 0.28f, 0.42f);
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

		private void EnsureWorldMarkersServerSide(VeilwardWorld world, VeilwardServerConfig config)
		{
			if (world.SilkstormCleared && !_checkedSilkMarker)
			{
				EnsureEventMarkerTile(world, EventMarkerKind.Silkstorm, ref _checkedSilkMarker);
			}
			if (world.UnravelingTideCleared && !_checkedTideMarker)
			{
				EnsureEventMarkerTile(world, EventMarkerKind.Tide, ref _checkedTideMarker);
			}
			if (world.LoomquakeCleared && !_checkedLoomMarker)
			{
				EnsureEventMarkerTile(world, EventMarkerKind.Loomquake, ref _checkedLoomMarker);
			}
			if (world.MothfallCleared && !world.MothfallRelicPlaced && !_checkedMothfallRelic)
			{
				EnsureShiftRelic(world, EventMarkerKind.Mothfall, ref _checkedMothfallRelic);
			}
			if (config.EnableWorldStateChanges)
			{
				if (world.DownedUnravelingHand && !world.GossamerRelicPlaced && !_checkedGossamerRelic)
				{
					EnsureShiftRelic(world, EventMarkerKind.GossamerShift, ref _checkedGossamerRelic);
				}
				if (world.DownedUnravelingHerald && !world.DepthsRelicPlaced && !_checkedDepthsRelic)
				{
					EnsureShiftRelic(world, EventMarkerKind.DepthsShift, ref _checkedDepthsRelic);
				}
				if (world.DownedSpindleOfStars && !world.TapestryRelicPlaced && !_checkedTapestryRelic)
				{
					EnsureShiftRelic(world, EventMarkerKind.TapestryShift, ref _checkedTapestryRelic);
				}
			}
		}

		private void EnsureEventMarkerTile(VeilwardWorld world, EventMarkerKind kind, ref bool checkedFlag)
		{
			int markerX;
			int markerY;
			if (kind == EventMarkerKind.Silkstorm)
			{
				markerX = world.SilkstormMarkerX;
				markerY = world.SilkstormMarkerY;
			}
			else if (kind == EventMarkerKind.Tide)
			{
				markerX = world.TideMarkerX;
				markerY = world.TideMarkerY;
			}
			else
			{
				markerX = world.LoomquakeMarkerX;
				markerY = world.LoomquakeMarkerY;
			}

			if (markerX > 0 && markerY > 0)
			{
				if (EventWorldMarkers.MarkerExistsNear(kind, markerX, markerY, 16))
				{
					checkedFlag = true;
					return;
				}
				if (EventWorldMarkers.TryPlaceNear(kind, markerX, markerY, out int placedX, out int placedY))
				{
					UpdateEventMarkerPosition(world, kind, placedX, placedY);
					checkedFlag = true;
					return;
				}
			}

			Player anchor = FindAnchorPlayer(kind);
			if (anchor != null)
			{
				int tx = (int)(anchor.Center.X / 16f);
				int ty = (int)(anchor.Center.Y / 16f);
				if (EventWorldMarkers.TryPlaceNear(kind, tx, ty, out int placedX, out int placedY, 18, 90))
				{
					UpdateEventMarkerPosition(world, kind, placedX, placedY);
				}
				checkedFlag = true;
			}
		}

		private void EnsureShiftRelic(VeilwardWorld world, EventMarkerKind kind, ref bool checkedFlag)
		{
			Player anchor = FindAnchorPlayer(kind);
			if (anchor == null)
			{
				return;
			}
			int tx = (int)(anchor.Center.X / 16f);
			int ty = (int)(anchor.Center.Y / 16f);
			if (EventWorldMarkers.TryPlaceNear(kind, tx, ty, out int placedX, out int placedY, 16, 80))
			{
				if (kind == EventMarkerKind.GossamerShift)
				{
					world.MarkGossamerRelicPlaced();
				}
				else if (kind == EventMarkerKind.DepthsShift)
				{
					world.MarkDepthsRelicPlaced();
				}
				else if (kind == EventMarkerKind.TapestryShift)
				{
					world.MarkTapestryRelicPlaced();
				}
				else if (kind == EventMarkerKind.Mothfall)
				{
					world.MarkMothfallRelicPlaced(placedX, placedY);
				}
			}
			checkedFlag = true;
		}

		private static void UpdateEventMarkerPosition(VeilwardWorld world, EventMarkerKind kind, int x, int y)
		{
			if (kind == EventMarkerKind.Silkstorm)
			{
				world.MarkSilkstormCleared(x, y);
			}
			else if (kind == EventMarkerKind.Tide)
			{
				world.MarkUnravelingTideCleared(x, y);
			}
			else
			{
				world.MarkLoomquakeCleared(x, y);
			}
		}

		private static Player FindAnchorPlayer(EventMarkerKind kind)
		{
			Player fallback = null;
			for (int i = 0; i < Main.maxPlayers; i++)
			{
				Player player = Main.player[i];
				if (player == null || !player.active || player.dead)
				{
					continue;
				}
				if (fallback == null)
				{
					fallback = player;
				}
				bool inBiome = kind switch
				{
					EventMarkerKind.Silkstorm or EventMarkerKind.GossamerShift or EventMarkerKind.Mothfall => player.InModBiome<GossamerReachBiome>(),
					EventMarkerKind.Tide or EventMarkerKind.DepthsShift => player.InModBiome<UnwovenDepthsBiome>(),
					EventMarkerKind.Loomquake or EventMarkerKind.TapestryShift => player.InModBiome<TapestryBiome>(),
					_ => false
				};
				if (inBiome)
				{
					return player;
				}
			}
			return fallback;
		}

		private void UpdateEventMarkers(Player player, VeilwardWorld world)
		{
			if (world.SilkstormCleared)
			{
				UpdateEventMarker(player, world.SilkstormMarkerX, world.SilkstormMarkerY,
					DustID.PinkTorch, DustID.GemAmethyst, new Color(255, 196, 242), new Vector3(0.65f, 0.28f, 0.58f),
					"Mods.Veilward.WorldShift.SilkstormMarker", ref _markerHintSilkstorm);
			}
			if (world.UnravelingTideCleared)
			{
				UpdateEventMarker(player, world.TideMarkerX, world.TideMarkerY,
					DustID.BlueTorch, DustID.GemSapphire, new Color(170, 220, 255), new Vector3(0.3f, 0.5f, 0.78f),
					"Mods.Veilward.WorldShift.TideMarker", ref _markerHintTide);
			}
			if (world.LoomquakeCleared)
			{
				UpdateEventMarker(player, world.LoomquakeMarkerX, world.LoomquakeMarkerY,
					DustID.GemTopaz, DustID.GemAmethyst, new Color(255, 232, 160), new Vector3(0.65f, 0.5f, 0.25f),
					"Mods.Veilward.WorldShift.LoomquakeMarker", ref _markerHintLoomquake);
			}
			if (world.MothfallCleared && world.MothfallRelicPlaced && world.MothfallMarkerX > 0 && world.MothfallMarkerY > 0)
			{
				UpdateEventMarker(player, world.MothfallMarkerX, world.MothfallMarkerY,
					DustID.GemTopaz, DustID.Torch, new Color(255, 224, 150), new Vector3(0.72f, 0.58f, 0.28f),
					"Mods.Veilward.WorldShift.MothfallMarker", ref _markerHintMothfall);
			}
		}

		public void ResetEventTrackingForTesting()
		{
			_markerHintSilkstorm = false;
			_markerHintTide = false;
			_markerHintLoomquake = false;
			_markerHintMothfall = false;
			_checkedSilkMarker = false;
			_checkedTideMarker = false;
			_checkedLoomMarker = false;
			_checkedGossamerRelic = false;
			_checkedDepthsRelic = false;
			_checkedTapestryRelic = false;
			_checkedMothfallRelic = false;
			_hintGossamerShown = false;
			_hintDepthsShown = false;
			_hintTapestryShown = false;
		}

		private void UpdateEventMarker(Player player, int tileX, int tileY, int dustBase, int dustAccent, Color hintColor, Vector3 lightColor, string hintKey, ref bool hintShown)
		{
			if (tileX <= 0 || tileY <= 0)
			{
				return;
			}
			Vector2 marker = new Vector2(tileX * 16f + 8f, tileY * 16f + 8f);
			float distanceSquared = Vector2.DistanceSquared(player.Center, marker);
			if (distanceSquared > 2600f * 2600f)
			{
				return;
			}
			Lighting.AddLight(marker + new Vector2(0f, -60f), lightColor.X, lightColor.Y, lightColor.Z);
			if (!hintShown && distanceSquared < 300f * 300f)
			{
				hintShown = true;
				ShowHint(hintKey, hintColor);
			}
			if (_ambientTimer % 4 != 0)
			{
				return;
			}
			for (int i = 0; i < 4; i++)
			{
				float angle = Main.rand.NextFloat(MathHelper.TwoPi);
				Vector2 offset = angle.ToRotationVector2() * Main.rand.NextFloat(22f, 46f);
				Dust ringDust = Dust.NewDustPerfect(marker + new Vector2(0f, -4f) + offset, dustBase, offset.SafeNormalize(Vector2.Zero) * -0.9f, 110, default, 1.15f);
				ringDust.noGravity = true;
			}
			for (int i = 0; i < 3; i++)
			{
				Vector2 pillarPosition = marker + new Vector2(Main.rand.NextFloat(-16f, 16f), -Main.rand.NextFloat(8f, 280f));
				Dust pillarDust = Dust.NewDustPerfect(pillarPosition, i == 0 ? dustBase : dustAccent,
					new Vector2(Main.rand.NextFloat(-0.35f, 0.35f), -Main.rand.NextFloat(0.4f, 0.9f)), 110, default, 1.15f);
				pillarDust.noGravity = true;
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
