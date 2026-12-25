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

			// Spoolstone clusters.
			for (int i = 0; i < 28; i++)
			{
				int cx = Main.rand.Next(left + 4, right - 4);
				int cy = Main.rand.Next(top + 4, bottom - 4);
				for (int ox = 0; ox < 3; ox++)
				{
					for (int oy = 0; oy < 3; oy++)
					{
						if (Main.rand.NextBool(3))
						{
							continue;
						}
						int x = cx + ox;
						int y = cy + oy;
						if (WorldGen.InWorld(x, y) && Main.tile[x, y].HasTile && Main.tile[x, y].TileType == stoneType)
						{
							Tile tile = Main.tile[x, y];
							tile.TileType = (ushort)spoolOreType;
							tile.HasTile = true;
						}
					}
				}
			}

			// Frayed crystal clusters.
			for (int i = 0; i < 16; i++)
			{
				int cx = Main.rand.Next(left + 4, right - 4);
				int cy = Main.rand.Next(top + 4, bottom - 4);
				for (int ox = 0; ox < 2; ox++)
				{
					for (int oy = 0; oy < 3; oy++)
					{
						if (Main.rand.NextBool(4))
						{
							continue;
						}
						int x = cx + ox;
						int y = cy + oy;
						if (WorldGen.InWorld(x, y) && Main.tile[x, y].HasTile && Main.tile[x, y].TileType == stoneType)
						{
							Tile tile = Main.tile[x, y];
							tile.TileType = (ushort)crystalOreType;
							tile.HasTile = true;
						}
					}
				}
			}

			PlaceDepthsChest(left, right, top, bottom, stoneType);
		}

		private static void PlaceDepthsChest(int left, int right, int top, int bottom, int stoneType)
		{
			for (int attempt = 0; attempt < 30; attempt++)
			{
				int x = Main.rand.Next(left + 8, right - 8);
				int y = Main.rand.Next(top + 8, bottom - 8);
				if (!WorldGen.InWorld(x, y) || !WorldGen.InWorld(x + 1, y + 3))
				{
					continue;
				}

				Tile floor0 = Main.tile[x, y + 2];
				Tile floor1 = Main.tile[x + 1, y + 2];
				if (!floor0.HasTile || floor0.TileType != stoneType || !floor1.HasTile || floor1.TileType != stoneType)
				{
					continue;
				}

				if (Main.tile[x, y].HasTile || Main.tile[x + 1, y].HasTile || Main.tile[x, y + 1].HasTile || Main.tile[x + 1, y + 1].HasTile)
				{
					continue;
				}

				int chestIndex = WorldGen.PlaceChest(x, y + 1, TileID.Containers, false, 0);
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
					return;
				}
			}
		}
	}
}
