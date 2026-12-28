using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Veilward.Systems.Progression
{
	public class VeilwardWorld : ModSystem
	{
		public bool DownedMothlightMatron { get; set; }
		public bool DownedGossamerStalker { get; set; }
		public bool DownedNeedlefang { get; set; }
		public bool DownedLoomwarden { get; set; }
		public bool DownedUnravelingHand { get; set; }
		public bool DownedSpindleWraith { get; set; }
		public bool DownedSpoolwyrm { get; set; }
		public bool DownedFrayedChoir { get; set; }
		public bool DownedStitchworkColossus { get; set; }
		public bool DownedUnravelingHerald { get; set; }
		public bool DownedLoomguardAscendant { get; set; }
		public bool DownedMothqueenAscendant { get; set; }
		public bool DownedSpindleOfStars { get; set; }
		public bool DownedFrayedOracle { get; set; }
		public bool DownedEchoOfTheUnraveler { get; set; }
		public bool DownedUnwovenKing { get; set; }
		public bool DownedUnraveler { get; set; }
		public bool SilkstormCleared { get; set; }
		public bool UnravelingTideCleared { get; set; }
		public bool LoomquakeCleared { get; set; }

		public override void OnWorldUnload()
		{
			DownedMothlightMatron = false;
			DownedGossamerStalker = false;
			DownedNeedlefang = false;
			DownedLoomwarden = false;
			DownedUnravelingHand = false;
			DownedSpindleWraith = false;
			DownedSpoolwyrm = false;
			DownedFrayedChoir = false;
			DownedStitchworkColossus = false;
			DownedUnravelingHerald = false;
			DownedLoomguardAscendant = false;
			DownedMothqueenAscendant = false;
			DownedSpindleOfStars = false;
			DownedFrayedOracle = false;
			DownedEchoOfTheUnraveler = false;
			DownedUnwovenKing = false;
			DownedUnraveler = false;
			SilkstormCleared = false;
			UnravelingTideCleared = false;
			LoomquakeCleared = false;
		}

		public override void SaveWorldData(TagCompound tag)
		{
			if (DownedMothlightMatron)
			{
				tag["downedMothlightMatron"] = true;
			}
			if (DownedGossamerStalker)
			{
				tag["downedGossamerStalker"] = true;
			}
			if (DownedNeedlefang)
			{
				tag["downedNeedlefang"] = true;
			}
			if (DownedLoomwarden)
			{
				tag["downedLoomwarden"] = true;
			}
			if (DownedUnravelingHand)
			{
				tag["downedUnravelingHand"] = true;
			}
			if (DownedSpindleWraith)
			{
				tag["downedSpindleWraith"] = true;
			}
			if (DownedSpoolwyrm)
			{
				tag["downedSpoolwyrm"] = true;
			}
			if (DownedFrayedChoir)
			{
				tag["downedFrayedChoir"] = true;
			}
			if (DownedStitchworkColossus)
			{
				tag["downedStitchworkColossus"] = true;
			}
			if (DownedUnravelingHerald)
			{
				tag["downedUnravelingHerald"] = true;
			}
			if (DownedLoomguardAscendant)
			{
				tag["downedLoomguardAscendant"] = true;
			}
			if (DownedMothqueenAscendant)
			{
				tag["downedMothqueenAscendant"] = true;
			}
			if (DownedSpindleOfStars)
			{
				tag["downedSpindleOfStars"] = true;
			}
			if (DownedFrayedOracle)
			{
				tag["downedFrayedOracle"] = true;
			}
			if (DownedEchoOfTheUnraveler)
			{
				tag["downedEchoOfTheUnraveler"] = true;
			}
			if (DownedUnwovenKing)
			{
				tag["downedUnwovenKing"] = true;
			}
			if (DownedUnraveler)
			{
				tag["downedUnraveler"] = true;
			}
			if (SilkstormCleared)
			{
				tag["silkstormCleared"] = true;
			}
			if (UnravelingTideCleared)
			{
				tag["unravelingTideCleared"] = true;
			}
			if (LoomquakeCleared)
			{
				tag["loomquakeCleared"] = true;
			}
		}

		public override void LoadWorldData(TagCompound tag)
		{
			DownedMothlightMatron = tag.GetBool("downedMothlightMatron");
			DownedGossamerStalker = tag.GetBool("downedGossamerStalker");
			DownedNeedlefang = tag.GetBool("downedNeedlefang");
			DownedLoomwarden = tag.GetBool("downedLoomwarden");
			DownedUnravelingHand = tag.GetBool("downedUnravelingHand");
			DownedSpindleWraith = tag.GetBool("downedSpindleWraith");
			DownedSpoolwyrm = tag.GetBool("downedSpoolwyrm");
			DownedFrayedChoir = tag.GetBool("downedFrayedChoir");
			DownedStitchworkColossus = tag.GetBool("downedStitchworkColossus");
			DownedUnravelingHerald = tag.GetBool("downedUnravelingHerald");
			DownedLoomguardAscendant = tag.GetBool("downedLoomguardAscendant");
			DownedMothqueenAscendant = tag.GetBool("downedMothqueenAscendant");
			DownedSpindleOfStars = tag.GetBool("downedSpindleOfStars");
			DownedFrayedOracle = tag.GetBool("downedFrayedOracle");
			DownedEchoOfTheUnraveler = tag.GetBool("downedEchoOfTheUnraveler");
			DownedUnwovenKing = tag.GetBool("downedUnwovenKing");
			DownedUnraveler = tag.GetBool("downedUnraveler");
			SilkstormCleared = tag.GetBool("silkstormCleared");
			UnravelingTideCleared = tag.GetBool("unravelingTideCleared");
			LoomquakeCleared = tag.GetBool("loomquakeCleared");
		}

		public override void NetSend(BinaryWriter writer)
		{
			uint flags = 0;
			if (DownedMothlightMatron)
			{
				flags |= 1;
			}
			if (DownedGossamerStalker)
			{
				flags |= 2;
			}
			if (DownedNeedlefang)
			{
				flags |= 4;
			}
			if (DownedLoomwarden)
			{
				flags |= 8;
			}
			if (DownedUnravelingHand)
			{
				flags |= 16;
			}
			if (DownedSpindleWraith)
			{
				flags |= 32;
			}
			if (DownedSpoolwyrm)
			{
				flags |= 64;
			}
			if (DownedFrayedChoir)
			{
				flags |= 128;
			}
			if (DownedStitchworkColossus)
			{
				flags |= 256;
			}
			if (DownedUnravelingHerald)
			{
				flags |= 512;
			}
			if (DownedLoomguardAscendant)
			{
				flags |= 1024;
			}
			if (DownedMothqueenAscendant)
			{
				flags |= 2048;
			}
			if (DownedSpindleOfStars)
			{
				flags |= 4096;
			}
			if (DownedFrayedOracle)
			{
				flags |= 8192;
			}
			if (DownedEchoOfTheUnraveler)
			{
				flags |= 16384;
			}
			if (DownedUnwovenKing)
			{
				flags |= 32768;
			}
			if (DownedUnraveler)
			{
				flags |= 65536;
			}
			if (SilkstormCleared)
			{
				flags |= 131072;
			}
			if (UnravelingTideCleared)
			{
				flags |= 262144;
			}
			if (LoomquakeCleared)
			{
				flags |= 524288;
			}
			writer.Write(flags);
		}

		public override void NetReceive(BinaryReader reader)
		{
			uint flags = reader.ReadUInt32();
			DownedMothlightMatron = (flags & 1) != 0;
			DownedGossamerStalker = (flags & 2) != 0;
			DownedNeedlefang = (flags & 4) != 0;
			DownedLoomwarden = (flags & 8) != 0;
			DownedUnravelingHand = (flags & 16) != 0;
			DownedSpindleWraith = (flags & 32) != 0;
			DownedSpoolwyrm = (flags & 64) != 0;
			DownedFrayedChoir = (flags & 128) != 0;
			DownedStitchworkColossus = (flags & 256) != 0;
			DownedUnravelingHerald = (flags & 512) != 0;
			DownedLoomguardAscendant = (flags & 1024) != 0;
			DownedMothqueenAscendant = (flags & 2048) != 0;
			DownedSpindleOfStars = (flags & 4096) != 0;
			DownedFrayedOracle = (flags & 8192) != 0;
			DownedEchoOfTheUnraveler = (flags & 16384) != 0;
			DownedUnwovenKing = (flags & 32768) != 0;
			DownedUnraveler = (flags & 65536) != 0;
			SilkstormCleared = (flags & 131072) != 0;
			UnravelingTideCleared = (flags & 262144) != 0;
			LoomquakeCleared = (flags & 524288) != 0;
		}

		public void MarkMothlightMatronDefeated()
		{
			DownedMothlightMatron = true;
			SyncWorldData();
		}

		public void MarkGossamerStalkerDefeated()
		{
			DownedGossamerStalker = true;
			SyncWorldData();
		}

		public void MarkNeedlefangDefeated()
		{
			DownedNeedlefang = true;
			SyncWorldData();
		}

		public void MarkLoomwardenDefeated()
		{
			DownedLoomwarden = true;
			SyncWorldData();
		}

		public void MarkUnravelingHandDefeated()
		{
			DownedUnravelingHand = true;
			SyncWorldData();
		}

		public void MarkSpindleWraithDefeated()
		{
			DownedSpindleWraith = true;
			SyncWorldData();
		}

		public void MarkSpoolwyrmDefeated()
		{
			DownedSpoolwyrm = true;
			SyncWorldData();
		}

		public void MarkFrayedChoirDefeated()
		{
			DownedFrayedChoir = true;
			SyncWorldData();
		}

		public void MarkStitchworkColossusDefeated()
		{
			DownedStitchworkColossus = true;
			SyncWorldData();
		}

		public void MarkUnravelingHeraldDefeated()
		{
			DownedUnravelingHerald = true;
			SyncWorldData();
		}

		public void MarkLoomguardAscendantDefeated()
		{
			DownedLoomguardAscendant = true;
			SyncWorldData();
		}

		public void MarkMothqueenAscendantDefeated()
		{
			DownedMothqueenAscendant = true;
			SyncWorldData();
		}

		public void MarkSpindleOfStarsDefeated()
		{
			DownedSpindleOfStars = true;
			SyncWorldData();
		}

		public void MarkFrayedOracleDefeated()
		{
			DownedFrayedOracle = true;
			SyncWorldData();
		}

		public void MarkEchoOfTheUnravelerDefeated()
		{
			DownedEchoOfTheUnraveler = true;
			SyncWorldData();
		}

		public void MarkUnwovenKingDefeated()
		{
			DownedUnwovenKing = true;
			SyncWorldData();
		}

		public void MarkUnravelerDefeated()
		{
			DownedUnraveler = true;
			SyncWorldData();
		}

		public void MarkSilkstormCleared()
		{
			SilkstormCleared = true;
			SyncWorldData();
		}

		public void MarkUnravelingTideCleared()
		{
			UnravelingTideCleared = true;
			SyncWorldData();
		}

		public void MarkLoomquakeCleared()
		{
			LoomquakeCleared = true;
			SyncWorldData();
		}

		private static void SyncWorldData()
		{
			if (Main.netMode == NetmodeID.Server)
			{
				NetMessage.SendData(MessageID.WorldData);
			}
		}
	}
}
