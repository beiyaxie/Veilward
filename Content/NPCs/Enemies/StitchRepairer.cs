using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.NPCs.Enemies
{
	public class StitchRepairer : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
		}

		public override void SetDefaults()
		{
			NPC.width = 28;
			NPC.height = 30;
			NPC.aiStyle = -1;
			NPC.damage = 14;
			NPC.defense = 8;
			NPC.lifeMax = 420;
			NPC.knockBackResist = 0.35f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.friendly = false;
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
				if (boss != null && boss.active && boss.type == ModContent.NPCType<Bosses.StitchworkColossus>())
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

			float orbit = (NPC.whoAmI % 5) * 1.27f - Main.GlobalTimeWrappedHourly * 0.8f;
			Vector2 desiredPosition = target.Center + orbit.ToRotationVector2() * 170f + new Vector2(0f, 20f);
			Vector2 desiredVelocity = (desiredPosition - NPC.Center).SafeNormalize(Vector2.UnitX) * 5.2f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, desiredVelocity, 0.055f);
			NPC.spriteDirection = target.Center.X > NPC.Center.X ? 1 : -1;
		}
	}
}
