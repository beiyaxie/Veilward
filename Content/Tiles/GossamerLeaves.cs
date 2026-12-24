using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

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
	}
}
