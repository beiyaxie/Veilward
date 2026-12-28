using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Systems.Progression;

namespace Veilward.Content.Items.Weapons
{
	/// <summary>
	/// Adds a role tag line and a recommended school line to Veilward weapons so players can
	/// immediately tell whether a weapon is meant for single-target, crowd clear, homing,
	/// control or summon support, and which class school it belongs to.
	/// </summary>
	public class WeaponRoleGlobalItem : GlobalItem
	{
		private static readonly HashSet<string> ClearWeapons = new HashSet<string>
		{
			"MothlightBlade", "Fangpiercer", "WardensLoomblade", "WraithSpindleblade",
			"MatronsSpindle", "LuminousCocoon", "NeedleShardStaff", "WardensWarp",
			"FrayedBoltLauncher", "UnravelingRay", "SpindleVolley", "TensionWire",
			"SpoolChain", "ChoirbreakerBlade", "HeraldsSeverance", "AscendantLoomblade",
			"MothqueenTalons", "StarspindleBlade", "OracleSeveringEdge", "UnravelersEnd",
			"UnwovenKingsEdge", "ColossusAnchor"
		};

		private static readonly HashSet<string> HomingWeapons = new HashSet<string>
		{
			"ThreadOfDawn", "SpindleWraithBow", "LoomwardensThread", "WraithThread"
		};

		private static readonly HashSet<string> ControlWeapons = new HashSet<string>
		{
			"TensionWire", "SpoolChain"
		};

		public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
		{
			if (item == null || item.IsAir || item.damage <= 0 || item.ModItem == null || item.ModItem.Mod.Name != "Veilward")
			{
				return;
			}
			string name = item.ModItem.Name;
			string roleKey;
			if (item.DamageType == DamageClass.Summon)
			{
				roleKey = "Summon";
			}
			else if (HomingWeapons.Contains(name))
			{
				roleKey = "Homing";
			}
			else if (ControlWeapons.Contains(name))
			{
				roleKey = "Control";
			}
			else if (ClearWeapons.Contains(name))
			{
				roleKey = "Clear";
			}
			else if (item.DamageType == DamageClass.Melee || item.DamageType == DamageClass.Ranged || item.DamageType == DamageClass.Magic)
			{
				roleKey = "Single";
			}
			else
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
			}
		}
	}
}
