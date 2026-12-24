using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.NPCs.Bosses;
using Veilward.Players;

namespace Veilward
{
	public class Veilward : Mod
	{
		public const byte PacketSyncPlayerState = 1;
		public const byte PacketSpawnMothlightMatron = 2;

		public override void HandlePacket(BinaryReader reader, int whoAmI)
		{
			byte packetType = reader.ReadByte();
			if (packetType == PacketSyncPlayerState)
			{
				int playerIndex = reader.ReadByte();
				float tension = reader.ReadSingle();
				byte oath0 = reader.ReadByte();
				byte oath1 = reader.ReadByte();
				byte sigil0 = reader.ReadByte();
				byte sigil1 = reader.ReadByte();

				if (playerIndex < 0 || playerIndex >= Main.maxPlayers)
				{
					return;
				}
				if (Main.netMode == NetmodeID.Server && playerIndex != whoAmI)
				{
					return;
				}

				VeilwardPlayer modPlayer = Main.player[playerIndex].GetModPlayer<VeilwardPlayer>();
				modPlayer.ReceiveNetworkState(tension, oath0, oath1, sigil0, sigil1);

				if (Main.netMode == NetmodeID.Server)
				{
					ModPacket packet = GetPacket();
					packet.Write(PacketSyncPlayerState);
					packet.Write((byte)playerIndex);
					packet.Write(modPlayer.LoomTension);
					packet.Write((byte)modPlayer.OathSlots[0]);
					packet.Write((byte)modPlayer.OathSlots[1]);
					packet.Write((byte)modPlayer.SigilSlots[0]);
					packet.Write((byte)modPlayer.SigilSlots[1]);
					packet.Send(-1, whoAmI);
				}
			}
			else if (packetType == PacketSpawnMothlightMatron)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				if (NPC.AnyNPCs(ModContent.NPCType<MothlightMatron>()))
				{
					return;
				}

				int npcIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)player.Center.X, (int)player.Center.Y - 220, ModContent.NPCType<MothlightMatron>());
				if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npcIndex);
				}
			}
		}
	}
}
