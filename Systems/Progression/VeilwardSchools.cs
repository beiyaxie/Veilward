using System.Collections.Generic;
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
	}
}
