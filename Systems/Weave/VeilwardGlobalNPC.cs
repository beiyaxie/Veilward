using System;
using System.IO;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Veilward.Systems.Weave
{
	public class VeilwardGlobalNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public int WovenStacks;
		public int WovenTimer;

		public void AddWoven(int stacks, int time)
		{
			WovenStacks = Math.Min(5, WovenStacks + stacks);
			WovenTimer = Math.Max(WovenTimer, time);
		}

		public void ClearWoven()
		{
			WovenStacks = 0;
			WovenTimer = 0;
		}

		public override void PostAI(NPC npc)
		{
			if (WovenTimer > 0)
			{
				WovenTimer--;
				if (WovenTimer == 0)
				{
					WovenStacks = 0;
				}
			}
		}

		public override void OnKill(NPC npc)
		{
			ClearWoven();
		}

		public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
		{
			binaryWriter.Write((byte)WovenStacks);
			binaryWriter.Write((short)WovenTimer);
		}

		public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
		{
			WovenStacks = binaryReader.ReadByte();
			WovenTimer = binaryReader.ReadInt16();
		}
	}
}
