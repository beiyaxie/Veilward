using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Placeables;

namespace Veilward.Content.Tiles
{
	public class TapestryStone : ModTile
	{
		public override void SetStaticDefaults()
		{
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileMergeDirt[Type] = true;

			DustType = DustID.Stone;
			HitSound = SoundID.Tink;
			AddMapEntry(new Color(98, 82, 132), CreateMapEntryName());
		}

		public override IEnumerable<Item> GetItemDrops(int i, int j)
		{
			yield return new Item(ModContent.ItemType<TapestryStoneItem>());
		}

		private static bool IsSupportingLandmark(int i, int j)
		{
			if (j <= 0 || !Main.tile[i, j - 1].HasTile)
			{
				return false;
			}
			int above = Main.tile[i, j - 1].TileType;
			return above == ModContent.TileType<GreatLoomCore>() || above == ModContent.TileType<GreatLoomPillar>();
		}

		public override bool CanKillTile(int i, int j, ref bool blockDamaged)
		{
			return !IsSupportingLandmark(i, j);
		}

		public override bool CanExplode(int i, int j)
		{
			return !IsSupportingLandmark(i, j);
		}
	}
}
