using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.NPCs.Enemies
{
	public class MothqueenBroodMoth : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
		}

		public override void SetDefaults()
		{
			NPC.width = 26;
			NPC.height = 26;
			NPC.aiStyle = -1;
			NPC.damage = 20;
			NPC.defense = 12;
			NPC.lifeMax = 320;
			NPC.knockBackResist = 0.3f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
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
				if (boss != null && boss.active && boss.type == ModContent.NPCType<Bosses.MothqueenAscendant>())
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
			desired.Y += (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 5f + NPC.whoAmI) * 1.5f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.06f);
			NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;
		}
	}
}
