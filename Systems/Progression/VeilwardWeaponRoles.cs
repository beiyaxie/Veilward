using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace Veilward.Systems.Progression
{
	/// <summary>
	/// Data-driven weapon role registry (9AE/9AF). Future weapons only need a single entry here
	/// (or can fall back to their DamageClass) instead of editing tooltip logic.
	/// </summary>
	public static class VeilwardWeaponRoles
	{
		public const string Single = "Single";
		public const string Clear = "Clear";
		public const string Homing = "Homing";
		public const string Control = "Control";
		public const string Summon = "Summon";

		private static readonly Dictionary<string, string> ExplicitRoles = new Dictionary<string, string>
		{
			// Crowd-clear weapons
			["MothlightBlade"] = Clear,
			["Fangpiercer"] = Clear,
			["WardensLoomblade"] = Clear,
			["WraithSpindleblade"] = Clear,
			["MatronsSpindle"] = Clear,
			["LuminousCocoon"] = Clear,
			["NeedleShardStaff"] = Clear,
			["WardensWarp"] = Clear,
			["FrayedBoltLauncher"] = Clear,
			["UnravelingRay"] = Clear,
			["SpindleVolley"] = Clear,
			["ChoirbreakerBlade"] = Clear,
			["HeraldsSeverance"] = Clear,
			["AscendantLoomblade"] = Clear,
			["MothqueenTalons"] = Clear,
			["StarspindleBlade"] = Clear,
			["OracleSeveringEdge"] = Clear,
			["UnravelersEnd"] = Clear,
			["UnwovenKingsEdge"] = Clear,
			["ColossusAnchor"] = Clear,

			// Homing / tracking weapons
			["ThreadOfDawn"] = Homing,
			["SpindleWraithBow"] = Homing,
			["LoomwardensThread"] = Homing,
			["WraithThread"] = Homing,

			// Control weapons (tags also listed above; control takes priority in role lookup)
			["TensionWire"] = Control,
			["SpoolChain"] = Control
		};

		public static string GetRole(Item item)
		{
			if (item == null || item.IsAir || item.damage <= 0 || item.ModItem == null || item.ModItem.Mod.Name != "Veilward")
			{
				return null;
			}
			if (item.DamageType == DamageClass.Summon)
			{
				return Summon;
			}
			if (item.ModItem != null && ExplicitRoles.TryGetValue(item.ModItem.Name, out string role))
			{
				return role;
			}
			if (item.DamageType == DamageClass.Melee || item.DamageType == DamageClass.Ranged || item.DamageType == DamageClass.Magic)
			{
				return Single;
			}
			return null;
		}
	}
}
