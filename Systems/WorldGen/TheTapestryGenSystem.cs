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
			int attempts = 200;

			for (int attempt = 0; attempt < attempts; attempt++)
			{
				int side = Main.rand.NextBool() ? 1 : -1;
				int centerX = Main.spawnTileX + side * Main.rand.Next(560, 900);
				if (centerX < 220 || centerX > Main.maxTilesX - 220)
				{
					continue;
				}

				int centerY = Main.rand.Next(100, 210);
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

			// Guaranteed fallback: place the island at a high sky position near spawn.
			int fallbackSide = Main.spawnTileX < Main.maxTilesX / 2 ? 1 : -1;
			int fallbackX = Math.Clamp(Main.spawnTileX + fallbackSide * 760, 240, Main.maxTilesX - 240);
			int fallbackY = 120;
			if (fallbackY - height / 2 >= 60 && fallbackY + height / 2 < Main.maxTilesY - 10)
			{
				BuildIsland(fallbackX, fallbackY, width, height);
			}
		}

		private static bool IsClearSky(int centerX, int centerY, int width, int height)
		{
			int left = centerX - width / 2 - 8;
			int right = centerX + width / 2 + 8;
			int top = centerY - height / 2 - 8;
			int bottom = centerY + height / 2 + 8;

			for (int x = left; x <= right; x += 2)
			{
				for (int y = top; y <= bottom; y += 2)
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
			for (int i = 0; i < 24; i++)
			{
				int cx = Main.rand.Next(left + 12, right - 12);
				int cy = Main.rand.Next(top + 4, centerY + 4);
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

			PlaceStarWeftOutcrops(centerX, top, centerY, stoneType, oreType);
			BuildArena(centerX, top, centerY, bottom, stoneType);
			PlaceOutpostChest(centerX + 36, top, centerY, stoneType);
			DecorateIsland(centerX, top, centerY, bottom, stoneType);
		}

		private static void PlaceStarWeftOutcrops(int centerX, int top, int centerY, int stoneType, int oreType)
		{
			int[] offsets = { -54, -47, -40, -33, -28, 47, 53 };
			for (int i = 0; i < offsets.Length; i++)
			{
				int x = centerX + offsets[i];
				int surfaceY = -1;
				for (int y = top - 2; y <= centerY; y++)
				{
					if (!WorldGen.InWorld(x, y, 2))
					{
						continue;
					}
					Tile tile = Main.tile[x, y];
					if (tile.HasTile && tile.TileType == stoneType)
					{
						surfaceY = y;
						break;
					}
				}
				if (surfaceY < 0)
				{
					continue;
				}

				for (int ox = -1; ox <= 1; ox++)
				{
					for (int oy = 0; oy <= 2; oy++)
					{
						int tx = x + ox;
						int ty = surfaceY + oy;
						if (!WorldGen.InWorld(tx, ty, 2))
						{
							continue;
						}
						Tile tile = Main.tile[tx, ty];
						if (tile.HasTile && tile.TileType == stoneType)
						{
							tile.TileType = (ushort)oreType;
							tile.HasTile = true;
						}
					}
				}
			}
		}

		private static void BuildArena(int centerX, int top, int centerY, int bottom, int stoneType)
		{
			int arenaY = top + 5;
			int halfWidth = 26;

			for (int x = centerX - halfWidth; x <= centerX + halfWidth; x++)
			{
				for (int y = top - 2; y < arenaY; y++)
				{
					if (!WorldGen.InWorld(x, y, 2))
					{
						continue;
					}
					Tile clear = Main.tile[x, y];
					clear.HasTile = false;
					clear.LiquidAmount = 0;
					clear.WallType = WallID.None;
				}

				for (int y = arenaY; y <= arenaY + 1; y++)
				{
					if (!WorldGen.InWorld(x, y, 2))
					{
						continue;
					}
					Tile floor = Main.tile[x, y];
					floor.HasTile = true;
					floor.TileType = (ushort)stoneType;
					floor.WallType = WallID.None;
					floor.LiquidAmount = 0;
				}
			}

			int coreType = ModContent.TileType<GreatLoomCore>();
			int pillarType = ModContent.TileType<GreatLoomPillar>();

			PlaceArenaObject(centerX - 1, arenaY, coreType);
			PlaceArenaObject(centerX - 25, arenaY, pillarType);
			PlaceArenaObject(centerX + 23, arenaY, pillarType);
		}

		private static void PlaceArenaObject(int leftX, int floorY, int type)
		{
			for (int x = leftX; x <= leftX + 1; x++)
			{
				for (int y = floorY - 2; y <= floorY - 1; y++)
				{
					if (WorldGen.InWorld(x, y, 2))
					{
						Tile clearTile = Main.tile[x, y];
						clearTile.HasTile = false;
					}
				}
			}

			WorldGen.PlaceObject(leftX, floorY - 1, type, mute: true);
		}

		private static void DecorateIsland(int centerX, int top, int centerY, int bottom, int stoneType)
		{
			int bloomType = ModContent.TileType<TapestryBloom>();
			int nodeType = ModContent.TileType<MothlightNode>();
			int woodType = ModContent.TileType<MothwoodTree>();
			int leafType = ModContent.TileType<GossamerLeaves>();

			int[] treeOffsets = { -50, -39, 48 };
			for (int i = 0; i < treeOffsets.Length; i++)
			{
				int x = centerX + treeOffsets[i];
				int surfaceY = FindIslandSurface(x, top, bottom, stoneType);
				if (surfaceY < 0)
				{
					continue;
				}
				PlaceTapestryTree(x, surfaceY, woodType, leafType, 7 + (i % 2));
			}

			int left = centerX - 56;
			int right = centerX + 56;

			int placedFlowers = 0;
			for (int attempt = 0; attempt < 220 && placedFlowers < 36; attempt++)
			{
				int x = Main.rand.Next(left, right + 1);
				if (Math.Abs(x - centerX) <= 30)
				{
					continue;
				}
				int surfaceY = FindIslandSurface(x, top, bottom, stoneType);
				if (surfaceY < 0 || Main.tile[x, surfaceY - 1].HasTile)
				{
					continue;
				}
				if (WorldGen.PlaceObject(x, surfaceY - 1, bloomType, mute: true))
				{
					placedFlowers++;
				}
			}

			int placedNodes = 0;
			for (int attempt = 0; attempt < 90 && placedNodes < 10; attempt++)
			{
				int x = Main.rand.Next(left, right + 1);
				if (Math.Abs(x - centerX) <= 29)
				{
					continue;
				}
				int surfaceY = FindIslandSurface(x, top, bottom, stoneType);
				if (surfaceY < 0 || Main.tile[x, surfaceY - 1].HasTile)
				{
					continue;
				}
				if (WorldGen.PlaceObject(x, surfaceY - 1, nodeType, mute: true))
				{
					placedNodes++;
				}
			}
		}

		private static int FindIslandSurface(int x, int top, int bottom, int stoneType)
		{
			int oreType = ModContent.TileType<StarWeftOre>();
			for (int y = Math.Max(1, top - 2); y <= bottom; y++)
			{
				if (!WorldGen.InWorld(x, y, 2))
				{
					continue;
				}
				Tile tile = Main.tile[x, y];
				if (tile.HasTile && (tile.TileType == stoneType || tile.TileType == oreType))
				{
					return y;
				}
			}
			return -1;
		}

		private static void PlaceTapestryTree(int x, int groundY, int woodType, int leafType, int height)
		{
			int topY = groundY - height;
			for (int y = topY - 3; y < groundY; y++)
			{
				if (!WorldGen.InWorld(x, y, 2))
				{
					return;
				}
				if (Main.tile[x, y].HasTile)
				{
					return;
				}
			}

			for (int y = groundY - 1; y >= topY; y--)
			{
				if (WorldGen.InWorld(x, y))
				{
					WorldGen.PlaceTile(x, y, woodType, mute: true, forced: true);
					Tile placed = Main.tile[x, y];
					if (placed.HasTile && placed.TileType == woodType)
					{
						placed.TileFrameX = 0;
						placed.TileFrameY = 0;
					}
				}
			}

			for (int dx = -2; dx <= 2; dx++)
			{
				for (int dy = -2; dy <= 1; dy++)
				{
					int lx = x + dx;
					int ly = topY + dy - 1;
					if (!WorldGen.InWorld(lx, ly))
					{
						continue;
					}
					if (Math.Abs(dx) == 2 && (dy == -2 || dy == 1))
					{
						continue;
					}
					Tile leafTile = Main.tile[lx, ly];
					if (leafTile.HasTile)
					{
						continue;
					}
					leafTile.HasTile = true;
					leafTile.TileType = (ushort)leafType;
				}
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

					if (TryPlaceOutpostChest(x, y, stoneType))
					{
						return;
					}
				}
			}

			// Guaranteed fallback: flatten two columns around startX so the chest always spawns.
			int fallbackX = startX;
			int fallbackY = FindIslandSurface(fallbackX, top, bottom, stoneType);
			if (fallbackY < 0 || !WorldGen.InWorld(fallbackX, fallbackY, 4) || !WorldGen.InWorld(fallbackX + 1, fallbackY, 4))
			{
				return;
			}
			for (int x = fallbackX; x <= fallbackX + 1; x++)
			{
				for (int y = fallbackY - 4; y <= fallbackY - 1; y++)
				{
					if (WorldGen.InWorld(x, y))
					{
						Tile clear = Main.tile[x, y];
						clear.HasTile = false;
						clear.LiquidAmount = 0;
					}
				}
				Tile floor = Main.tile[x, fallbackY];
				floor.HasTile = true;
				floor.TileType = (ushort)stoneType;
				floor.LiquidAmount = 0;
				if (WorldGen.InWorld(x, fallbackY + 1))
				{
					Tile support = Main.tile[x, fallbackY + 1];
					support.HasTile = true;
					support.TileType = (ushort)stoneType;
					support.LiquidAmount = 0;
				}
				WorldGen.TileFrame(x, fallbackY);
			}
			TryPlaceOutpostChest(fallbackX, fallbackY, stoneType);
		}

		private static bool TryPlaceOutpostChest(int x, int y, int stoneType)
		{
			int chestIndex = WorldGen.PlaceChest(x, y - 1, TileID.Containers, false, 0);
			if (chestIndex < 0 || chestIndex >= Main.maxChests || Main.chest[chestIndex] == null)
			{
				return false;
			}
			Chest chest = Main.chest[chestIndex];
			chest.item[0].SetDefaults(ModContent.ItemType<TapestryThread>());
			chest.item[0].stack = 6;
			chest.item[1].SetDefaults(ModContent.ItemType<StarWeft>());
			chest.item[1].stack = 4;
			chest.item[2].SetDefaults(ModContent.ItemType<FrayedCrystal>());
			chest.item[2].stack = 5;
			chest.item[3].SetDefaults(ItemID.GreaterHealingPotion);
			chest.item[3].stack = 3;
			return true;
		}
	}
}
