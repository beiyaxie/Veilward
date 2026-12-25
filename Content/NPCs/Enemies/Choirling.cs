using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.NPCs.Enemies
{
	public class Choirling : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
		}

		public override void SetDefaults()
		{
			NPC.width = 26;
			NPC.height = 28;
			NPC.aiStyle = -1;
			NPC.damage = 14;
			NPC.defense = 6;
			NPC.lifeMax = 380;
			NPC.knockBackResist = 0.4f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.friendly = false;
			NPC.value = 0f;
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		public override void AI()
		{
			bool bossAlive = false;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC boss = Main.npc[i];
				if (boss != null && boss.active && boss.type == ModContent.NPCType<Bosses.TheFrayedChoir>())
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

			float orbit = (NPC.whoAmI % 5) * 1.25f + Main.GlobalTimeWrappedHourly * 0.9f;
			Vector2 desiredPosition = target.Center + orbit.ToRotationVector2() * 150f + new Vector2(0f, -30f);
			Vector2 desiredVelocity = (desiredPosition - NPC.Center).SafeNormalize(Vector2.UnitX) * 5.2f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, desiredVelocity, 0.055f);
			NPC.spriteDirection = target.Center.X > NPC.Center.X ? 1 : -1;
		}
	}
}
