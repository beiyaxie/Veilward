using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.NPCs.Enemies
{
	public class PegasusMothling : ModNPC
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
			NPC.damage = 8;
			NPC.defense = 0;
			NPC.lifeMax = 40;
			NPC.knockBackResist = 0.6f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = 0f;
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		public override void AI()
		{
			NPC.TargetClosest(true);
			Player target = Main.player[NPC.target];
			if (target == null || !target.active || target.dead || Vector2.Distance(NPC.Center, target.Center) > 1900f)
			{
				NPC.velocity.Y -= 0.08f;
				NPC.localAI[0]++;
				if (NPC.localAI[0] > 120f && Main.netMode != NetmodeID.MultiplayerClient)
				{
					NPC.active = false;
					NPC.netUpdate = true;
				}
				return;
			}
			NPC.localAI[0] = 0f;

			Vector2 desiredVelocity = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 5.4f;
			float wobble = (float)Math.Sin((Main.GlobalTimeWrappedHourly + NPC.whoAmI) * 4f) * 1.1f;
			desiredVelocity.Y += wobble;
			NPC.velocity = Vector2.Lerp(NPC.velocity, desiredVelocity, 0.06f);
			NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;
			NPC.spriteDirection = NPC.velocity.X > 0f ? 1 : -1;
		}
	}
}
