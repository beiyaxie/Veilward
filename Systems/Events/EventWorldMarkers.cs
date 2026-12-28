using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Tiles;

namespace Veilward.Systems.Events
{
	public enum EventMarkerKind
	{
		Silkstorm = 0,
		Tide = 1,
		Loomquake = 2,
		GossamerShift = 3,
		DepthsShift = 4,
		TapestryShift = 5,
		Mothfall = 6
	}

	/// <summary>
	/// Places and finds the permanent map-visible, right-clickable world marker tiles (9AE/9AF).
	/// </summary>
	public static class EventWorldMarkers
	{
		public static int GetTileType(EventMarkerKind kind)
		{
			return kind switch
			{
				EventMarkerKind.Silkstorm => ModContent.TileType<SilkstormWreckTile>(),
				EventMarkerKind.Tide => ModContent.TileType<TideRiftTile>(),
				EventMarkerKind.Loomquake => ModContent.TileType<LoomEmberPillarTile>(),
				EventMarkerKind.GossamerShift => ModContent.TileType<GossamerShiftRelic>(),
				EventMarkerKind.DepthsShift => ModContent.TileType<DepthsShiftRelic>(),
				EventMarkerKind.TapestryShift => ModContent.TileType<TapestryShiftRelic>(),
				_ => ModContent.TileType<MothfallRelicTile>()
			};
		}

		public static bool MarkerExistsNear(EventMarkerKind kind, int tileX, int tileY, int radius = 14)
		{
			int type = GetTileType(kind);
			for (int x = tileX - radius; x <= tileX + radius; x++)
			{
				for (int y = tileY - radius; y <= tileY + radius; y++)
				{
					if (WorldGen.InWorld(x, y) && Main.tile[x, y].HasTile && Main.tile[x, y].TileType == type)
					{
						return true;
					}
				}
			}
			return false;
		}

		public static bool FindExisting(EventMarkerKind kind, int tileX, int tileY, int radius, out int foundX, out int foundY)
		{
			int type = GetTileType(kind);
			for (int x = tileX - radius; x <= tileX + radius; x++)
			{
				for (int y = tileY - radius; y <= tileY + radius; y++)
				{
					if (WorldGen.InWorld(x, y) && Main.tile[x, y].HasTile && Main.tile[x, y].TileType == type)
					{
						foundX = x;
						foundY = y;
						return true;
					}
				}
			}
			foundX = -1;
			foundY = -1;
			return false;
		}

		/// <summary>
		/// Finds nearby ground below/above tileY and places a 1x1 marker tile on top of solid ground.
		/// Server/singleplayer authoritative; syncs the tile square in multiplayer.
		/// </summary>
		public static bool TryPlaceNear(EventMarkerKind kind, int tileX, int tileY, out int placedX, out int placedY, int radius = 16, int depth = 90)
		{
			placedX = -1;
			placedY = -1;
			if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				return false;
			}
			if (FindExisting(kind, tileX, tileY, radius, out placedX, out placedY))
			{
				return true;
			}
			int type = GetTileType(kind);
			int[] offsets = new int[radius * 2 + 1];
			offsets[0] = 0;
			for (int r = 1; r <= radius; r++)
			{
				offsets[r * 2 - 1] = r;
				offsets[r * 2] = -r;
			}
			foreach (int dx in offsets)
			{
				int x = tileX + dx;
				for (int y = tileY - 12; y <= tileY + depth; y++)
				{
					if (!WorldGen.InWorld(x, y, 2))
					{
						continue;
					}
					if (Main.tile[x, y].HasTile || !WorldGen.SolidTile(x, y + 1))
					{
						continue;
					}
					if (Main.tile[x, y + 1].IsHalfBlock || Main.tile[x, y + 1].Slope != 0)
					{
						continue;
					}
					if (WorldGen.PlaceTile(x, y, type, true, false))
					{
						if (Main.tile[x, y].HasTile && Main.tile[x, y].TileType == type)
						{
							placedX = x;
							placedY = y;
							if (Main.netMode == NetmodeID.Server)
							{
								NetMessage.SendTileSquare(-1, x, y, 1);
							}
							return true;
						}
					}
				}
			}
			return false;
		}
	}
}
