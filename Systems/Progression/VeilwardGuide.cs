using Terraria;
using Terraria.ModLoader;

namespace Veilward.Systems.Progression
{
	public static class VeilwardGuide
	{
		public static string GetProgressionHintKey()
		{
			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();

			if (!world.DownedMothlightMatron)
			{
				return "Mods.Veilward.Guide.Steps.P1";
			}
			if (!world.DownedNeedlefang)
			{
				return "Mods.Veilward.Guide.Steps.P2";
			}
			if (!world.DownedLoomwarden)
			{
				return "Mods.Veilward.Guide.Steps.P3";
			}
			if (!world.DownedUnravelingHand)
			{
				return "Mods.Veilward.Guide.Steps.P4";
			}
			if (!Main.hardMode)
			{
				return "Mods.Veilward.Guide.Steps.Hardmode";
			}
			if (!world.DownedSpindleWraith)
			{
				return "Mods.Veilward.Guide.Steps.H1";
			}
			if (!world.DownedSpoolwyrm)
			{
				return "Mods.Veilward.Guide.Steps.H2";
			}
			if (!world.DownedFrayedChoir)
			{
				return "Mods.Veilward.Guide.Steps.H3";
			}
			if (!world.DownedStitchworkColossus)
			{
				return "Mods.Veilward.Guide.Steps.H4";
			}
			if (!world.DownedUnravelingHerald)
			{
				return "Mods.Veilward.Guide.Steps.H5";
			}
			if (!NPC.downedMoonlord)
			{
				return "Mods.Veilward.Guide.Steps.MoonLord";
			}
			if (!world.DownedLoomguardAscendant)
			{
				return "Mods.Veilward.Guide.Steps.PM1";
			}
			if (!world.DownedMothqueenAscendant)
			{
				return "Mods.Veilward.Guide.Steps.PM2";
			}
			if (!world.DownedSpindleOfStars)
			{
				return "Mods.Veilward.Guide.Steps.PM3";
			}
			if (!world.DownedFrayedOracle)
			{
				return "Mods.Veilward.Guide.Steps.PM4";
			}
			if (!world.DownedEchoOfTheUnraveler)
			{
				return "Mods.Veilward.Guide.Steps.PM5";
			}
			if (!world.DownedUnwovenKing)
			{
				return "Mods.Veilward.Guide.Steps.PM6";
			}
			if (!world.DownedUnraveler)
			{
				return "Mods.Veilward.Guide.Steps.PM7";
			}

			return "Mods.Veilward.Guide.Steps.Endgame";
		}
	}
}
