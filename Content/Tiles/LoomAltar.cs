using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Veilward.Content.Items.Placeables;
using Veilward.Systems.Progression;

namespace Veilward.Content.Tiles
{
	public class LoomAltar : ModTile
	{
		public override void SetStaticDefaults()
		{
			Main.tileFrameImportant[Type] = true;
			Main.tileLavaDeath[Type] = false;
			Main.tileSolid[Type] = false;
			Main.tileBlockLight[Type] = false;
			Main.tileLighted[Type] = true;

			TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
			TileObjectData.newTile.Width = 2;
			TileObjectData.newTile.Height = 2;
			TileObjectData.newTile.CoordinateHeights = new[] { 16, 18 };
			TileObjectData.newTile.Origin = new Point16(0, 1);
			TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.Table, TileObjectData.newTile.Width, 0);
			TileObjectData.addTile(Type);

			AddMapEntry(new Color(237, 205, 108), CreateMapEntryName());
			DustType = DustID.GemTopaz;
			HitSound = SoundID.Tink;
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
		{
			r = 0.45f;
			g = 0.38f;
			b = 0.18f;
		}

		public override IEnumerable<Item> GetItemDrops(int i, int j)
		{
			yield return new Item(ModContent.ItemType<LoomAltarItem>());
		}

		public override bool RightClick(int i, int j)
		{
			if (Main.netMode == NetmodeID.Server)
			{
				return true;
			}

			if (!NPC.downedMoonlord || !ModContent.GetInstance<VeilwardWorld>().DownedUnravelingHerald)
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Tiles.LoomAltar.LockedMessage"), new Color(237, 205, 108));
				return true;
			}

			bool foundCore = GreatLoomCore.TryFind(out int tileX, out int tileY);
			if (!foundCore && !TryFindTapestrySurface(out tileX, out tileY))
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Tiles.LoomAltar.NoTapestryMessage"), new Color(237, 205, 108));
				return true;
			}

			Player player = Main.LocalPlayer;
			int groundY = foundCore ? tileY + 2 : tileY;
			player.Teleport(new Vector2(tileX * 16f + 8f - player.width / 2f, groundY * 16f - player.height), TeleportationStyleID.TeleportationPotion);
			player.velocity = Vector2.Zero;
			Main.NewText(Language.GetTextValue("Mods.Veilward.Tiles.LoomAltar.TeleportMessage"), new Color(237, 205, 108));
			return true;
		}

		public static bool IsNear(Player player)
		{
			int centerX = (int)(player.Center.X / 16f);
			int centerY = (int)(player.Center.Y / 16f);
			int altarType = ModContent.TileType<LoomAltar>();

			for (int x = centerX - 60; x <= centerX + 60; x++)
			{
				for (int y = centerY - 45; y <= centerY + 45; y++)
				{
					if (!WorldGen.InWorld(x, y))
					{
						continue;
					}
					Tile tile = Main.tile[x, y];
					if (tile.HasTile && tile.TileType == altarType)
					{
						return true;
					}
				}
			}
			return false;
		}

		public static bool TryFindTapestrySurface(out int tileX, out int tileY)
		{
			int stoneType = ModContent.TileType<TapestryStone>();
			int maxY = Math.Min(600, Main.maxTilesY - 10);

			for (int x = 100; x < Main.maxTilesX - 100; x += 2)
			{
				for (int y = 40; y < maxY; y++)
				{
					if (!WorldGen.InWorld(x, y, 2))
					{
						continue;
					}
					Tile tile = Main.tile[x, y];
					if (tile.HasTile && tile.TileType == stoneType && !Main.tile[x, y - 1].HasTile && !Main.tile[x, y - 2].HasTile)
					{
						tileX = x;
						tileY = y;
						return true;
					}
				}
			}

			tileX = 0;
			tileY = 0;
			return false;
		}
	}
}
