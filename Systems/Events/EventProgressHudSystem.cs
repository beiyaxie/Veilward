using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using Veilward.Content.Items.Consumables;
using Veilward.Content.Items.Materials;
using Veilward.Systems.Progression;

namespace Veilward.Systems.Events
{
	public class EventProgressHudSystem : ModSystem
	{
		private const int SummaryDurationTicks = 12 * 60;

		private bool _prevMothfallActive;
		private bool _prevSilkstormActive;
		private bool _prevTideActive;
		private bool _prevLoomquakeActive;
		private int _pendingMothfallTicks;
		private int _pendingSilkstormTicks;
		private int _pendingTideTicks;
		private int _pendingLoomquakeTicks;
		private string _summaryTitleKey;
		private string _summaryDetailKey;
		private Color _summaryAccent;
		private int _summaryTicks;

		public override void OnWorldUnload()
		{
			_prevMothfallActive = false;
			_prevSilkstormActive = false;
			_prevTideActive = false;
			_prevLoomquakeActive = false;
			_pendingMothfallTicks = 0;
			_pendingSilkstormTicks = 0;
			_pendingTideTicks = 0;
			_pendingLoomquakeTicks = 0;
			_summaryTitleKey = null;
			_summaryDetailKey = null;
			_summaryTicks = 0;
		}

		public void ResetForTesting()
		{
			_prevMothfallActive = false;
			_prevSilkstormActive = false;
			_prevTideActive = false;
			_prevLoomquakeActive = false;
			_pendingMothfallTicks = 0;
			_pendingSilkstormTicks = 0;
			_pendingTideTicks = 0;
			_pendingLoomquakeTicks = 0;
			_summaryTitleKey = null;
			_summaryDetailKey = null;
			_summaryTicks = 0;
		}

		public override void PostUpdateEverything()
		{
			if (Main.gameMenu || Main.dedServ || Main.netMode == NetmodeID.Server)
			{
				return;
			}
			if (_summaryTicks > 0)
			{
				_summaryTicks--;
			}

			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
			bool mothActive = ModContent.GetInstance<MothfallSystem>().Active;
			if (_prevMothfallActive && !mothActive)
			{
				_pendingMothfallTicks = 120;
			}
			if (_pendingMothfallTicks > 0)
			{
				_pendingMothfallTicks--;
				if (world.MothfallCleared)
				{
					ShowSummary("Mods.Veilward.Events.EventHud.Mothfall", "Mods.Veilward.Events.Mothfall.HudSummary", new Color(237, 205, 108));
					_pendingMothfallTicks = 0;
				}
			}
			_prevMothfallActive = mothActive;

			bool silkActive = ModContent.GetInstance<SilkstormSystem>().Active;
			if (_prevSilkstormActive && !silkActive)
			{
				_pendingSilkstormTicks = 120;
			}
			if (_pendingSilkstormTicks > 0)
			{
				_pendingSilkstormTicks--;
				if (world.SilkstormCleared)
				{
					ShowSummary("Mods.Veilward.Events.EventHud.Silkstorm", "Mods.Veilward.Events.Silkstorm.HudSummary", new Color(214, 176, 236));
					_pendingSilkstormTicks = 0;
				}
			}
			_prevSilkstormActive = silkActive;

			bool tideActive = ModContent.GetInstance<UnravelingTideSystem>().Active;
			if (_prevTideActive && !tideActive)
			{
				_pendingTideTicks = 120;
			}
			if (_pendingTideTicks > 0)
			{
				_pendingTideTicks--;
				if (world.UnravelingTideCleared)
				{
					ShowSummary("Mods.Veilward.Events.EventHud.UnravelingTide", "Mods.Veilward.Events.UnravelingTide.HudSummary", new Color(214, 170, 236));
					_pendingTideTicks = 0;
				}
			}
			_prevTideActive = tideActive;

			bool loomActive = ModContent.GetInstance<LoomquakeSystem>().Active;
			if (_prevLoomquakeActive && !loomActive)
			{
				_pendingLoomquakeTicks = 120;
			}
			if (_pendingLoomquakeTicks > 0)
			{
				_pendingLoomquakeTicks--;
				if (world.LoomquakeCleared)
				{
					ShowSummary("Mods.Veilward.Events.EventHud.Loomquake", "Mods.Veilward.Events.Loomquake.HudSummary", new Color(180, 230, 230));
					_pendingLoomquakeTicks = 0;
				}
			}
			_prevLoomquakeActive = loomActive;
		}

		private void ShowSummary(string titleKey, string detailKey, Color accent)
		{
			_summaryTitleKey = titleKey;
			_summaryDetailKey = detailKey;
			_summaryAccent = accent;
			_summaryTicks = SummaryDurationTicks;
		}

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
		{
			GameInterfaceLayer layer = new LegacyGameInterfaceLayer(
				"Veilward: Event Progress Bars",
				() =>
				{
					DrawEventProgress(Main.spriteBatch);
					return true;
				},
				InterfaceScaleType.UI);

			int index = layers.FindIndex(existing => existing.Name == "Vanilla: Invasion Progress Bars");
			if (index >= 0)
			{
				layers.Insert(index + 1, layer);
				return;
			}

			int mapIndex = layers.FindIndex(existing => existing.Name == "Vanilla: Map / Minimap");
			layers.Insert(mapIndex >= 0 ? mapIndex : layers.Count, layer);
		}

		private void DrawEventProgress(SpriteBatch spriteBatch)
		{
			if (Main.gameMenu || Main.dedServ)
			{
				return;
			}

			int slot = 0;
			float bottomOffset = Main.invasionProgress != -1 && Main.invasionProgressAlpha > 0.05f ? 96f : 26f;

			MothfallSystem mothfall = ModContent.GetInstance<MothfallSystem>();
			if (mothfall.Active)
			{
				float progress = 1f - (float)mothfall.TimeLeft / MothfallSystem.DurationTicks;
				string title = Language.GetTextValue("Mods.Veilward.Events.EventHud.Mothfall");
				string detail = Language.GetTextValue("Mods.Veilward.Events.EventHud.Remaining", FormatTime(mothfall.TimeLeft));
				DrawProgressBar(spriteBatch, slot++, ModContent.ItemType<MothfallWing>(), title, detail, progress, new Color(237, 205, 108), bottomOffset);
			}

			SilkstormSystem silkstorm = ModContent.GetInstance<SilkstormSystem>();
			if (silkstorm.Active)
			{
				int wave = Math.Clamp(silkstorm.Wave, 1, SilkstormSystem.WaveCount);
				float waveFraction = 1f - (float)silkstorm.WaveTimeLeft / SilkstormSystem.WaveDurationTicks;
				float progress = ((wave - 1) + Math.Clamp(waveFraction, 0f, 1f)) / SilkstormSystem.WaveCount;
				string title = Language.GetTextValue("Mods.Veilward.Events.EventHud.Silkstorm");
				string detail = Language.GetTextValue("Mods.Veilward.Events.EventHud.Wave", wave, SilkstormSystem.WaveCount)
					+ " · " + Language.GetTextValue("Mods.Veilward.Events.EventHud.Remaining", FormatTime(silkstorm.WaveTimeLeft));
				DrawProgressBar(spriteBatch, slot++, ModContent.ItemType<SilkstormSpool>(), title, detail, progress, new Color(214, 176, 236), bottomOffset);
			}

			UnravelingTideSystem tide = ModContent.GetInstance<UnravelingTideSystem>();
			if (tide.Active)
			{
				int wave = Math.Clamp(tide.Wave, 1, UnravelingTideSystem.WaveCount);
				float waveFraction = 1f - (float)tide.WaveTimeLeft / UnravelingTideSystem.WaveDurationTicks;
				float progress = ((wave - 1) + Math.Clamp(waveFraction, 0f, 1f)) / UnravelingTideSystem.WaveCount;
				string title = Language.GetTextValue("Mods.Veilward.Events.EventHud.UnravelingTide");
				string detail = Language.GetTextValue("Mods.Veilward.Events.EventHud.Wave", wave, UnravelingTideSystem.WaveCount)
					+ " · " + Language.GetTextValue("Mods.Veilward.Events.EventHud.Remaining", FormatTime(tide.WaveTimeLeft));
				DrawProgressBar(spriteBatch, slot++, ModContent.ItemType<TideboundWeft>(), title, detail, progress, new Color(214, 170, 236), bottomOffset);
			}

			LoomquakeSystem loomquake = ModContent.GetInstance<LoomquakeSystem>();
			if (loomquake.Active)
			{
				int wave = Math.Clamp(loomquake.Wave, 1, LoomquakeSystem.WaveCount);
				float waveFraction = 1f - (float)loomquake.WaveTimeLeft / LoomquakeSystem.WaveDurationTicks;
				float progress = ((wave - 1) + Math.Clamp(waveFraction, 0f, 1f)) / LoomquakeSystem.WaveCount;
				string title = Language.GetTextValue("Mods.Veilward.Events.EventHud.Loomquake");
				string detail = Language.GetTextValue("Mods.Veilward.Events.EventHud.Wave", wave, LoomquakeSystem.WaveCount)
					+ " · " + Language.GetTextValue("Mods.Veilward.Events.EventHud.Remaining", FormatTime(loomquake.WaveTimeLeft));
				DrawProgressBar(spriteBatch, slot++, ModContent.ItemType<LoomPulse>(), title, detail, progress, new Color(180, 230, 230), bottomOffset);
			}

			WeftTrialSystem trial = ModContent.GetInstance<WeftTrialSystem>();
			if (trial.Active && trial.Tier >= 1)
			{
				int total = Math.Max(1, WeftTrialSystem.GetTierBosses(trial.Tier).Length);
				int echoNumber = Math.Clamp(trial.Step + 1, 1, total);
				float progress = (float)trial.Step / total;
				string title = Language.GetTextValue("Mods.Veilward.Events.EventHud.WeftTrials");
				string detail = Language.GetTextValue("Mods.Veilward.Events.EventHud.TrialStep", trial.Tier, echoNumber, total);
				DrawProgressBar(spriteBatch, slot++, ModContent.ItemType<TrialThread>(), title, detail, progress, new Color(255, 232, 160), bottomOffset);
			}

			if (_summaryTicks > 0 && !string.IsNullOrEmpty(_summaryDetailKey))
			{
				float alpha = Math.Clamp(_summaryTicks / 45f, 0f, 1f);
				DrawCompletionSummary(spriteBatch, slot, bottomOffset, alpha);
			}
		}

		private void DrawCompletionSummary(SpriteBatch spriteBatch, int slot, float bottomOffset, float alpha)
		{
			const float width = 486f;
			const float height = 104f;
			float x = Main.screenWidth - width - 26f;
			float y = Main.screenHeight - height - bottomOffset - slot * (62f + 8f);
			Rectangle bounds = new Rectangle((int)x, (int)y, (int)width, (int)height);
			Utils.DrawInvBG(spriteBatch, bounds, new Color(40, 44, 92, 255) * (0.92f * alpha));
			spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(bounds.X + 3, bounds.Y + 8, 4, bounds.Height - 16), _summaryAccent * alpha);

			string title = Language.GetTextValue(_summaryTitleKey);
			string completion = Language.GetTextValue("Mods.Veilward.Events.EventHud.CompletionTitle");
			Utils.DrawBorderString(spriteBatch, title + " · " + completion, new Vector2(bounds.X + 16f, bounds.Y + 7f), Color.White * alpha, 0.95f, 0f, 0f);

			string[] lines = Language.GetTextValue(_summaryDetailKey).Split('|');
			float lineY = bounds.Y + 34f;
			for (int i = 0; i < lines.Length && i < 3; i++)
			{
				string line = lines[i].Trim();
				if (line.Length == 0)
				{
					continue;
				}
				float scale = 0.82f;
				Vector2 measured = FontAssets.MouseText.Value.MeasureString(line) * scale;
				float maxWidth = bounds.Width - 28f;
				if (measured.X > maxWidth)
				{
					scale *= maxWidth / measured.X;
				}
				Color lineColor = i == 0 ? new Color(255, 236, 176) : new Color(196, 228, 255);
				Utils.DrawBorderString(spriteBatch, line, new Vector2(bounds.X + 16f, lineY), lineColor * alpha, scale, 0f, 0f);
				lineY += 22f;
			}
		}

		private static void DrawProgressBar(SpriteBatch spriteBatch, int slot, int iconItemType, string title, string detail, float progress, Color accent, float bottomOffset)
		{
			const float width = 356f;
			const float height = 62f;
			float x = Main.screenWidth - width - 26f;
			float y = Main.screenHeight - height - bottomOffset - slot * (height + 8f);
			Rectangle bounds = new Rectangle((int)x, (int)y, (int)width, (int)height);
			Utils.DrawInvBG(spriteBatch, bounds, new Color(50, 54, 110, 255) * 0.9f);
			spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(bounds.X + 3, bounds.Y + 8, 3, bounds.Height - 16), accent * 0.9f);

			Texture2D icon = TextureAssets.Item[iconItemType].Value;
			if (icon != null)
			{
				spriteBatch.Draw(icon, new Rectangle(bounds.X + 12, bounds.Y + 19, 24, 24), Color.White);
			}

			string text = title + " · " + detail;
			float textScale = 0.9f;
			Vector2 textSize = FontAssets.MouseText.Value.MeasureString(text) * textScale;
			float contentLeft = bounds.X + 44f;
			float maxTextWidth = bounds.Right - 14f - contentLeft;
			if (textSize.X > maxTextWidth)
			{
				textScale *= maxTextWidth / textSize.X;
			}
			Utils.DrawBorderString(spriteBatch, text, new Vector2(contentLeft, bounds.Y + 7f), Color.White, textScale, 0f, 0f);

			Rectangle bar = new Rectangle((int)contentLeft, bounds.Y + 37, bounds.Right - 14 - (int)contentLeft, 12);
			spriteBatch.Draw(TextureAssets.MagicPixel.Value, bar, new Color(0, 0, 0, 180));
			int fillWidth = (int)Math.Round(bar.Width * Math.Clamp(progress, 0f, 1f));
			if (fillWidth > 0)
			{
				Rectangle fill = new Rectangle(bar.X, bar.Y, fillWidth, bar.Height);
				spriteBatch.Draw(TextureAssets.MagicPixel.Value, fill, accent);
				spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(fill.X, fill.Y, fill.Width, 2), Color.White * 0.3f);
				spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(fill.X, fill.Bottom - 2, fill.Width, 2), Color.Black * 0.2f);
			}
			spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(bar.X, bar.Y, bar.Width, 1), Color.White * 0.18f);
			spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(bar.X, bar.Bottom - 1, bar.Width, 1), Color.Black * 0.35f);
		}

		private static string FormatTime(int ticks)
		{
			int totalSeconds = Math.Max(0, (int)Math.Ceiling(ticks / 60f));
			return $"{totalSeconds / 60}:{totalSeconds % 60:00}";
		}
	}
}
