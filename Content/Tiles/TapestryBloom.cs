using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Tiles
{
	public class TapestryBloom : ModTile
	{
		public override void SetStaticDefaults()
		{
			Main.tileFrameImportant[Type] = true;
			Main.tileCut[Type] = true;
			Main.tileLavaDeath[Type] = false;
			Main.tileSolid[Type] = false;
			Main.tileBlockLight[Type] = false;
			Main.tileLighted[Type] = true;

			TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
			TileObjectData.newTile.StyleHorizontal = true;
			TileObjectData.newTile.CoordinateHeights = new[] { 16 };
			TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile, 1, 0);
			TileObjectData.addTile(Type);

			AddMapEntry(new Color(150, 190, 230), CreateMapEntryName());
			DustType = DustID.GemSapphire;
			HitSound = SoundID.Grass;
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
		{
			r = 0.28f;
			g = 0.36f;
			b = 0.50f;
		}

		public override IEnumerable<Item> GetItemDrops(int i, int j)
		{
			Item thread = new Item(ModContent.ItemType<TapestryThread>())
			{
				stack = Main.rand.Next(1, 3)
			};
			yield return thread;
		}
	}
}
