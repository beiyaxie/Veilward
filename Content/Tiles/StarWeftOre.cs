using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Tiles
{
	public class StarWeftOre : ModTile
	{
		public override void SetStaticDefaults()
		{
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileOreFinderPriority[Type] = 510;
			Main.tileSpelunker[Type] = true;
			TileID.Sets.Ore[Type] = true;

			DustType = DustID.GemSapphire;
			HitSound = SoundID.Tink;
			AddMapEntry(new Color(122, 152, 214), CreateMapEntryName());
		}

		public override IEnumerable<Item> GetItemDrops(int i, int j)
		{
			yield return new Item(ModContent.ItemType<StarWeft>());
		}
	}
}
