using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Players;

namespace Veilward
{
	public class Veilward : Mod
	{
		public const byte PacketSyncPlayerState = 1;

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
		}
	}
}
