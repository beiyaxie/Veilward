using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Veilward.Systems.Events;
using Veilward.Systems.Progression;

namespace Veilward.Content.Tiles
{
	public class GreatLoomCore : ModTile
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

			AddMapEntry(new Color(122, 190, 190), CreateMapEntryName());
			DustType = DustID.GemSapphire;
			HitSound = SoundID.Tink;
		}

		public override bool CanKillTile(int i, int j, ref bool blockDamaged)
		{
			// Great Loom arenas rely on this landmark; prevent accidental pickaxe/bomb removal.
			return false;
		}

		public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
		{
			// Defense in depth: even if a damage source bypasses CanKillTile, never remove the core.
			fail = true;
			noItem = true;
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
		{
			r = 0.28f;
			g = 0.42f;
			b = 0.46f;
		}

		public override bool RightClick(int i, int j)
		{
			if (Main.netMode == NetmodeID.Server)
			{
				return true;
			}

			Main.NewText(Language.GetTextValue("Mods.Veilward.Tiles.GreatLoomCore.Message"), new Color(180, 230, 230));

			Player player = Main.LocalPlayer;
			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
			if (!world.DownedLoomguardAscendant)
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.WeftTrials.NeedsAscendant"), new Color(180, 230, 230));
				return true;
			}

			WeftTrialSystem system = ModContent.GetInstance<WeftTrialSystem>();
			if (system.Active)
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.WeftTrials.AlreadyActive"), new Color(180, 230, 230));
				return true;
			}

			if (system.HighestClearedTier > 0)
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.WeftTrials.Record", system.HighestClearedTier, WeftTrialSystem.FormatTime(system.GetBestTicks(system.HighestClearedTier))), new Color(180, 230, 230));
			}

			int nextTier = system.NextTier;
			if (Main.netMode == NetmodeID.SinglePlayer)
			{
				system.StartTrial(nextTier, player.Center);
			}
			else if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				ModPacket packet = Mod.GetPacket();
				packet.Write(global::Veilward.Veilward.PacketStartWeftTrial);
				packet.Write((byte)nextTier);
				packet.Send();
			}

			return true;
		}

		public static bool IsNear(Player player)
		{
			int centerX = (int)(player.Center.X / 16f);
			int centerY = (int)(player.Center.Y / 16f);
			int coreType = ModContent.TileType<GreatLoomCore>();

			for (int x = centerX - 60; x <= centerX + 60; x++)
			{
				for (int y = centerY - 45; y <= centerY + 45; y++)
				{
					if (!WorldGen.InWorld(x, y))
					{
						continue;
					}
					Tile tile = Main.tile[x, y];
					if (tile.HasTile && tile.TileType == coreType)
					{
						return true;
					}
				}
			}
			return false;
		}

		public static bool TryFind(out int tileX, out int tileY)
		{
			int coreType = ModContent.TileType<GreatLoomCore>();
			int maxY = Math.Min(600, Main.maxTilesY - 10);

			for (int x = 100; x < Main.maxTilesX - 100; x++)
			{
				for (int y = 40; y < maxY; y++)
				{
					if (!WorldGen.InWorld(x, y, 2))
					{
						continue;
					}
					Tile tile = Main.tile[x, y];
					if (tile.HasTile && tile.TileType == coreType)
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
