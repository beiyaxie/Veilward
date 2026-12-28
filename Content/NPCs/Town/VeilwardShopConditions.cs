using Terraria;
using Terraria.ModLoader;
using Veilward.Systems.Progression;

namespace Veilward.Content.NPCs.Town
{
	internal static class VeilwardShopConditions
	{
		public static readonly Condition P1 = new Condition("Mods.Veilward.ShopConditions.P1", () => ModContent.GetInstance<VeilwardWorld>().DownedMothlightMatron);
		public static readonly Condition P2 = new Condition("Mods.Veilward.ShopConditions.P2", () => ModContent.GetInstance<VeilwardWorld>().DownedNeedlefang);
		public static readonly Condition P3 = new Condition("Mods.Veilward.ShopConditions.P3", () => ModContent.GetInstance<VeilwardWorld>().DownedLoomwarden);
		public static readonly Condition H1 = new Condition("Mods.Veilward.ShopConditions.H1", () => ModContent.GetInstance<VeilwardWorld>().DownedSpindleWraith);
		public static readonly Condition H2 = new Condition("Mods.Veilward.ShopConditions.H2", () => ModContent.GetInstance<VeilwardWorld>().DownedSpoolwyrm);
		public static readonly Condition H3 = new Condition("Mods.Veilward.ShopConditions.H3", () => ModContent.GetInstance<VeilwardWorld>().DownedFrayedChoir);
		public static readonly Condition H4 = new Condition("Mods.Veilward.ShopConditions.H4", () => ModContent.GetInstance<VeilwardWorld>().DownedStitchworkColossus);
		public static readonly Condition H5 = new Condition("Mods.Veilward.ShopConditions.H5", () => ModContent.GetInstance<VeilwardWorld>().DownedUnravelingHerald);
		public static readonly Condition PM5 = new Condition("Mods.Veilward.ShopConditions.PM5", () => ModContent.GetInstance<VeilwardWorld>().DownedEchoOfTheUnraveler);
		public static readonly Condition PM7 = new Condition("Mods.Veilward.ShopConditions.PM7", () => ModContent.GetInstance<VeilwardWorld>().DownedUnraveler);
	}
}
