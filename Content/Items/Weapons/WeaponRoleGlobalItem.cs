using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Systems.Progression;

namespace Veilward.Content.Items.Weapons
{
	/// <summary>
	/// Adds a role tag line and a recommended school line to Veilward weapons using the central
	/// data-driven VeilwardWeaponRoles registry.
	/// </summary>
	public class WeaponRoleGlobalItem : GlobalItem
	{
		public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
		{
			string roleKey = VeilwardWeaponRoles.GetRole(item);
			if (roleKey == null)
			{
				return;
			}
			string text = Language.GetTextValue("Mods.Veilward.WeaponRoles." + roleKey);
			TooltipLine line = new TooltipLine(Mod, "VeilwardWeaponRole", text)
			{
				OverrideColor = new Color(170, 225, 235)
			};
			int nameIndex = tooltips.FindIndex(t => t.Name == "ItemName");
			int insertIndex = nameIndex >= 0 ? nameIndex + 1 : 0;
			tooltips.Insert(insertIndex, line);
			insertIndex++;

			string school = VeilwardSchools.GetSchoolForDamageClass(item.DamageType);
			if (school != null)
			{
				TooltipLine schoolLine = new TooltipLine(Mod, "VeilwardWeaponSchool",
					Language.GetTextValue("Mods.Veilward.Schools." + school + ".WeaponLine"))
				{
					OverrideColor = new Color(255, 224, 150)
				};
				tooltips.Insert(insertIndex, schoolLine);
				insertIndex++;
			}
			if (item.DamageType == DamageClass.Summon && item.ModItem is VeilwardSummonWeapon)
			{
				TooltipLine commandLine = new TooltipLine(Mod, "VeilwardSummonCommand",
					Language.GetTextValue("Mods.Veilward.WeaponRoles.SummonCommandTip"))
				{
					OverrideColor = new Color(170, 225, 235)
				};
				tooltips.Insert(insertIndex, commandLine);
			}
		}
	}
}
