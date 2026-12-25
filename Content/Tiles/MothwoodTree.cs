using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Placeables;

namespace Veilward.Content.Tiles
{
	public class MothwoodTree : ModTile
	{
		public override void SetStaticDefaults()
		{
			Main.tileSolid[Type] = false;
			Main.tileBlockLight[Type] = true;
			Main.tileNoAttach[Type] = true;
			Main.tileAxe[Type] = true;
			Main.tileNoFail[Type] = true;
			// Match vanilla tree trunk flags: axe-only chopping, no tileCut (swords/pickaxes must not cut it).
			Main.tileFrameImportant[Type] = true;
			Main.tileMergeDirt[Type] = false;
			TileID.Sets.IsATreeTrunk[Type] = true;

			DustType = DustID.WoodFurniture;
			HitSound = SoundID.Dig;
			AddMapEntry(new Color(101, 74, 128), CreateMapEntryName());
		}

		public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
		{
			if (fail || effectOnly || noItem)
			{
				return;
			}

			int topY = j;
			int bottomY = j;
			int logs = 1;

			for (int y = j - 1; y > 0; y--)
			{
				Tile tile = Main.tile[i, y];
				if (!tile.HasTile || tile.TileType != Type)
				{
					break;
				}
				topY = y;
				logs++;
			}

			for (int y = j + 1; y < Main.maxTilesY; y++)
			{
				Tile tile = Main.tile[i, y];
				if (!tile.HasTile || tile.TileType != Type)
				{
					break;
				}
				bottomY = y;
				logs++;
			}

			// Chop the rest of the trunk column without spawning extra items.
			for (int y = topY; y <= bottomY; y++)
			{
				if (y == j)
				{
					continue;
				}
				WorldGen.KillTile(i, y, false, false, true);
			}

			// Clear the canopy leaves around the treetop.
			int leafType = ModContent.TileType<GossamerLeaves>();
			for (int x = i - 3; x <= i + 3; x++)
			{
				for (int y = topY - 4; y <= topY + 4; y++)
				{
					if (!WorldGen.InWorld(x, y))
					{
						continue;
					}
					Tile tile = Main.tile[x, y];
					if (tile.HasTile && tile.TileType == leafType)
					{
						WorldGen.KillTile(x, y, false, false, true);
					}
				}
			}

			if (Main.netMode != NetmodeID.MultiplayerClient && logs > 0)
			{
				Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 16, 16, ModContent.ItemType<MothwoodItem>(), logs);
			}
			noItem = true;
		}
	}
}
