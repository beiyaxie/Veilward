using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Systems.Progression;

namespace Veilward.Content.Items
{
	/// <summary>
	/// Appends the school identity line (name, role, core gear) to core armor, accessory and
	/// potion tooltips so players can see how a piece fits a build without opening a wiki.
	/// </summary>
	public class SchoolIdentityGlobalItem : GlobalItem
	{
		public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
		{
			if (item == null || item.IsAir || item.ModItem == null || item.ModItem.Mod.Name != "Veilward")
			{
				return;
			}
			string school = VeilwardSchools.GetSchoolForItem(item.ModItem.Name);
			if (school == null)
			{
				return;
			}
			TooltipLine line = new TooltipLine(Mod, "VeilwardSchoolIdentity",
				Language.GetTextValue("Mods.Veilward.Schools." + school + ".Tooltip"))
			{
				OverrideColor = new Color(255, 224, 150)
			};
			tooltips.Add(line);
			if (item.headSlot != -1 || item.bodySlot != -1 || item.legSlot != -1)
			{
				TooltipLine setLine = new TooltipLine(Mod, "VeilwardSchoolSetBonus",
					Language.GetTextValue("Mods.Veilward.Schools." + school + ".SetBonus"))
				{
					OverrideColor = new Color(176, 232, 255)
				};
				tooltips.Add(setLine);
			}
		}
	}
}
