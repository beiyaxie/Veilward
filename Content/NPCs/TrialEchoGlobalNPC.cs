using System.IO;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Veilward.Content.NPCs
{
	public class TrialEchoGlobalNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public bool IsTrialEcho;

		public override GlobalNPC Clone(NPC from, NPC to)
		{
			return new TrialEchoGlobalNPC
			{
				IsTrialEcho = from.GetGlobalNPC<TrialEchoGlobalNPC>().IsTrialEcho
			};
		}

		public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
		{
			binaryWriter.Write(IsTrialEcho);
		}

		public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
		{
			IsTrialEcho = binaryReader.ReadBoolean();
		}
	}
}
