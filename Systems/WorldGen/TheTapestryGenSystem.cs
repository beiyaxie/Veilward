using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using Veilward.Configs;
using Veilward.Content.Items.Materials;
using Veilward.Content.Tiles;

namespace Veilward.Systems.WorldGeneration
{
	public class TheTapestryGenSystem : ModSystem
	{
		public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
		{
			VeilwardServerConfig config = ModContent.GetInstance<VeilwardServerConfig>();
			if (config == null || !config.GenerateTapestry)
			{
				return;
			}

			int index = tasks.FindIndex(pass => pass.Name == "Final Cleanup");
			if (index < 0)
			{
				index = tasks.Count;
			}

			tasks.Insert(index, new PassLegacy("Veilward: The Tapestry", (progress, gameConfig) => Generate(progress, config)));
		}

		private static void Generate(GenerationProgress progress, VeilwardServerConfig config)
		{
			progress.Message = Language.GetTextValue("Mods.Veilward.WorldGen.Tapestry");

			int width = 120;
			int height = 38;
			int attempts = 60;

			for (int attempt = 0; attempt < attempts; attempt++)
			{
				int side = Main.rand.NextBool() ? 1 : -1;
				int centerX = Main.spawnTileX + side * Main.rand.Next(560, 900);
				if (centerX < 220 || centerX > Main.maxTilesX - 220)
				{
					continue;
				}

				int centerY = Main.rand.Next(110, 200);
				if (centerY - height / 2 < 60 || centerY + height / 2 > Main.maxTilesY - 10)
				{
					continue;
				}

				if (!IsClearSky(centerX, centerY, width, height))
				{
					continue;
				}

				BuildIsland(centerX, centerY, width, height);

				try
				{
					progress.Set(1f);
				}
				catch
				{
				}
				return;
			}
		}

		private static bool IsClearSky(int centerX, int centerY, int width, int height)
		{
			int left = centerX - width / 2 - 8;
			int right = centerX + width / 2 + 8;
			int top = centerY - height / 2 - 8;
			int bottom = centerY + height / 2 + 8;

			for (int x = left; x <= right; x += 6)
			{
				for (int y = top; y <= bottom; y += 4)
				{
					if (!WorldGen.InWorld(x, y, 2))
					{
						return false;
					}
					Tile tile = Main.tile[x, y];
					if (tile.HasTile || tile.WallType != WallID.None || tile.LiquidAmount > 0)
					{
						return false;
					}
				}
			}

			return true;
		}

		private static void BuildIsland(int centerX, int centerY, int width, int height)
		{
			int stoneType = ModContent.TileType<TapestryStone>();
			int oreType = ModContent.TileType<StarWeftOre>();

			int left = centerX - width / 2;
			int right = centerX + width / 2;
			int top = centerY - height / 2;
			int bottom = centerY + height / 2;

			for (int x = left; x <= right; x++)
			{
				for (int y = top; y <= bottom; y++)
				{
					if (!WorldGen.InWorld(x, y, 4))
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
					tile.LiquidAmount = 0;
					tile.WallType = WallID.None;
					tile.HasTile = true;
					tile.TileType = (ushort)stoneType;
				}
			}

			// Star Weft ore clusters near the upper half of the island.
			for (int i = 0; i < 12; i++)
			{
				int cx = Main.rand.Next(left + 14, right - 14);
				int cy = Main.rand.Next(top + 8, centerY);
				for (int ox = 0; ox < 3; ox++)
				{
					for (int oy = 0; oy < 3; oy++)
					{
						if (Main.rand.NextBool(4))
						{
							continue;
						}
						int x = cx + ox;
						int y = cy + oy;
						if (WorldGen.InWorld(x, y, 2) && Main.tile[x, y].HasTile && Main.tile[x, y].TileType == stoneType)
						{
							Tile tile = Main.tile[x, y];
							tile.TileType = (ushort)oreType;
							tile.HasTile = true;
						}
					}
				}
			}

			PlaceGreatLoomCore(centerX, top, centerY, bottom, stoneType);
			PlaceOutpostChest(centerX + 26, top, centerY, stoneType);
		}

		private static void PlaceGreatLoomCore(int centerX, int top, int centerY, int bottom, int stoneType)
		{
			int coreType = ModContent.TileType<GreatLoomCore>();
			for (int y = top + 3; y < bottom; y++)
			{
				if (!WorldGen.InWorld(centerX, y, 4))
				{
					continue;
				}
				Tile floor = Main.tile[centerX, y];
				if (!floor.HasTile || floor.TileType != stoneType)
				{
					continue;
				}
				if (Main.tile[centerX, y - 1].HasTile || Main.tile[centerX, y - 2].HasTile)
				{
					continue;
				}

				int coreX = centerX - 1;
				for (int x = coreX; x <= coreX + 1; x++)
				{
					for (int cy = y - 2; cy <= y - 1; cy++)
					{
						if (WorldGen.InWorld(x, cy, 2))
						{
							Tile clearTile = Main.tile[x, cy];
							clearTile.HasTile = false;
						}
					}
				}
				WorldGen.PlaceObject(coreX, y - 1, coreType, mute: true);
				return;
			}
		}

		private static void PlaceOutpostChest(int startX, int top, int bottom, int stoneType)
		{
			for (int x = startX - 8; x <= startX + 8; x++)
			{
				for (int y = top + 4; y < bottom; y++)
				{
					if (!WorldGen.InWorld(x, y + 1, 4))
					{
						continue;
					}
					Tile floor = Main.tile[x, y];
					if (!floor.HasTile || floor.TileType != stoneType)
					{
						continue;
					}
					if (Main.tile[x, y - 1].HasTile || Main.tile[x, y - 2].HasTile || Main.tile[x + 1, y - 1].HasTile || Main.tile[x + 1, y - 2].HasTile)
					{
						continue;
					}
					if (!Main.tile[x + 1, y].HasTile || Main.tile[x + 1, y].TileType != stoneType)
					{
						continue;
					}

					int chestIndex = WorldGen.PlaceChest(x, y - 2, TileID.Containers, false, 0);
					if (chestIndex >= 0 && chestIndex < Main.maxChests && Main.chest[chestIndex] != null)
					{
						Chest chest = Main.chest[chestIndex];
						chest.item[0].SetDefaults(ModContent.ItemType<TapestryThread>());
						chest.item[0].stack = 6;
						chest.item[1].SetDefaults(ModContent.ItemType<StarWeft>());
						chest.item[1].stack = 4;
						chest.item[2].SetDefaults(ModContent.ItemType<FrayedCrystal>());
						chest.item[2].stack = 5;
						chest.item[3].SetDefaults(ItemID.GreaterHealingPotion);
						chest.item[3].stack = 3;
						return;
					}
				}
			}
		}
	}
}
