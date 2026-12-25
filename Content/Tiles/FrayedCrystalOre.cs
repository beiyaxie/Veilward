using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Tiles
{
	public class FrayedCrystalOre : ModTile
	{
		public override void SetStaticDefaults()
		{
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileOreFinderPriority[Type] = 420;
			Main.tileSpelunker[Type] = true;
			TileID.Sets.Ore[Type] = true;

			DustType = DustID.PurpleTorch;
			HitSound = SoundID.Tink;
			AddMapEntry(new Color(190, 130, 190), CreateMapEntryName());
		}

		public override IEnumerable<Item> GetItemDrops(int i, int j)
		{
			yield return new Item(ModContent.ItemType<FrayedCrystal>());
		}
	}
}
