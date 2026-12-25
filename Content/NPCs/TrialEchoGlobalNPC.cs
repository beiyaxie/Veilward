using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Veilward.Systems.Events;

namespace Veilward.Content.NPCs
{
	public class TrialEchoGlobalNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public bool IsTrialEcho;
		public bool SuppressLoot;

		public override GlobalNPC Clone(NPC from, NPC to)
		{
			TrialEchoGlobalNPC source = from.GetGlobalNPC<TrialEchoGlobalNPC>();
			return new TrialEchoGlobalNPC
			{
				IsTrialEcho = source.IsTrialEcho,
				SuppressLoot = source.SuppressLoot
			};
		}

		public override void OnSpawn(NPC npc, IEntitySource source)
		{
			if (ModContent.GetInstance<WeftTrialSystem>().Active && !npc.friendly && !npc.townNPC)
			{
				SuppressLoot = true;
				npc.value = 0;
			}
		}

		public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
		{
			if (!SuppressLoot)
			{
				return;
			}

			List<IItemDropRule> rules = new List<IItemDropRule>(npcLoot.Get(true));
			foreach (IItemDropRule rule in rules)
			{
				npcLoot.Remove(rule);
			}
		}

		public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
		{
			binaryWriter.Write(IsTrialEcho);
			binaryWriter.Write(SuppressLoot);
		}

		public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
		{
			IsTrialEcho = binaryReader.ReadBoolean();
			SuppressLoot = binaryReader.ReadBoolean();
		}
	}
}
