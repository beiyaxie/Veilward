using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.NPCs.Bosses;

namespace Veilward.Systems.Progression
{
	public static class VeilwardGuide
	{
		public static string GetProgressionHintKey()
		{
			return "Mods.Veilward.Guide.Steps." + GetProgressionStep();
		}

		public static string GetPreparationHintKey()
		{
			return "Mods.Veilward.Guide.Prep." + GetProgressionStep();
		}

		/// <summary>
		/// Prints the long preparation line as separate readable chat lines (9AG readability fix).
		/// Splits on both Chinese and English segment separators.
		/// </summary>
		public static void SendPreparationHint()
		{
			string raw = Language.GetTextValue(GetPreparationHintKey());
			string[] parts = raw.Split(new[] { '|', '｜' }, StringSplitOptions.RemoveEmptyEntries);
			bool headerPrinted = false;
			for (int i = 0; i < parts.Length; i++)
			{
				string part = parts[i].Trim();
				if (part.Length == 0)
				{
					continue;
				}
				if (!headerPrinted && (part == "准备" || part.Equals("Prep", StringComparison.OrdinalIgnoreCase)))
				{
					Main.NewText(part, new Color(255, 232, 160));
					headerPrinted = true;
					continue;
				}
				headerPrinted = true;
				bool warning = part.Contains("注意") || part.StartsWith("Note", StringComparison.OrdinalIgnoreCase);
				Main.NewText((warning ? "⚠ " : "• ") + part, warning ? new Color(255, 214, 150) : new Color(170, 225, 245));
			}
		}

		/// <summary>
		/// 9AK Boss loop cheat sheet: prints the active boss's next pattern, countdown and full cycle,
		/// or the next main boss's fixed cycle plus its rule reminder.
		/// </summary>
		public static void SendBossLoopHint()
		{
			Main.NewText(Language.GetTextValue("Mods.Veilward.Guide.BossLoop.Header"), new Color(255, 232, 160));

			NPC activeBoss = null;
			BossSpectacleGlobalNPC activeSpectacle = null;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc == null || !npc.active)
				{
					continue;
				}
				BossSpectacleGlobalNPC spectacle = npc.GetGlobalNPC<BossSpectacleGlobalNPC>();
				if (spectacle != null && spectacle.BossSlot >= 1 && spectacle.BossSlot <= 16)
				{
					activeBoss = npc;
					activeSpectacle = spectacle;
					break;
				}
			}

			int slot;
			if (activeBoss != null && activeSpectacle != null)
			{
				slot = activeSpectacle.BossSlot;
				int phase = Math.Clamp(activeSpectacle.LastPhase, 0, 2);
				int index = activeSpectacle.PatternIndex;
				string bossName = Lang.GetNPCNameValue(activeBoss.type);
				string nextName = PatternDisplayName(BossSpectacleGlobalNPC.GetPatternForPhase(slot, phase, index));
				string seconds = Math.Max(0f, activeSpectacle.PatternTimer / 60f).ToString("0.0");
				Main.NewText(Language.GetTextValue("Mods.Veilward.Guide.BossLoop.ActiveBoss", bossName, slot, phase + 1, index), new Color(170, 225, 245));
				Main.NewText(Language.GetTextValue("Mods.Veilward.Guide.BossLoop.NextMove", nextName, seconds), new Color(150, 230, 210));
				Main.NewText(Language.GetTextValue("Mods.Veilward.Guide.BossLoop.Loop", BuildCycleText(slot)), new Color(190, 210, 255));
			}
			else
			{
				slot = GetNextBossSlot();
				if (slot <= 0)
				{
					Main.NewText(Language.GetTextValue("Mods.Veilward.Guide.BossLoop.Endgame"), new Color(170, 225, 245));
				}
				else if (slot == 5 && !Main.hardMode)
				{
					Main.NewText(Language.GetTextValue("Mods.Veilward.Guide.BossLoop.HardmodeNote"), new Color(255, 214, 150));
				}
				else
				{
					string bossName = Lang.GetNPCNameValue(BossSpectacleGlobalNPC.GetBossNpcType(slot));
					Main.NewText(Language.GetTextValue("Mods.Veilward.Guide.BossLoop.NextBoss", bossName, slot), new Color(170, 225, 245));
					Main.NewText(Language.GetTextValue("Mods.Veilward.Guide.BossLoop.Loop", BuildCycleText(slot)), new Color(190, 210, 255));
				}
			}

			Main.NewText(Language.GetTextValue("Mods.Veilward.Guide.BossLoop.PhaseNote"), new Color(190, 210, 255));
			if (slot > 0)
			{
				string ruleKey = slot switch
				{
					4 => "RuleP4",
					6 => "RuleH2",
					7 => "RuleH3",
					8 => "RuleH4",
					9 => "RuleH5",
					10 => "RulePM1",
					13 => "RulePM4",
					14 => "RulePM5",
					16 => "RulePM7",
					_ => "RuleGeneral"
				};
				Main.NewText(Language.GetTextValue("Mods.Veilward.Guide.BossLoop." + ruleKey), new Color(255, 214, 150));
			}
		}

		private static string BuildCycleText(int slot)
		{
			int length = BossSpectacleGlobalNPC.GetBossPatternCycleLength(slot);
			string[] parts = new string[length];
			for (int i = 0; i < length; i++)
			{
				parts[i] = PatternDisplayName(BossSpectacleGlobalNPC.GetBossPatternCycleEntry(slot, i));
			}
			return string.Join(" > ", parts);
		}

		private static string PatternDisplayName(int pattern)
		{
			return pattern switch
			{
				0 => Language.GetTextValue("Mods.Veilward.BossPatterns.Spiral"),
				1 => Language.GetTextValue("Mods.Veilward.BossPatterns.Fan"),
				2 => Language.GetTextValue("Mods.Veilward.BossPatterns.Snake"),
				_ => Language.GetTextValue("Mods.Veilward.BossPatterns.Mines")
			};
		}

		private static int GetNextBossSlot()
		{
			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
			if (!world.DownedMothlightMatron) return 1;
			if (!world.DownedNeedlefang) return 2;
			if (!world.DownedLoomwarden) return 3;
			if (!world.DownedUnravelingHand) return 4;
			if (!world.DownedSpindleWraith) return 5;
			if (!world.DownedSpoolwyrm) return 6;
			if (!world.DownedFrayedChoir) return 7;
			if (!world.DownedStitchworkColossus) return 8;
			if (!world.DownedUnravelingHerald) return 9;
			if (!world.DownedLoomguardAscendant) return 10;
			if (!world.DownedMothqueenAscendant) return 11;
			if (!world.DownedSpindleOfStars) return 12;
			if (!world.DownedFrayedOracle) return 13;
			if (!world.DownedEchoOfTheUnraveler) return 14;
			if (!world.DownedUnwovenKing) return 15;
			if (!world.DownedUnraveler) return 16;
			return 0;
		}

		private static string GetProgressionStep()
		{
			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();

			if (!world.DownedMothlightMatron) return "P1";
			if (!world.DownedNeedlefang) return "P2";
			if (!world.DownedLoomwarden) return "P3";
			if (!world.DownedUnravelingHand) return "P4";
			if (!Main.hardMode) return "Hardmode";
			if (!world.DownedSpindleWraith) return "H1";
			if (!world.DownedSpoolwyrm) return "H2";
			if (!world.DownedFrayedChoir) return "H3";
			if (!world.DownedStitchworkColossus) return "H4";
			if (!world.DownedUnravelingHerald) return "H5";
			if (!NPC.downedMoonlord) return "MoonLord";
			if (!world.DownedLoomguardAscendant) return "PM1";
			if (!world.DownedMothqueenAscendant) return "PM2";
			if (!world.DownedSpindleOfStars) return "PM3";
			if (!world.DownedFrayedOracle) return "PM4";
			if (!world.DownedEchoOfTheUnraveler) return "PM5";
			if (!world.DownedUnwovenKing) return "PM6";
			if (!world.DownedUnraveler) return "PM7";
			return "Endgame";
		}
	}
}
