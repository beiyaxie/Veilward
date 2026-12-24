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
		public bool DownedNeedlefang { get; set; }

		public override void OnWorldUnload()
		{
			DownedMothlightMatron = false;
			DownedGossamerStalker = false;
			DownedNeedlefang = false;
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
			if (DownedNeedlefang)
			{
				tag["downedNeedlefang"] = true;
			}
		}

		public override void LoadWorldData(TagCompound tag)
		{
			DownedMothlightMatron = tag.GetBool("downedMothlightMatron");
			DownedGossamerStalker = tag.GetBool("downedGossamerStalker");
			DownedNeedlefang = tag.GetBool("downedNeedlefang");
		}

		public override void NetSend(BinaryWriter writer)
		{
			byte flags = 0;
			if (DownedMothlightMatron)
			{
				flags |= 1;
			}
			if (DownedGossamerStalker)
			{
				flags |= 2;
			}
			if (DownedNeedlefang)
			{
				flags |= 4;
			}
			writer.Write(flags);
		}

		public override void NetReceive(BinaryReader reader)
		{
			byte flags = reader.ReadByte();
			DownedMothlightMatron = (flags & 1) != 0;
			DownedGossamerStalker = (flags & 2) != 0;
			DownedNeedlefang = (flags & 4) != 0;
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

		public void MarkNeedlefangDefeated()
		{
			DownedNeedlefang = true;
			if (Main.netMode == NetmodeID.Server)
			{
				NetMessage.SendData(MessageID.WorldData);
			}
		}
	}
}
