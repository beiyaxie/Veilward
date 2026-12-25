using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.IO;
using Terraria.GameContent.Generation;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using Veilward.Configs;
using Veilward.Content.Items.Materials;
using Veilward.Content.Tiles;

namespace Veilward.Systems.WorldGeneration
{
	public class GossamerReachGenSystem : ModSystem
	{
		public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
		{
			VeilwardServerConfig config = ModContent.GetInstance<VeilwardServerConfig>();
			if (config == null || !config.GenerateGossamerReach)
			{
				return;
			}

			int index = tasks.FindIndex(pass => pass.Name == "Final Cleanup");
			if (index < 0)
			{
				index = tasks.Count;
			}

			tasks.Insert(index, new PassLegacy("Veilward: Gossamer Reach", (progress, gameConfig) => Generate(progress, config)));
		}

		private static void Generate(GenerationProgress progress, VeilwardServerConfig config)
		{
			progress.Message = Language.GetTextValue("Mods.Veilward.WorldGen.GossamerReach");

			int targetPatches = Math.Clamp(config.GossamerReachPatchCount, 1, 2);
			int generated = 0;

			for (int attempt = 0; attempt < targetPatches * 30 && generated < targetPatches; attempt++)
			{
				int side = Main.rand.NextBool() ? 1 : -1;
				int minDistance = generated == 0 ? 120 : 460;
				int maxDistance = generated == 0 ? 350 : 900;
				int centerX = Main.spawnTileX + side * Main.rand.Next(minDistance, maxDistance + 1);

				if (centerX < 150 || centerX > Main.maxTilesX - 150)
				{
					continue;
				}

				int width = Main.rand.Next(60, 101);
				int half = width / 2;
				int surfaceY = FindSurfaceY(centerX, 80, (int)(Main.maxTilesY * 0.4));

				if (surfaceY < 80 || !IsSuitableSurface(centerX, surfaceY, half))
				{
					continue;
				}

				BuildPatch(centerX, surfaceY, width, Main.rand.Next(20, 36));
				generated++;

				try
				{
					progress.Set((float)generated / targetPatches);
				}
				catch
				{
				}
			}
		}

		private static int FindSurfaceY(int x, int startY, int maxY)
		{
			for (int y = startY; y < maxY; y++)
			{
				if (!WorldGen.InWorld(x, y))
				{
					continue;
				}

				Tile tile = Main.tile[x, y];
				if (!tile.HasTile)
				{
					continue;
				}

				int type = tile.TileType;
				if (!Main.tileSolid[type] || Main.tileSolidTop[type])
				{
					continue;
				}

				if (type == TileID.Trees || type == TileID.Plants || type == TileID.Plants2 ||
					type == TileID.Vines || type == TileID.Saplings || type == TileID.Cobweb ||
					type == TileID.LeafBlock || type == TileID.JunglePlants || type == TileID.JunglePlants2)
				{
					continue;
				}

				// Return the first solid ground tile. Surface plants/trees above it
				// are cleared later by BuildPatch and must not invalidate the surface.
				return y;
			}

			return -1;
		}

		private static bool IsOpenAir(int x, int startY, int height)
		{
			for (int y = startY; y < startY + height; y++)
			{
				if (!WorldGen.InWorld(x, y))
				{
					return false;
				}
				Tile tile = Main.tile[x, y];
				if (tile.HasTile || tile.LiquidAmount > 0)
				{
					return false;
				}
			}
			return true;
		}

		private static bool IsSuitableSurface(int centerX, int centerY, int halfWidth)
		{
			for (int offset = -halfWidth; offset <= halfWidth; offset += 6)
			{
				int x = centerX + offset;
				if (x < 150 || x > Main.maxTilesX - 150)
				{
					return false;
				}

				int y = FindSurfaceY(x, 80, (int)(Main.maxTilesY * 0.4));
				if (y < 0 || Math.Abs(y - centerY) > 20)
				{
					return false;
				}

				Tile tile = Main.tile[x, y];
				int type = tile.TileType;
				if (type == TileID.Sand || type == TileID.Ebonsand || type == TileID.Crimsand || type == TileID.SnowBlock ||
					type == TileID.IceBlock || type == TileID.Mud || type == TileID.JungleGrass || type == TileID.ClayBlock ||
					type == TileID.Granite || type == TileID.Marble || type == TileID.BlueDungeonBrick ||
					type == TileID.GreenDungeonBrick || type == TileID.PinkDungeonBrick)
				{
					return false;
				}

				if (!IsNaturalDirtOrGrass(type))
				{
					return false;
				}

				Tile above = Main.tile[x, y - 1];
				if (above.HasTile && above.TileType == TileID.Cobweb)
				{
					return false;
				}

				for (int checkY = y - 6; checkY < y; checkY++)
				{
					int checkType = Main.tile[x, checkY].TileType;
					if (Main.tile[x, checkY].HasTile && (checkType == TileID.BlueDungeonBrick || checkType == TileID.GreenDungeonBrick || checkType == TileID.PinkDungeonBrick))
					{
						return false;
					}
				}
			}

			return true;
		}

		private static void BuildPatch(int centerX, int centerY, int width, int depth)
		{
			int half = width / 2;
			int grassType = ModContent.TileType<GossamerGrass>();
			int woodType = ModContent.TileType<Mothwood>();
			int leafType = ModContent.TileType<GossamerLeaves>();
			int nodeType = ModContent.TileType<MothlightNode>();

			int[] surfaceHeights = new int[width];
			for (int i = 0; i < width; i++)
			{
				int x = centerX - half + i;
				int y = FindSurfaceY(x, Math.Max(70, centerY - 26), Math.Min(Main.maxTilesY - 120, centerY + 26));
				if (y < 0)
				{
					y = centerY;
				}
				surfaceHeights[i] = y;

				for (int clearY = y - 14; clearY < y; clearY++)
				{
					if (WorldGen.InWorld(x, clearY))
					{
						Tile clearTile = Main.tile[x, clearY];
						if (clearTile.HasTile)
						{
							clearTile.HasTile = false;
						}
					}
				}

				if (WorldGen.InWorld(x, y))
				{
					Tile target = Main.tile[x, y];
					if (target.HasTile && IsNaturalDirtOrGrass(target.TileType))
					{
						target.TileType = (ushort)grassType;
						target.HasTile = true;
						WorldGen.TileFrame(x, y);
					}

					for (int d = 1; d < Math.Min(depth, 12); d++)
					{
						int belowY = y + d;
						if (WorldGen.InWorld(x, belowY))
						{
							Tile below = Main.tile[x, belowY];
							if (below.HasTile && below.TileType == TileID.Dirt)
							{
								// Leave soil mostly natural; only the surface is converted for the M3 prototype.
							}
						}
					}
				}
			}

			int treeCount = Main.rand.Next(1, 5);
			for (int t = 0; t < treeCount; t++)
			{
				int index = Main.rand.Next(4, width - 4);
				int x = centerX - half + index;
				int y = surfaceHeights[index];
				if (y > 0)
				{
					PlaceMothwoodTree(x, y, woodType, leafType, Main.rand.Next(5, 10));
				}
			}

			int nodeCount = Main.rand.Next(3, 6);
			for (int n = 0; n < nodeCount; n++)
			{
				int index = Main.rand.Next(4, width - 4);
				int x = centerX - half + index;
				int y = surfaceHeights[index] - 1;
				if (WorldGen.InWorld(x, y) && !Main.tile[x, y].HasTile)
				{
					WorldGen.PlaceTile(x, y, nodeType, mute: true, forced: true);
				}
			}

			for (int c = 0; c < 3; c++)
			{
				int index = Main.rand.Next(6, width - 6);
				int x = centerX - half + index;
				int y = surfaceHeights[index];
				if (y > 0)
				{
					PlaceCocoonWebs(x, y);
				}
			}

			PlaceGossamerChest(centerX, surfaceHeights, half, grassType);
		}

		private static bool IsNaturalDirtOrGrass(int type)
		{
			return type == TileID.Dirt || type == TileID.Grass || type == TileID.ClayBlock || type == TileID.Stone || type == TileID.Mud;
		}

		private static void PlaceMothwoodTree(int x, int groundY, int woodType, int leafType, int height)
		{
			int topY = groundY - height;
			for (int y = groundY - 1; y >= topY; y--)
			{
				if (WorldGen.InWorld(x, y))
				{
					Tile tile = Main.tile[x, y];
					if (!tile.HasTile)
					{
						WorldGen.PlaceTile(x, y, woodType, mute: true, forced: true);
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

					if (Main.tile[lx, ly].HasTile)
					{
						continue;
					}

					WorldGen.PlaceTile(lx, ly, leafType, mute: true, forced: true);
				}
			}
		}

		private static void PlaceCocoonWebs(int x, int groundY)
		{
			for (int dx = 0; dx < 2; dx++)
			{
				for (int dy = 1; dy <= 2; dy++)
				{
					int wx = x + dx;
					int wy = groundY - dy;
					if (WorldGen.InWorld(wx, wy) && !Main.tile[wx, wy].HasTile)
					{
						WorldGen.PlaceTile(wx, wy, TileID.Cobweb, mute: true, forced: true);
					}
				}
			}
		}

		private static void PlaceGossamerChest(int centerX, int[] surfaceHeights, int half, int grassType)
		{
			int width = surfaceHeights.Length;
			for (int attempt = 0; attempt < 12; attempt++)
			{
				int index = Main.rand.Next(8, width - 10);
				int x = centerX - half + index;
				int y = surfaceHeights[index];

				if (y < 4 || surfaceHeights[index + 1] != y)
				{
					continue;
				}

				if (WorldGen.InWorld(x, y - 3) && WorldGen.InWorld(x + 1, y - 1))
				{
					bool spaceFree = true;
					for (int cx = x; cx <= x + 1; cx++)
					{
						for (int cy = y - 3; cy <= y - 1; cy++)
						{
							if (Main.tile[cx, cy].HasTile)
							{
								spaceFree = false;
							}
						}
					}

					if (!spaceFree)
					{
						continue;
					}

					int chestIndex = WorldGen.PlaceChest(x, y - 2, TileID.Containers, false, 0);
					if (chestIndex >= 0 && chestIndex < Main.maxChests && Main.chest[chestIndex] != null)
					{
						Chest chest = Main.chest[chestIndex];
						chest.item[0].SetDefaults(ModContent.ItemType<GossamerSilk>());
						chest.item[0].stack = 4;
						chest.item[1].SetDefaults(ModContent.ItemType<MothAmber>());
						chest.item[1].stack = 2;
						chest.item[2].SetDefaults(ModContent.ItemType<Veilbloom>());
						chest.item[2].stack = 2;
						chest.item[3].SetDefaults(ItemID.LesserHealingPotion);
						chest.item[3].stack = 3;
						chest.item[4].SetDefaults(ItemID.Torch);
						chest.item[4].stack = 10;
						return;
					}
				}
			}
		}
	}
}
