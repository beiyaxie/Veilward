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
		// Visible world marker positions (tile coordinates) recorded on first event clears (9AE/9AF).
		public int SilkstormMarkerX { get; set; } = -1;
		public int SilkstormMarkerY { get; set; } = -1;
		public int TideMarkerX { get; set; } = -1;
		public int TideMarkerY { get; set; } = -1;
		public int LoomquakeMarkerX { get; set; } = -1;
		public int LoomquakeMarkerY { get; set; } = -1;
		public int MothfallMarkerX { get; set; } = -1;
		public int MothfallMarkerY { get; set; } = -1;
		public bool MothfallCleared { get; set; }
		public bool MothfallRelicPlaced { get; set; }
		public bool GossamerRelicPlaced { get; set; }
		public bool DepthsRelicPlaced { get; set; }
		public bool TapestryRelicPlaced { get; set; }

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
			SilkstormMarkerX = -1;
			SilkstormMarkerY = -1;
			TideMarkerX = -1;
			TideMarkerY = -1;
			LoomquakeMarkerX = -1;
			LoomquakeMarkerY = -1;
			MothfallMarkerX = -1;
			MothfallMarkerY = -1;
			MothfallCleared = false;
			MothfallRelicPlaced = false;
			GossamerRelicPlaced = false;
			DepthsRelicPlaced = false;
			TapestryRelicPlaced = false;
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
			if (SilkstormMarkerX > 0 && SilkstormMarkerY > 0)
			{
				tag["silkstormMarkerX"] = SilkstormMarkerX;
				tag["silkstormMarkerY"] = SilkstormMarkerY;
			}
			if (TideMarkerX > 0 && TideMarkerY > 0)
			{
				tag["tideMarkerX"] = TideMarkerX;
				tag["tideMarkerY"] = TideMarkerY;
			}
			if (LoomquakeMarkerX > 0 && LoomquakeMarkerY > 0)
			{
				tag["loomquakeMarkerX"] = LoomquakeMarkerX;
				tag["loomquakeMarkerY"] = LoomquakeMarkerY;
			}
			if (MothfallMarkerX > 0 && MothfallMarkerY > 0)
			{
				tag["mothfallMarkerX"] = MothfallMarkerX;
				tag["mothfallMarkerY"] = MothfallMarkerY;
			}
			if (MothfallCleared)
			{
				tag["mothfallCleared"] = true;
			}
			if (MothfallRelicPlaced)
			{
				tag["mothfallRelicPlaced"] = true;
			}
			if (GossamerRelicPlaced)
			{
				tag["gossamerRelicPlaced"] = true;
			}
			if (DepthsRelicPlaced)
			{
				tag["depthsRelicPlaced"] = true;
			}
			if (TapestryRelicPlaced)
			{
				tag["tapestryRelicPlaced"] = true;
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
			SilkstormMarkerX = tag.ContainsKey("silkstormMarkerX") ? tag.GetInt("silkstormMarkerX") : -1;
			SilkstormMarkerY = tag.ContainsKey("silkstormMarkerY") ? tag.GetInt("silkstormMarkerY") : -1;
			TideMarkerX = tag.ContainsKey("tideMarkerX") ? tag.GetInt("tideMarkerX") : -1;
			TideMarkerY = tag.ContainsKey("tideMarkerY") ? tag.GetInt("tideMarkerY") : -1;
			LoomquakeMarkerX = tag.ContainsKey("loomquakeMarkerX") ? tag.GetInt("loomquakeMarkerX") : -1;
			LoomquakeMarkerY = tag.ContainsKey("loomquakeMarkerY") ? tag.GetInt("loomquakeMarkerY") : -1;
			MothfallMarkerX = tag.ContainsKey("mothfallMarkerX") ? tag.GetInt("mothfallMarkerX") : -1;
			MothfallMarkerY = tag.ContainsKey("mothfallMarkerY") ? tag.GetInt("mothfallMarkerY") : -1;
			MothfallCleared = tag.GetBool("mothfallCleared");
			MothfallRelicPlaced = tag.GetBool("mothfallRelicPlaced");
			GossamerRelicPlaced = tag.GetBool("gossamerRelicPlaced");
			DepthsRelicPlaced = tag.GetBool("depthsRelicPlaced");
			TapestryRelicPlaced = tag.GetBool("tapestryRelicPlaced");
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
			if (GossamerRelicPlaced)
			{
				flags |= 1048576;
			}
			if (DepthsRelicPlaced)
			{
				flags |= 2097152;
			}
			if (TapestryRelicPlaced)
			{
				flags |= 4194304;
			}
			if (MothfallCleared)
			{
				flags |= 8388608;
			}
			if (MothfallRelicPlaced)
			{
				flags |= 16777216;
			}
			writer.Write(flags);
			writer.Write(SilkstormMarkerX);
			writer.Write(SilkstormMarkerY);
			writer.Write(TideMarkerX);
			writer.Write(TideMarkerY);
			writer.Write(LoomquakeMarkerX);
			writer.Write(LoomquakeMarkerY);
			writer.Write(MothfallMarkerX);
			writer.Write(MothfallMarkerY);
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
			GossamerRelicPlaced = (flags & 1048576) != 0;
			DepthsRelicPlaced = (flags & 2097152) != 0;
			TapestryRelicPlaced = (flags & 4194304) != 0;
			MothfallCleared = (flags & 8388608) != 0;
			MothfallRelicPlaced = (flags & 16777216) != 0;
			SilkstormMarkerX = reader.ReadInt32();
			SilkstormMarkerY = reader.ReadInt32();
			TideMarkerX = reader.ReadInt32();
			TideMarkerY = reader.ReadInt32();
			LoomquakeMarkerX = reader.ReadInt32();
			LoomquakeMarkerY = reader.ReadInt32();
			MothfallMarkerX = reader.ReadInt32();
			MothfallMarkerY = reader.ReadInt32();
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

		public void MarkSilkstormCleared(int markerTileX = -1, int markerTileY = -1)
		{
			SilkstormCleared = true;
			if (markerTileX > 0 && markerTileY > 0)
			{
				SilkstormMarkerX = markerTileX;
				SilkstormMarkerY = markerTileY;
			}
			SyncWorldData();
		}

		public void MarkUnravelingTideCleared(int markerTileX = -1, int markerTileY = -1)
		{
			UnravelingTideCleared = true;
			if (markerTileX > 0 && markerTileY > 0)
			{
				TideMarkerX = markerTileX;
				TideMarkerY = markerTileY;
			}
			SyncWorldData();
		}

		public void MarkLoomquakeCleared(int markerTileX = -1, int markerTileY = -1)
		{
			LoomquakeCleared = true;
			if (markerTileX > 0 && markerTileY > 0)
			{
				LoomquakeMarkerX = markerTileX;
				LoomquakeMarkerY = markerTileY;
			}
			SyncWorldData();
		}

		public void MarkMothfallCleared()
		{
			MothfallCleared = true;
			SyncWorldData();
		}

		public void MarkMothfallRelicPlaced(int tileX = -1, int tileY = -1)
		{
			MothfallRelicPlaced = true;
			if (tileX > 0 && tileY > 0)
			{
				MothfallMarkerX = tileX;
				MothfallMarkerY = tileY;
			}
			SyncWorldData();
		}

		public void ResetEventProgressForTesting()
		{
			SilkstormCleared = false;
			UnravelingTideCleared = false;
			LoomquakeCleared = false;
			SilkstormMarkerX = -1;
			SilkstormMarkerY = -1;
			TideMarkerX = -1;
			TideMarkerY = -1;
			LoomquakeMarkerX = -1;
			LoomquakeMarkerY = -1;
			MothfallCleared = false;
			MothfallRelicPlaced = false;
			MothfallMarkerX = -1;
			MothfallMarkerY = -1;
			GossamerRelicPlaced = false;
			DepthsRelicPlaced = false;
			TapestryRelicPlaced = false;
			SyncWorldData();
		}

		public void MarkGossamerRelicPlaced()
		{
			GossamerRelicPlaced = true;
			SyncWorldData();
		}

		public void MarkDepthsRelicPlaced()
		{
			DepthsRelicPlaced = true;
			SyncWorldData();
		}

		public void MarkTapestryRelicPlaced()
		{
			TapestryRelicPlaced = true;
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
