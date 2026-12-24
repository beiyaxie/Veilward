namespace Veilward.Systems.Oaths
{
	public enum OathId : byte
	{
		None = 0,
		Loom = 1,
		Moth = 2,
		Spindle = 3,
		Warden = 4,
		Unraveler = 5,
		Mothkeeper = 6,
		Weaver = 7,
		Frayed = 8,
		Needle = 9,
		Warp = 10,
		Weft = 11,
		LastThread = 12
	}

	public enum SigilId : byte
	{
		None = 0,
		Gossamer = 1,
		Needle = 2,
		Cocoon = 3,
		Loomstep = 4,
		Spindle = 5,
		Frayed = 6,
		Choir = 7,
		Stitching = 8,
		Herald = 9,
		Spool = 10,
		Warden = 11,
		Ascendant = 12,
		Mothqueen = 13,
		Starweft = 14,
		Oracle = 15,
		Echo = 16,
		Unwoven = 17,
		Tapestry = 18,
		Trials = 19,
		LastThread = 20
	}

	public static class OathDefinitions
	{
		public const int OathCount = 12;
		public const int SigilCount = 20;

		public static string GetOathNameKey(OathId id)
		{
			return $"Mods.Veilward.Oaths.{id}.DisplayName";
		}

		public static string GetSigilNameKey(SigilId id)
		{
			return $"Mods.Veilward.Sigils.{id}.DisplayName";
		}

		public static bool IsUnlockedByDefault(OathId id)
		{
			return id == OathId.Loom || id == OathId.Moth || id == OathId.Spindle || id == OathId.Warden;
		}

		public static bool IsUnlockedByDefault(SigilId id)
		{
			return id == SigilId.Gossamer || id == SigilId.Needle || id == SigilId.Cocoon || id == SigilId.Loomstep;
		}
	}
}
