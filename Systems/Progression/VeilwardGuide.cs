using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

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
