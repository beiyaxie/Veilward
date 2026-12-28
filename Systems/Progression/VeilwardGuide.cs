using Terraria;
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
