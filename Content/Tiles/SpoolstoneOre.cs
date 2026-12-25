using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Tiles
{
	public class SpoolstoneOre : ModTile
	{
		public override void SetStaticDefaults()
		{
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileOreFinderPriority[Type] = 410;
			Main.tileSpelunker[Type] = true;
			TileID.Sets.Ore[Type] = true;
			Main.tileLighted[Type] = true;

			DustType = DustID.Stone;
			HitSound = SoundID.Tink;
			AddMapEntry(new Color(108, 118, 158), CreateMapEntryName());
		}

		public override IEnumerable<Item> GetItemDrops(int i, int j)
		{
			yield return new Item(ModContent.ItemType<Spoolstone>());
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
		{
			r = 0.06f;
			g = 0.10f;
			b = 0.16f;
		}
	}
}
