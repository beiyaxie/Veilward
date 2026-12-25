using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using Veilward.Configs;
using Veilward.Content.Items.Materials;
using Veilward.Content.Items.Placeables;
using Veilward.Content.Tiles;

namespace Veilward.Systems.WorldGeneration
{
	public class UnwovenDepthsGenSystem : ModSystem
	{
		public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
		{
			VeilwardServerConfig config = ModContent.GetInstance<VeilwardServerConfig>();
			if (config == null || !config.GenerateUnwovenDepths)
			{
				return;
			}

			int index = tasks.FindIndex(pass => pass.Name == "Final Cleanup");
			if (index < 0)
			{
				index = tasks.Count;
			}

			tasks.Insert(index, new PassLegacy("Veilward: Unwoven Depths", (progress, gameConfig) => Generate(progress, config)));
		}

		private static void Generate(GenerationProgress progress, VeilwardServerConfig config)
		{
			progress.Message = Language.GetTextValue("Mods.Veilward.WorldGen.UnwovenDepths");

			int patches = Math.Clamp(config.UnwovenDepthsPatchCount, 1, 3);
			int generated = 0;

			for (int attempt = 0; attempt < patches * 20 && generated < patches; attempt++)
			{
				int centerX = Main.rand.Next(220, Main.maxTilesX - 220);
				if (Math.Abs(centerX - Main.spawnTileX) < 180)
				{
					centerX += centerX > Main.spawnTileX ? 200 : -200;
				}
				if (centerX < 200 || centerX > Main.maxTilesX - 200)
				{
					continue;
				}

				int minY = (int)(Main.maxTilesY * 0.45);
				int maxY = (int)(Main.maxTilesY * 0.75);
				int centerY = Main.rand.Next(minY, maxY);
				int width = Main.rand.Next(80, 121);
				int height = Main.rand.Next(35, 61);

				if (centerY - height / 2 < 80 || centerY + height / 2 > Main.maxTilesY - 220)
				{
					continue;
				}

				if (!IsSafeArea(centerX, centerY, width, height))
				{
					continue;
				}

				BuildPatch(centerX, centerY, width, height);
				generated++;

				try
				{
					progress.Set((float)generated / patches);
				}
				catch
				{
				}
			}

			// Guarantee at least one Unwoven Depths patch even if random attempts were blocked.
			if (generated == 0)
			{
				int fallbackX = Main.spawnTileX < Main.maxTilesX / 2 ? Main.maxTilesX / 3 : Main.maxTilesX * 2 / 3;
				int fallbackY = (int)(Main.maxTilesY * 0.55);
				if (fallbackX >= 240 && fallbackX <= Main.maxTilesX - 240 && fallbackY >= 120 && fallbackY <= Main.maxTilesY - 220)
				{
					BuildPatch(fallbackX, fallbackY, 100, 45);
				}
			}
		}

		private static bool IsSafeArea(int centerX, int centerY, int width, int height)
		{
			int left = centerX - width / 2;
			int right = centerX + width / 2;
			int top = centerY - height / 2;
			int bottom = centerY + height / 2;
			int stepX = Math.Max(1, width / 16);
			int stepY = Math.Max(1, height / 10);

			for (int x = left; x <= right; x += stepX)
			{
				for (int y = top; y <= bottom; y += stepY)
				{
					if (!WorldGen.InWorld(x, y))
					{
						return false;
					}
					Tile tile = Main.tile[x, y];
					if (tile.WallType == WallID.LihzahrdBrick || tile.WallType == WallID.BlueDungeon || tile.WallType == WallID.GreenDungeon || tile.WallType == WallID.PinkDungeon)
					{
						return false;
					}
					if (tile.HasTile && (tile.TileType == TileID.LihzahrdBrick || tile.TileType == TileID.BlueDungeonBrick || tile.TileType == TileID.GreenDungeonBrick || tile.TileType == TileID.PinkDungeonBrick))
					{
						return false;
					}
				}
			}

			return true;
		}

		private static void BuildPatch(int centerX, int centerY, int width, int height)
		{
			int stoneType = ModContent.TileType<UnwovenStone>();
			int spoolOreType = ModContent.TileType<SpoolstoneOre>();
			int crystalOreType = ModContent.TileType<FrayedCrystalOre>();

			int left = centerX - width / 2;
			int right = centerX + width / 2;
			int top = centerY - height / 2;
			int bottom = centerY + height / 2;

			for (int x = left; x <= right; x++)
			{
				for (int y = top; y <= bottom; y++)
				{
					if (!WorldGen.InWorld(x, y))
					{
						continue;
					}

					float dx = (x - centerX) / (width * 0.5f);
					float dy = (y - centerY) / (height * 0.5f);
					if (dx * dx + dy * dy > 1f)
					{
						continue;
					}

					Tile tile = Main.tile[x, y];
					if (!tile.HasTile)
					{
						continue;
					}

					int type = tile.TileType;
					if (type == TileID.Stone || type == TileID.Dirt || type == TileID.Mud || type == TileID.SnowBlock ||
						type == TileID.IceBlock || type == TileID.ClayBlock || type == TileID.Silt || type == TileID.Slush)
					{
						tile.TileType = (ushort)stoneType;
						tile.HasTile = true;
					}
				}
			}

			// Guaranteed open chamber: provides an accessible teleport/chest room and exposes both ore types.
			const int chamberHalfWidth = 13;
			const int chamberHalfHeight = 4;
			int chamberCenterY = centerY + 1;
			int chamberFloorY = chamberCenterY + chamberHalfHeight + 1;
			CarveChamber(centerX, chamberCenterY, chamberHalfWidth, chamberHalfHeight, stoneType);

			// Spoolstone clusters sampled inside the converted ellipse.
			for (int i = 0; i < 40; i++)
			{
				RandomPointInEllipse(centerX, centerY, width, height, 0.82, out int cx, out int cy);
				cx = Math.Clamp(cx, left + 2, right - 4);
				cy = Math.Clamp(cy, top + 2, bottom - 4);
				PlaceOreCluster(cx, cy, 3, 3, 3, stoneType, spoolOreType);
			}

			// Frayed crystal clusters sampled inside the converted ellipse.
			for (int i = 0; i < 26; i++)
			{
				RandomPointInEllipse(centerX, centerY, width, height, 0.82, out int cx, out int cy);
				cx = Math.Clamp(cx, left + 2, right - 3);
				cy = Math.Clamp(cy, top + 2, bottom - 4);
				PlaceOreCluster(cx, cy, 2, 3, 4, stoneType, crystalOreType);
			}

			PlaceVisibleOreOutcrops(centerX, chamberFloorY, spoolOreType, crystalOreType);
			PlaceDepthsChest(centerX - 1, chamberFloorY);
		}

		private static void RandomPointInEllipse(int centerX, int centerY, int width, int height, double maxRadius, out int x, out int y)
		{
			double angle = Main.rand.NextDouble() * Math.PI * 2.0;
			double radius = Math.Sqrt(Main.rand.NextDouble()) * maxRadius;
			x = centerX + (int)Math.Round(Math.Cos(angle) * radius * width * 0.5);
			y = centerY + (int)Math.Round(Math.Sin(angle) * radius * height * 0.5);
		}

		private static void PlaceOreCluster(int cx, int cy, int sizeX, int sizeY, int skipDenominator, int stoneType, int oreType)
		{
			for (int ox = 0; ox < sizeX; ox++)
			{
				for (int oy = 0; oy < sizeY; oy++)
				{
					if (Main.rand.NextBool(skipDenominator))
					{
						continue;
					}
					int x = cx + ox;
					int y = cy + oy;
					if (!WorldGen.InWorld(x, y))
					{
						continue;
					}
					Tile tile = Main.tile[x, y];
					if (tile.HasTile && tile.TileType == stoneType)
					{
						tile.TileType = (ushort)oreType;
						tile.HasTile = true;
					}
				}
			}
		}

		private static void CarveChamber(int centerX, int centerY, int halfWidth, int halfHeight, int stoneType)
		{
			for (int dx = -halfWidth; dx <= halfWidth; dx++)
			{
				int taper = Math.Max(0, Math.Abs(dx) - (halfWidth - 3));
				int localHalfHeight = Math.Max(1, halfHeight - taper);
				int x = centerX + dx;
				if (x < 4 || x >= Main.maxTilesX - 4)
				{
					continue;
				}
				int ceilY = centerY - localHalfHeight - 1;
				int floorY = centerY + localHalfHeight + 1;
				for (int y = ceilY; y <= floorY + 1; y++)
				{
					if (!WorldGen.InWorld(x, y))
					{
						continue;
					}
					Tile tile = Main.tile[x, y];
					if (y > ceilY && y < floorY)
					{
						tile.HasTile = false;
						tile.LiquidAmount = 0;
					}
					else
					{
						tile.HasTile = true;
						tile.TileType = (ushort)stoneType;
						tile.LiquidAmount = 0;
					}
				}
			}
		}

		private static void PlaceVisibleOreOutcrops(int centerX, int floorY, int spoolOreType, int crystalOreType)
		{
			for (int ox = -9; ox <= -7; ox++)
			{
				SetOreTile(centerX + ox, floorY, spoolOreType);
				SetOreTile(centerX + ox, floorY + 1, spoolOreType);
			}
			for (int ox = 5; ox <= 7; ox++)
			{
				SetOreTile(centerX + ox, floorY, crystalOreType);
				SetOreTile(centerX + ox, floorY + 1, crystalOreType);
			}
		}

		private static void SetOreTile(int x, int y, int oreType)
		{
			if (!WorldGen.InWorld(x, y))
			{
				return;
			}
			Tile tile = Main.tile[x, y];
			tile.HasTile = true;
			tile.TileType = (ushort)oreType;
			tile.LiquidAmount = 0;
		}

		private static void PlaceDepthsChest(int chestX, int floorY)
		{
			int chestBottomY = floorY - 1;
			if (!WorldGen.InWorld(chestX, chestBottomY, 2) || !WorldGen.InWorld(chestX + 1, floorY, 2))
			{
				return;
			}

			int stoneType = ModContent.TileType<UnwovenStone>();
			for (int x = chestX; x <= chestX + 1; x++)
			{
				for (int y = chestBottomY - 1; y <= chestBottomY; y++)
				{
					Tile clear = Main.tile[x, y];
					clear.HasTile = false;
					clear.LiquidAmount = 0;
				}
				Tile support = Main.tile[x, floorY];
				support.HasTile = true;
				support.TileType = (ushort)stoneType;
				support.LiquidAmount = 0;
			}

			int chestIndex = WorldGen.PlaceChest(chestX, chestBottomY, TileID.Containers, false, 0);
			if (chestIndex >= 0 && chestIndex < Main.maxChests && Main.chest[chestIndex] != null)
			{
				Chest chest = Main.chest[chestIndex];
				chest.item[0].SetDefaults(ModContent.ItemType<Spoolstone>());
				chest.item[0].stack = 5;
				chest.item[1].SetDefaults(ModContent.ItemType<FrayedCrystal>());
				chest.item[1].stack = 3;
				chest.item[2].SetDefaults(ModContent.ItemType<FrayedSilk>());
				chest.item[2].stack = 2;
				chest.item[3].SetDefaults(ItemID.Torch);
				chest.item[3].stack = 8;
			}
		}
	}
}
