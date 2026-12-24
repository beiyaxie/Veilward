using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items;
using Veilward.Content.Items.Accessories;
using Veilward.Content.Items.Armor;
using Veilward.Content.Items.Consumables;
using Veilward.Content.Items.Materials;
using Veilward.Content.Items.Weapons;
using Veilward.Content.NPCs;
using Veilward.Content.NPCs.Bosses;
using Veilward.Content.NPCs.Enemies;
using Veilward.Content.NPCs.Minibosses;
using Veilward.Content.NPCs.Town;
using Veilward.Content.Tiles;
using Veilward.Players;
using Veilward.Systems.Events;
using Veilward.Systems.Progression;
using Veilward.Systems.UI;

namespace Veilward.Commands
{
	public class VeilwardTestCommand : ModCommand
	{
		public override string Command => "vtest";

		public override CommandType Type => CommandType.Chat;

		public override string Usage => "/vtest <kit|gear|boss|stalker|weaver|mothfall|dummy|spirit|unlock|tension <0-100>|panel|progress|reach|help>";

		public override string Description => "Veilward developer testing commands.";

		public override void Action(CommandCaller caller, string input, string[] args)
		{
			Player player = caller.Player;
			string sub = args.Length == 0 ? "help" : args[0].ToLowerInvariant();
			VeilwardPlayer modPlayer = player.GetModPlayer<VeilwardPlayer>();

			switch (sub)
			{
				case "kit":
					GiveItem(player, ModContent.ItemType<TestWeaveWand>(), 1);
					GiveItem(player, ModContent.ItemType<TestTonic>(), 10);
					GiveItem(player, ModContent.ItemType<TestSpiritLure>(), 20);
					GiveItem(player, ModContent.ItemType<TestOathTablet>(), 1);
					GiveItem(player, ModContent.ItemType<GossamerLure>(), 5);
					GiveItem(player, ModContent.ItemType<GossamerSilk>(), 30);
					GiveItem(player, ModContent.ItemType<MothAmber>(), 10);
					GiveItem(player, ModContent.ItemType<Veilbloom>(), 10);
					GiveItem(player, ModContent.ItemType<MothlightDust>(), 10);
					modPlayer.UnlockAllPrototypeContent();
					modPlayer.SetTension(100f);
					caller.Reply("Veilward M3 test kit granted, all Oaths/Sigils unlocked, Loom Tension set to 100.", Color.LightGreen);
					break;

				case "gear":
					GiveItem(player, ModContent.ItemType<MothlightBlade>(), 1);
					GiveItem(player, ModContent.ItemType<MatronsSpindle>(), 1);
					GiveItem(player, ModContent.ItemType<LuminousCocoon>(), 1);
					GiveItem(player, ModContent.ItemType<MothlingStaff>(), 1);
					GiveItem(player, ModContent.ItemType<ThreadOfDawn>(), 1);
					GiveItem(player, ModContent.ItemType<MothlightCharm>(), 1);
					GiveItem(player, ModContent.ItemType<GossamerHood>(), 1);
					GiveItem(player, ModContent.ItemType<GossamerCowl>(), 1);
					GiveItem(player, ModContent.ItemType<GossamerRobe>(), 1);
					GiveItem(player, ModContent.ItemType<GossamerLeggings>(), 1);
					GiveItem(player, ModContent.ItemType<LoomPrimer>(), 1);
					caller.Reply("P1 Mothlight Matron gear granted.", Color.LightGreen);
					break;

				case "boss":
					int bossIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<MothlightMatron>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, bossIndex);
					}
					caller.Reply("Spawned Mothlight Matron.", Color.LightGreen);
					break;

				case "stalker":
					int stalkerIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<GossamerStalker>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, stalkerIndex);
					}
					caller.Reply("Spawned Gossamer Stalker.", Color.LightGreen);
					break;

				case "weaver":
					int weaverIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<TheWeaver>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, weaverIndex);
					}
					caller.Reply("Spawned The Weaver.", Color.LightGreen);
					break;

				case "mothfall":
					ModContent.GetInstance<MothfallSystem>().ForceStart();
					caller.Reply("Forced Mothfall event to start.", Color.LightGreen);
					break;

				case "dummy":
					SpawnNpcAtCursor(player, ModContent.NPCType<TestWeaveDummy>());
					caller.Reply("Spawned Test Weave Dummy at cursor.", Color.LightGreen);
					break;

				case "spirit":
					SpawnNpcAtCursor(player, ModContent.NPCType<TestWeaveSpirit>());
					caller.Reply("Spawned Test Weave Spirit at cursor.", Color.LightGreen);
					break;

				case "progress":
					ModContent.GetInstance<VeilwardWorld>().MarkMothlightMatronDefeated();
					caller.Reply("Marked Mothlight Matron as defeated (Weaver unlocked).", Color.LightGreen);
					break;

				case "reach":
					TryTeleportToGossamerReach(player, caller);
					break;

				case "unlock":
					modPlayer.UnlockAllPrototypeContent();
					caller.Reply("All prototype Oaths/Sigils unlocked.", Color.LightGreen);
					break;

				case "tension":
					if (args.Length < 2 || !float.TryParse(args[1], out float value))
					{
						caller.Reply("Usage: /vtest tension <0-100>", Color.OrangeRed);
						break;
					}
					modPlayer.SetTension(value);
					caller.Reply($"Loom Tension set to {modPlayer.LoomTension:0}.", Color.LightGreen);
					break;

				case "panel":
					ModContent.GetInstance<VeilwardUISystem>().ToggleOathPanel();
					break;

				case "help":
				default:
					caller.Reply(Usage, Color.Yellow);
					break;
			}
		}

		private static void TryTeleportToGossamerReach(Player player, CommandCaller caller)
		{
			for (int x = Math.Max(20, Main.spawnTileX - 700); x < Math.Min(Main.maxTilesX - 20, Main.spawnTileX + 700); x += 4)
			{
				for (int y = 80; y < Math.Min(Main.maxTilesY - 100, (int)(Main.maxTilesY * 0.45)); y += 4)
				{
					Tile tile = Main.tile[x, y];
					if (tile.HasTile && tile.TileType == ModContent.TileType<GossamerGrass>())
					{
						player.Teleport(new Vector2(x * 16f, (y - 1) * 16f), TeleportationStyleID.TeleportationPotion);
						player.velocity = Vector2.Zero;
						caller.Reply($"Teleported to Gossamer Reach at ({x}, {y}).", Color.LightGreen);
						return;
					}
				}
			}

			caller.Reply("No Gossamer Reach patch found nearby. Generate a new world to test worldgen.", Color.OrangeRed);
		}

		private static void GiveItem(Player player, int type, int stack)
		{
			player.QuickSpawnItem(player.GetSource_FromThis(), type, stack);
		}

		private static void SpawnNpcAtCursor(Player player, int type)
		{
			int index = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, type);
			if (Main.netMode != NetmodeID.SinglePlayer)
			{
				NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, index);
			}
		}
	}
}
