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
using Veilward.Content.Items.Consumables;
using Veilward.Content.Items.Materials;
using Veilward.Content.Items.Placeables;
using Veilward.Content.Tiles;

namespace Veilward.Systems.WorldGeneration
{
	public class LoomSanctumGenSystem : ModSystem
	{
		public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
		{
			VeilwardServerConfig config = ModContent.GetInstance<VeilwardServerConfig>();
			if (config == null || !config.GenerateLoomSanctum)
			{
				return;
			}

			int index = tasks.FindIndex(pass => pass.Name == "Final Cleanup");
			if (index < 0)
			{
				index = tasks.Count;
			}

			tasks.Insert(index, new PassLegacy("Veilward: Loom Sanctum", (progress, gameConfig) => Generate(progress)));
		}

		private static void Generate(GenerationProgress progress)
		{
			progress.Message = Language.GetTextValue("Mods.Veilward.WorldGen.LoomSanctum");

			int width = 72;
			int height = 40;
			int attempts = 12;

			for (int attempt = 0; attempt < attempts; attempt++)
			{
				int centerX = Main.rand.Next((int)(Main.maxTilesX * 0.2), (int)(Main.maxTilesX * 0.8));
				if (Math.Abs(centerX - Main.spawnTileX) < 160)
				{
					centerX += centerX > Main.spawnTileX ? 170 : -170;
				}
				if (centerX < width || centerX > Main.maxTilesX - width)
				{
					continue;
				}

				int centerY = Main.rand.Next((int)(Main.maxTilesY * 0.35), (int)(Main.maxTilesY * 0.55));
				if (centerY < height || centerY > Main.maxTilesY - 160)
				{
					continue;
				}

				BuildSanctum(centerX, centerY, width, height);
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

		private static void BuildSanctum(int centerX, int centerY, int width, int height)
		{
			int brickType = ModContent.TileType<LoomSanctumBrick>();
			int altarType = ModContent.TileType<LoomAltar>();

			int left = centerX - width / 2;
			int right = centerX + width / 2;
			int top = centerY - height / 2;
			int bottom = centerY + height / 2;

			for (int x = left; x <= right; x++)
			{
				for (int y = top; y <= bottom; y++)
				{
					if (!WorldGen.InWorld(x, y, 5))
					{
						continue;
					}

					bool border = x <= left + 1 || x >= right - 1 || y <= top + 1 || y >= bottom - 1;
					Tile tile = Main.tile[x, y];
					tile.LiquidAmount = 0;
					tile.HasTile = false;

					if (border)
					{
						WorldGen.PlaceTile(x, y, brickType, mute: true, forced: true);
					}
					else
					{
						tile.WallType = (ushort)WallID.Stone;
					}
				}
			}

			// Open a doorway on each side near the floor.
			for (int side = 0; side < 2; side++)
			{
				int doorX = side == 0 ? left : right;
				for (int x = doorX - 1; x <= doorX + 1; x++)
				{
					for (int y = bottom - 5; y <= bottom - 2; y++)
					{
						if (WorldGen.InWorld(x, y))
						{
							Tile doorTile = Main.tile[x, y];
							doorTile.HasTile = false;
						}
					}
				}
			}

			// Interior pillars and platform walkways.
			for (int dx = -20; dx <= 20; dx += 20)
			{
				int pillarX = centerX + dx;
				for (int y = top + 3; y <= bottom - 3; y++)
				{
					if (WorldGen.InWorld(pillarX, y) && (y < bottom - 8 || y > bottom - 5))
					{
						WorldGen.PlaceTile(pillarX, y, brickType, mute: true, forced: true);
					}
				}
			}

			for (int x = left + 4; x <= right - 4; x++)
			{
				int platformY = centerY - 4;
				if (WorldGen.InWorld(x, platformY) && Math.Abs(x - centerX) > 5)
				{
					WorldGen.PlaceTile(x, platformY, TileID.Platforms, mute: true, forced: true, style: 0);
				}
			}

			// Loom Altar on the central dais.
			int altarX = centerX - 1;
			int altarY = bottom - 3;
			for (int x = altarX; x <= altarX + 1; x++)
			{
				for (int y = altarY; y <= altarY + 1; y++)
				{
					if (WorldGen.InWorld(x, y))
					{
						Tile altarSpaceTile = Main.tile[x, y];
						altarSpaceTile.HasTile = false;
					}
				}
			}
			WorldGen.PlaceObject(altarX, altarY + 1, altarType, mute: true);

			// Decorative Mothlight nodes.
			int nodeType = ModContent.TileType<MothlightNode>();
			for (int i = 0; i < 4; i++)
			{
				int nodeX = left + 8 + i * 16;
				int nodeY = bottom - 2;
				if (WorldGen.InWorld(nodeX, nodeY))
				{
					WorldGen.PlaceTile(nodeX, nodeY, nodeType, mute: true, forced: true);
				}
			}

			// Sanctum chest.
			int chestX = left + 8;
			int chestY = bottom - 2;
			if (WorldGen.InWorld(chestX, chestY) && WorldGen.InWorld(chestX + 1, chestY - 1))
			{
				Tile chestTile = Main.tile[chestX, chestY - 1];
				chestTile.HasTile = false;
				Tile chestTile2 = Main.tile[chestX + 1, chestY - 1];
				chestTile2.HasTile = false;
				Tile chestTile3 = Main.tile[chestX, chestY];
				chestTile3.HasTile = false;
				Tile chestTile4 = Main.tile[chestX + 1, chestY];
				chestTile4.HasTile = false;

				int chestIndex = WorldGen.PlaceChest(chestX, chestY - 1, TileID.Containers, false, 0);
				if (chestIndex >= 0 && chestIndex < Main.maxChests && Main.chest[chestIndex] != null)
				{
					Chest chest = Main.chest[chestIndex];
					chest.item[0].SetDefaults(ModContent.ItemType<Spoolstone>());
					chest.item[0].stack = 6;
					chest.item[1].SetDefaults(ModContent.ItemType<GossamerSilk>());
					chest.item[1].stack = 4;
					chest.item[2].SetDefaults(ModContent.ItemType<LoomPrimer>());
					chest.item[3].SetDefaults(ModContent.ItemType<LoomSanctumBrickItem>());
					chest.item[3].stack = 20;
					chest.item[4].SetDefaults(ItemID.Torch);
					chest.item[4].stack = 10;
				}
			}
		}
	}
}
