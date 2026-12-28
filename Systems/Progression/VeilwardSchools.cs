using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace Veilward.Systems.Progression
{
	/// <summary>
	/// Four vanilla-class build identities ("schools") introduced in 9AD.
	/// Each school names its core armor line, one operational accessory and one custom potion
	/// so tooltips and Loom Guide preparation hints can point players at distinct playstyles.
	/// </summary>
	public static class VeilwardSchools
	{
		public const string Guard = "Guard";
		public const string Hunt = "Hunt";
		public const string Resonance = "Resonance";
		public const string Command = "Command";

		public static readonly string[] All = { Guard, Hunt, Resonance, Command };

		private static readonly Dictionary<string, string> ItemSchool = new Dictionary<string, string>
		{
			// Melee · Loomguard: tanky counter-play.
			["LoomwardenHelm"] = Guard,
			["LoomwardenBreastplate"] = Guard,
			["LoomwardenGreaves"] = Guard,
			["HeraldHelm"] = Guard,
			["HeraldBreastplate"] = Guard,
			["HeraldGreaves"] = Guard,
			["AscendantHelm"] = Guard,
			["AscendantBreastplate"] = Guard,
			["AscendantGreaves"] = Guard,
			["ColossusCarapace"] = Guard,
			["StitchboundBuckler"] = Guard,
			["LoomguardCounter"] = Guard,
			["SpoolstoneGuard"] = Guard,

			// Ranged · Needlewing Hunt: mobile crit and marks.
			["NeedlefangMask"] = Hunt,
			["NeedlefangVisor"] = Hunt,
			["NeedlefangBreastplate"] = Hunt,
			["NeedlefangGreaves"] = Hunt,
			["SpindleWraithMask"] = Hunt,
			["SpindleWraithHood"] = Hunt,
			["SpindleWraithBreastplate"] = Hunt,
			["SpindleWraithGreaves"] = Hunt,
			["MothqueenVisor"] = Hunt,
			["MothqueenCowl"] = Hunt,
			["MothqueenBreastplate"] = Hunt,
			["MothqueenGreaves"] = Hunt,
			["MatriarchPlume"] = Hunt,
			["SilkstepDraught"] = Hunt,
			["HuntersSigil"] = Hunt,
			["MothqueenVeil"] = Hunt,
			["NeedlefangBand"] = Hunt,

			// Magic · Starweave Resonance: mana loop and echo bursts.
			["GossamerHood"] = Resonance,
			["GossamerRobe"] = Resonance,
			["GossamerLeggings"] = Resonance,
			["FrayedMask"] = Resonance,
			["FrayedRobe"] = Resonance,
			["FrayedLeggings"] = Resonance,
			["StarweaveHood"] = Resonance,
			["StarweaveRobe"] = Resonance,
			["StarweaveLeggings"] = Resonance,
			["StarspindleFocus"] = Resonance,
			["LoomResonanceTonic"] = Resonance,
			["ManaOverflowMantle"] = Resonance,
			["SpindleWraithCharm"] = Resonance,

			// Summon · Mothswarm Command: many minions and extra shots.
			["GossamerCowl"] = Command,
			["FrayedCirclet"] = Command,
			["UnravelerHood"] = Command,
			["UnravelerRobe"] = Command,
			["UnravelerLeggings"] = Command,
			["ChoirHarmonic"] = Command,
			["ArchivistLens"] = Command,
			["ResonantCallTonic"] = Command,
			["WeaversCommandWhistle"] = Command
		};

		public static string GetSchoolForItem(string itemName)
		{
			if (string.IsNullOrEmpty(itemName))
			{
				return null;
			}
			return ItemSchool.TryGetValue(itemName, out string school) ? school : null;
		}

		public static string GetSchoolForDamageClass(DamageClass damageClass)
		{
			if (damageClass == DamageClass.Melee)
			{
				return Guard;
			}
			if (damageClass == DamageClass.Ranged)
			{
				return Hunt;
			}
			if (damageClass == DamageClass.Magic)
			{
				return Resonance;
			}
			if (damageClass == DamageClass.Summon)
			{
				return Command;
			}
			return null;
		}

		// ---- 9AE/9AF armor set mechanical bonuses (armor pieces keep their existing stats; full sets grant a school verb) ----
		private static readonly string[][] GuardSets =
		{
			new[] { "LoomwardenHelm", "LoomwardenBreastplate", "LoomwardenGreaves" },
			new[] { "HeraldHelm", "HeraldBreastplate", "HeraldGreaves" },
			new[] { "AscendantHelm", "AscendantBreastplate", "AscendantGreaves" }
		};

		private static readonly string[][] HuntSets =
		{
			new[] { "NeedlefangMask", "NeedlefangBreastplate", "NeedlefangGreaves" },
			new[] { "SpindleWraithHood", "SpindleWraithBreastplate", "SpindleWraithGreaves" },
			new[] { "MothqueenVisor", "MothqueenBreastplate", "MothqueenGreaves" }
		};

		private static readonly string[][] ResonanceSets =
		{
			new[] { "GossamerHood", "GossamerRobe", "GossamerLeggings" },
			new[] { "FrayedMask", "FrayedRobe", "FrayedLeggings" },
			new[] { "StarweaveHood", "StarweaveRobe", "StarweaveLeggings" }
		};

		private static readonly string[][] CommandSets =
		{
			new[] { "GossamerCowl", "GossamerRobe", "GossamerLeggings" },
			new[] { "FrayedCirclet", "FrayedRobe", "FrayedLeggings" },
			new[] { "MothqueenCowl", "MothqueenBreastplate", "MothqueenGreaves" },
			new[] { "UnravelerHood", "UnravelerRobe", "UnravelerLeggings" }
		};

		public static bool HasGuardSet(Player player) => HasAnySet(player, GuardSets);
		public static bool HasHuntSet(Player player) => HasAnySet(player, HuntSets);
		public static bool HasResonanceSet(Player player) => HasAnySet(player, ResonanceSets);
		public static bool HasCommandSet(Player player) => HasAnySet(player, CommandSets);

		private static bool HasAnySet(Player player, string[][] sets)
		{
			if (player == null)
			{
				return false;
			}
			foreach (string[] set in sets)
			{
				bool all = true;
				for (int i = 0; i < 3; i++)
				{
					Item piece = player.armor[i];
					if (piece == null || piece.IsAir || piece.ModItem == null || piece.ModItem.Name != set[i])
					{
						all = false;
						break;
					}
				}
				if (all)
				{
					return true;
				}
			}
			return false;
		}
	}
}
