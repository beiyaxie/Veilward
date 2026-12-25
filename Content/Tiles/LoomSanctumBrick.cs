using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Placeables;

namespace Veilward.Content.Tiles
{
	public class LoomSanctumBrick : ModTile
	{
		public override void SetStaticDefaults()
		{
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileMergeDirt[Type] = false;

			DustType = DustID.Stone;
			HitSound = SoundID.Tink;
			AddMapEntry(new Color(74, 74, 118), CreateMapEntryName());
		}

		public override IEnumerable<Item> GetItemDrops(int i, int j)
		{
			yield return new Item(ModContent.ItemType<LoomSanctumBrickItem>());
		}
	}
}
