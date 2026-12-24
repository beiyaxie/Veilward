using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Tiles
{
	public class Mothwood : ModTile
	{
		public override void SetStaticDefaults()
		{
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;
			Main.tileMergeDirt[Type] = false;

			DustType = DustID.WoodFurniture;
			HitSound = SoundID.Dig;
			AddMapEntry(new Color(101, 74, 128), CreateMapEntryName());
		}
	}
}
