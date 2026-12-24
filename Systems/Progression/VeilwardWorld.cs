using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Veilward.Systems.Progression
{
	public class VeilwardWorld : ModSystem
	{
		public bool DownedMothlightMatron { get; set; }
		public bool DownedGossamerStalker { get; set; }

		public override void OnWorldUnload()
		{
			DownedMothlightMatron = false;
			DownedGossamerStalker = false;
		}

		public override void SaveWorldData(TagCompound tag)
		{
			if (DownedMothlightMatron)
			{
				tag["downedMothlightMatron"] = true;
			}
			if (DownedGossamerStalker)
			{
				tag["downedGossamerStalker"] = true;
			}
		}

		public override void LoadWorldData(TagCompound tag)
		{
			DownedMothlightMatron = tag.GetBool("downedMothlightMatron");
			DownedGossamerStalker = tag.GetBool("downedGossamerStalker");
		}

		public override void NetSend(BinaryWriter writer)
		{
			writer.Write((byte)((DownedMothlightMatron ? 1 : 0) | (DownedGossamerStalker ? 2 : 0)));
		}

		public override void NetReceive(BinaryReader reader)
		{
			byte flags = reader.ReadByte();
			DownedMothlightMatron = (flags & 1) != 0;
			DownedGossamerStalker = (flags & 2) != 0;
		}

		public void MarkMothlightMatronDefeated()
		{
			DownedMothlightMatron = true;
			if (Main.netMode == NetmodeID.Server)
			{
				NetMessage.SendData(MessageID.WorldData);
			}
		}

		public void MarkGossamerStalkerDefeated()
		{
			DownedGossamerStalker = true;
			if (Main.netMode == NetmodeID.Server)
			{
				NetMessage.SendData(MessageID.WorldData);
			}
		}
	}
}
