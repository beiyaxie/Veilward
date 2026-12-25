using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Tiles
{
	public class GossamerCocoon : ModTile
	{
		public override void SetStaticDefaults()
		{
			Main.tileFrameImportant[Type] = true;
			Main.tileCut[Type] = true;
			Main.tileLavaDeath[Type] = false;
			Main.tileSolid[Type] = false;
			Main.tileBlockLight[Type] = false;

			TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
			TileObjectData.newTile.StyleHorizontal = true;
			TileObjectData.newTile.CoordinateHeights = new[] { 16 };
			TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile, 1, 0);
			TileObjectData.addTile(Type);

			AddMapEntry(new Color(214, 200, 244), CreateMapEntryName());
			DustType = DustID.Silk;
			HitSound = SoundID.Grass;
		}

		public override IEnumerable<Item> GetItemDrops(int i, int j)
		{
			Item silk = new Item(ModContent.ItemType<GossamerSilk>())
			{
				stack = Main.rand.Next(1, 3)
			};
			yield return silk;
		}
	}
}
