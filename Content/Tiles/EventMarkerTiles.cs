using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Veilward.Content.Tiles
{
	/// <summary>
	/// Base class for permanent, indestructible, glowing world markers (9AE/9AF).
	/// Each marker is a 1x1 map-visible tile placed on solid ground, lights its surroundings,
	/// and prints a lore/interaction line when right-clicked.
	/// </summary>
	public abstract class VeilwardRelicTile : ModTile
	{
		protected abstract Color MarkerColor { get; }
		protected abstract int MarkerDust { get; }
		protected abstract float[] MarkerLight { get; }

		public override void SetStaticDefaults()
		{
			Main.tileFrameImportant[Type] = true;
			Main.tileCut[Type] = false;
			Main.tileLavaDeath[Type] = false;
			Main.tileSolid[Type] = false;
			Main.tileBlockLight[Type] = false;
			Main.tileLighted[Type] = true;

			TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
			TileObjectData.newTile.StyleHorizontal = true;
			TileObjectData.newTile.CoordinateHeights = new[] { 16 };
			TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile, 1, 0);
			TileObjectData.addTile(Type);

			AddMapEntry(MarkerColor, CreateMapEntryName());
			DustType = MarkerDust;
			HitSound = SoundID.Item4;
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
		{
			float[] light = MarkerLight;
			r = light[0];
			g = light[1];
			b = light[2];
		}

		public override bool CanKillTile(int i, int j, ref bool blockDamaged)
		{
			blockDamaged = true;
			return false;
		}

		public override bool CanExplode(int i, int j)
		{
			return false;
		}

		public override bool CanDrop(int i, int j)
		{
			return false;
		}

		public override bool RightClick(int i, int j)
		{
			if (Main.netMode == NetmodeID.Server)
			{
				return false;
			}
			string key = "Mods.Veilward.Tiles." + Name + ".Interact";
			Main.NewText(Language.GetTextValue(key), MarkerColor);
			SoundEngine.PlaySound(SoundID.Item4, new Vector2(i * 16f, j * 16f));
			for (int d = 0; d < 14; d++)
			{
				float angle = MathHelper.TwoPi * d / 14f;
				Vector2 offset = angle.ToRotationVector2() * 26f;
				Dust dust = Dust.NewDustPerfect(new Vector2(i * 16f + 8f, j * 16f + 8f) + offset, MarkerDust, offset.SafeNormalize(Vector2.Zero) * -1.4f, 110, default, 1.1f);
				dust.noGravity = true;
			}
			return true;
		}
	}

	public class SilkstormWreckTile : VeilwardRelicTile
	{
		protected override Color MarkerColor => new Color(255, 190, 238);
		protected override int MarkerDust => DustID.PinkTorch;
		protected override float[] MarkerLight => new[] { 0.72f, 0.36f, 0.62f };
	}

	public class TideRiftTile : VeilwardRelicTile
	{
		protected override Color MarkerColor => new Color(150, 210, 255);
		protected override int MarkerDust => DustID.BlueTorch;
		protected override float[] MarkerLight => new[] { 0.25f, 0.52f, 0.82f };
	}

	public class LoomEmberPillarTile : VeilwardRelicTile
	{
		protected override Color MarkerColor => new Color(255, 224, 150);
		protected override int MarkerDust => DustID.GemTopaz;
		protected override float[] MarkerLight => new[] { 0.72f, 0.52f, 0.24f };
	}

	public class GossamerShiftRelic : VeilwardRelicTile
	{
		protected override Color MarkerColor => new Color(190, 160, 255);
		protected override int MarkerDust => DustID.GemAmethyst;
		protected override float[] MarkerLight => new[] { 0.42f, 0.28f, 0.72f };
	}

	public class DepthsShiftRelic : VeilwardRelicTile
	{
		protected override Color MarkerColor => new Color(255, 150, 200);
		protected override int MarkerDust => DustID.PurpleTorch;
		protected override float[] MarkerLight => new[] { 0.68f, 0.22f, 0.42f };
	}

	public class TapestryShiftRelic : VeilwardRelicTile
	{
		protected override Color MarkerColor => new Color(150, 225, 255);
		protected override int MarkerDust => DustID.GemSapphire;
		protected override float[] MarkerLight => new[] { 0.30f, 0.55f, 0.78f };
	}

	public class MothfallRelicTile : VeilwardRelicTile
	{
		protected override Color MarkerColor => new Color(255, 224, 150);
		protected override int MarkerDust => DustID.GemTopaz;
		protected override float[] MarkerLight => new[] { 0.72f, 0.60f, 0.30f };
	}
}
