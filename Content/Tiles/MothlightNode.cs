using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Tiles
{
	public class MothlightNode : ModTile
	{
		public override void SetStaticDefaults()
		{
			Main.tileSolid[Type] = false;
			Main.tileBlockLight[Type] = false;
			Main.tileFrameImportant[Type] = true;
			Main.tileLavaDeath[Type] = false;
			Main.tileLighted[Type] = true;

			TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
			TileObjectData.newTile.StyleHorizontal = true;
			TileObjectData.newTile.CoordinateHeights = new[] { 16 };
			TileObjectData.addTile(Type);

			DustType = DustID.GemTopaz;
			HitSound = SoundID.Item4;
			AddMapEntry(new Color(237, 205, 108), CreateMapEntryName());
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
		{
			r = 0.45f;
			g = 0.35f;
			b = 0.16f;
		}

		public override IEnumerable<Item> GetItemDrops(int i, int j)
		{
			Item amber = new Item(ModContent.ItemType<MothAmber>())
			{
				stack = Main.rand.Next(1, 3)
			};
			yield return amber;
		}
	}
}
