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
	}
}
