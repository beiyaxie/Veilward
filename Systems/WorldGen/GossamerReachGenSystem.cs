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
			int woodType = ModContent.TileType<MothwoodTree>();
			int leafType = ModContent.TileType<GossamerLeaves>();
			int nodeType = ModContent.TileType<MothlightNode>();
			int bloomType = ModContent.TileType<VeilbloomPlant>();
			int cocoonType = ModContent.TileType<GossamerCocoon>();

			int[] surfaceHeights = new int[width];
			bool[] occupied = new bool[width];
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

			PlaceGossamerChest(centerX, surfaceHeights, half, occupied);

			int treeCount = Main.rand.Next(1, 5);
			for (int t = 0; t < treeCount; t++)
			{
				for (int attempt = 0; attempt < 20; attempt++)
				{
					int index = Main.rand.Next(4, width - 4);
					if (occupied[index])
					{
						continue;
					}
					int x = centerX - half + index;
					int y = surfaceHeights[index];
					if (y <= 0 || Main.tile[x, y - 1].HasTile)
					{
						continue;
					}
					PlaceMothwoodTree(x, y, woodType, leafType, Main.rand.Next(5, 10));
					occupied[index] = true;
					break;
				}
			}

			PlaceSurfaceObjects(centerX - half, surfaceHeights, occupied, nodeType, Main.rand.Next(3, 6));
			PlaceSurfaceObjects(centerX - half, surfaceHeights, occupied, bloomType, Main.rand.Next(6, 11));
			PlaceSurfaceObjects(centerX - half, surfaceHeights, occupied, cocoonType, Main.rand.Next(4, 8));

			for (int c = 0; c < 3; c++)
			{
				for (int attempt = 0; attempt < 20; attempt++)
				{
					int index = Main.rand.Next(6, width - 7);
					if (occupied[index] || occupied[index + 1])
					{
						continue;
					}
					int x = centerX - half + index;
					int y = surfaceHeights[index];
					if (y <= 0 || surfaceHeights[index + 1] != y)
					{
						continue;
					}
					if (Main.tile[x, y - 1].HasTile || Main.tile[x + 1, y - 1].HasTile ||
						Main.tile[x, y - 2].HasTile || Main.tile[x + 1, y - 2].HasTile)
					{
						continue;
					}
					PlaceCocoonWebs(x, y);
					break;
				}
			}
		}

		private static void PlaceSurfaceObjects(int leftX, int[] surfaceHeights, bool[] occupied, int type, int targetCount)
		{
			int width = surfaceHeights.Length;
			int placed = 0;
			for (int attempt = 0; attempt < targetCount * 40 && placed < targetCount; attempt++)
			{
				int index = Main.rand.Next(4, width - 4);
				if (occupied[index])
				{
					continue;
				}
				int x = leftX + index;
				int y = surfaceHeights[index];
				if (y <= 2 || !WorldGen.InWorld(x, y, 2))
				{
					continue;
				}
				if (Main.tile[x, y - 1].HasTile || Main.tile[x, y - 2].HasTile)
				{
					continue;
				}
				if (WorldGen.PlaceObject(x, y - 1, type, mute: true))
				{
					occupied[index] = true;
					placed++;
				}
			}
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

		private static void PlaceGossamerChest(int centerX, int[] surfaceHeights, int half, bool[] occupied)
		{
			int width = surfaceHeights.Length;
			int centerIndex = width / 2;
			int chosen = -1;

			for (int distance = 0; distance < width / 2 && chosen < 0; distance++)
			{
				int right = centerIndex + distance;
				if (right >= 6 && right < width - 8 && surfaceHeights[right] == surfaceHeights[right + 1] && !occupied[right] && !occupied[right + 1])
				{
					chosen = right;
					break;
				}
				int left = centerIndex - distance;
				if (left >= 6 && left < width - 8 && surfaceHeights[left] == surfaceHeights[left + 1] && !occupied[left] && !occupied[left + 1])
				{
					chosen = left;
					break;
				}
			}

			if (chosen < 0)
			{
				return;
			}

			int x = centerX - half + chosen;
			int y = surfaceHeights[chosen];
			if (y < 5 || !WorldGen.InWorld(x, y - 4, 2) || !WorldGen.InWorld(x + 1, y - 1, 2))
			{
				return;
			}

			for (int cx = x - 1; cx <= x + 2; cx++)
			{
				for (int cy = y - 4; cy <= y - 1; cy++)
				{
					if (WorldGen.InWorld(cx, cy))
					{
						Tile clearTile = Main.tile[cx, cy];
						clearTile.HasTile = false;
					}
				}
			}

			int chestIndex = WorldGen.PlaceChest(x, y - 1, TileID.Containers, false, 1);
			if (chestIndex >= 0 && chestIndex < Main.maxChests && Main.chest[chestIndex] != null)
			{
				Chest chest = Main.chest[chestIndex];
				chest.item[0].SetDefaults(ModContent.ItemType<GossamerSilk>());
				chest.item[0].stack = 6;
				chest.item[1].SetDefaults(ModContent.ItemType<MothAmber>());
				chest.item[1].stack = 4;
				chest.item[2].SetDefaults(ModContent.ItemType<Veilbloom>());
				chest.item[2].stack = 4;
				chest.item[3].SetDefaults(ItemID.LesserHealingPotion);
				chest.item[3].stack = 3;
				chest.item[4].SetDefaults(ItemID.Torch);
				chest.item[4].stack = 10;
				occupied[chosen] = true;
				occupied[chosen + 1] = true;
			}
		}
	}
}
