using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items;
using Veilward.Content.NPCs;
using Veilward.Players;
using Veilward.Systems.UI;

namespace Veilward.Commands
{
	public class VeilwardTestCommand : ModCommand
	{
		public override string Command => "vtest";

		public override CommandType Type => CommandType.Chat;

		public override string Usage => "/vtest <kit|dummy|spirit|unlock|tension <0-100>|panel|help>";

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
					modPlayer.UnlockAllPrototypeContent();
					modPlayer.SetTension(100f);
					caller.Reply("Veilward test kit granted, all Oaths/Sigils unlocked, Loom Tension set to 100.", Color.LightGreen);
					break;

				case "dummy":
					SpawnNpcAtCursor(player, ModContent.NPCType<TestWeaveDummy>());
					caller.Reply("Spawned Test Weave Dummy at cursor.", Color.LightGreen);
					break;

				case "spirit":
					SpawnNpcAtCursor(player, ModContent.NPCType<TestWeaveSpirit>());
					caller.Reply("Spawned Test Weave Spirit at cursor.", Color.LightGreen);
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
