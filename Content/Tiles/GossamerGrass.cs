using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Placeables;

namespace Veilward.Content.Tiles
{
	public class GossamerGrass : ModTile
	{
		public override void SetStaticDefaults()
		{
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileMergeDirt[Type] = true;
			Main.tileBrick[Type] = false;

			DustType = DustID.Grass;
			HitSound = SoundID.Dig;
			AddMapEntry(new Color(69, 150, 142), CreateMapEntryName());
		}

		public override IEnumerable<Item> GetItemDrops(int i, int j)
		{
			yield return new Item(ModContent.ItemType<GossamerGrassItem>());
		}
	}
}
