using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.NPCs.Enemies
{
	public class UnwovenKnight : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
		}

		public override void SetDefaults()
		{
			NPC.width = 32;
			NPC.height = 42;
			NPC.aiStyle = -1;
			NPC.damage = 25;
			NPC.defense = 25;
			NPC.lifeMax = 9000;
			NPC.knockBackResist = 0.2f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = 0f;
			NPC.HitSound = SoundID.NPCHit4;
			NPC.DeathSound = SoundID.NPCDeath14;
		}

		public override void AI()
		{
			bool bossAlive = false;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC boss = Main.npc[i];
				if (boss != null && boss.active && boss.type == ModContent.NPCType<Bosses.TheUnwovenKing>())
				{
					bossAlive = true;
					break;
				}
			}

			if (!bossAlive)
			{
				NPC.active = false;
				NPC.netUpdate = true;
				return;
			}

			NPC.TargetClosest(true);
			Player target = Main.player[NPC.target];
			if (target == null || !target.active || target.dead)
			{
				NPC.velocity *= 0.95f;
				return;
			}

			Vector2 desired = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 6f;
			desired.Y += (float)Math.Sin(Main.GlobalTimeWrappedHourly * 4f + NPC.whoAmI) * 1.2f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.055f);
			NPC.spriteDirection = target.Center.X > NPC.Center.X ? 1 : -1;
		}
	}
}
