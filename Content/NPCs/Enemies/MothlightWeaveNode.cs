using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.NPCs.Bosses;
using Veilward.Systems.Weave;

namespace Veilward.Content.NPCs.Enemies
{
	public class MothlightWeaveNode : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
		}

		public override void SetDefaults()
		{
			NPC.width = 20;
			NPC.height = 20;
			NPC.aiStyle = -1;
			NPC.damage = 0;
			NPC.defense = 0;
			NPC.lifeMax = 30;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.dontCountMe = true;
			NPC.value = 0f;
			NPC.HitSound = SoundID.Item4;
			NPC.DeathSound = SoundID.Item4;
		}

		public override void AI()
		{
			NPC.ai[1]++;
			NPC.velocity = Vector2.Zero;
			NPC.localAI[0] += 0.06f;

			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(5))
			{
				Dust dust = Dust.NewDustPerfect(NPC.Center, DustID.GemTopaz, Main.rand.NextVector2Circular(0.4f, 0.4f), 120, default, 0.8f);
				dust.noGravity = true;
			}

			if (NPC.ai[1] >= 720f && Main.netMode != NetmodeID.MultiplayerClient)
			{
				NPC.active = false;
				NPC.netUpdate = true;
			}
		}

		public override void OnKill()
		{
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC boss = Main.npc[i];
				if (boss == null || !boss.active || boss.type != ModContent.NPCType<MothlightMatron>())
				{
					continue;
				}

				int bonusDamage = System.Math.Max(1, (int)(boss.lifeMax * 0.03f));
				boss.SimpleStrikeNPC(bonusDamage, NPC.Center.X < boss.Center.X ? -1 : 1);
				WeaveHelper.ApplyWoven(boss, 2, WeaveHelper.WovenDuration);
				break;
			}
		}
	}
}
