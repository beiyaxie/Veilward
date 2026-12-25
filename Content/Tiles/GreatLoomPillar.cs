using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Veilward.Content.Tiles
{
	public class GreatLoomPillar : ModTile
	{
		public override void SetStaticDefaults()
		{
			Main.tileFrameImportant[Type] = true;
			Main.tileLavaDeath[Type] = false;
			Main.tileSolid[Type] = false;
			Main.tileBlockLight[Type] = false;
			Main.tileLighted[Type] = true;
			MinPick = 9999;

			TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
			TileObjectData.newTile.Width = 2;
			TileObjectData.newTile.Height = 2;
			TileObjectData.newTile.CoordinateHeights = new[] { 16, 18 };
			TileObjectData.newTile.Origin = new Point16(0, 1);
			// No anchor requirement: even if the floor below is removed, the landmark must not self-destruct via CheckModTile.
			TileObjectData.newTile.AnchorBottom = default;
			TileObjectData.addTile(Type);

			AddMapEntry(new Color(98, 150, 156), CreateMapEntryName());
			DustType = DustID.GemSapphire;
			HitSound = SoundID.Tink;
		}

		public override bool CanKillTile(int i, int j, ref bool blockDamaged)
		{
			// Arena gateway pillars are landmarks; prevent accidental removal.
			return false;
		}

		public override bool CanExplode(int i, int j)
		{
			return false;
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
		{
			r = 0.24f;
			g = 0.36f;
			b = 0.40f;
		}
	}
}
