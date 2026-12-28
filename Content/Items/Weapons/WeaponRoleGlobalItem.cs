using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Veilward.Content.Items.Weapons
{
	/// <summary>
	/// Adds a role tag line to Veilward weapons so players can immediately tell whether a weapon
	/// is meant for single-target damage, crowd clear, homing, control or summon support.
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
			tooltips.Insert(nameIndex >= 0 ? nameIndex + 1 : 0, line);
		}
	}
}
