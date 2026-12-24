using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.NPCs.Enemies
{
	public class NeedleGrub : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
		}

		public override void SetDefaults()
		{
			NPC.width = 24;
			NPC.height = 16;
			NPC.aiStyle = -1;
			NPC.damage = 10;
			NPC.defense = 0;
			NPC.lifeMax = 45;
			NPC.knockBackResist = 0.4f;
			NPC.value = 0f;
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		public override void AI()
		{
			NPC.TargetClosest(true);
			Player target = Main.player[NPC.target];
			if (target == null || !target.active || target.dead || Vector2.Distance(NPC.Center, target.Center) > 1800f)
			{
				NPC.velocity.X *= 0.9f;
				NPC.localAI[0]++;
				if (NPC.localAI[0] > 180f && Main.netMode != NetmodeID.MultiplayerClient)
				{
					NPC.active = false;
					NPC.netUpdate = true;
				}
				return;
			}
			NPC.localAI[0] = 0f;

			float directionX = target.Center.X > NPC.Center.X ? 1f : -1f;
			NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, directionX * 2.8f, 0.08f);

			bool grounded = NPC.velocity.Y == 0f;
			if (grounded && (target.Center.Y < NPC.Center.Y - 28f || Main.rand.NextBool(70)))
			{
				NPC.velocity.Y = -5.8f;
			}

			NPC.spriteDirection = directionX > 0f ? 1 : -1;
		}
	}
}
