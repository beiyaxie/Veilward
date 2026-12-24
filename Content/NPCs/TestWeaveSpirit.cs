using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.NPCs
{
	public class TestWeaveSpirit : ModNPC
	{
		public override void SetDefaults()
		{
			NPC.width = 24;
			NPC.height = 32;
			NPC.damage = 18;
			NPC.defense = 4;
			NPC.lifeMax = 120;
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.value = 100f;
			NPC.knockBackResist = 0.4f;
			NPC.aiStyle = -1;
			NPC.noGravity = true;
		}

		public override void AI()
		{
			NPC.TargetClosest(true);
			Player target = Main.player[NPC.target];
			if (target.active && !target.dead)
			{
				Vector2 desired = target.Center - NPC.Center;
				if (desired.Length() > 180f)
				{
					desired.Normalize();
					NPC.velocity = Vector2.Lerp(NPC.velocity, desired * 2.5f, 0.05f);
				}
				else
				{
					NPC.velocity *= 0.96f;
				}
			}
			else
			{
				NPC.velocity *= 0.95f;
			}
		}
	}
}
