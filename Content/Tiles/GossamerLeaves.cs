using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Tiles
{
	public class GossamerLeaves : ModTile
	{
		public override void SetStaticDefaults()
		{
			Main.tileSolid[Type] = false;
			Main.tileBlockLight[Type] = true;
			Main.tileCut[Type] = true;

			DustType = DustID.GrassBlades;
			HitSound = SoundID.Grass;
			AddMapEntry(new Color(88, 178, 156), CreateMapEntryName());
		}

		public override IEnumerable<Item> GetItemDrops(int i, int j)
		{
			// Leaves are ordinary canopy foliage; occasionally yield a strand of silk so cutting them is not empty.
			if (Main.rand.NextBool(4))
			{
				yield return new Item(ModContent.ItemType<GossamerSilk>());
			}
		}
	}
}
