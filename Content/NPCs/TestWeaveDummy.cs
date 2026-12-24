using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.NPCs
{
	public class TestWeaveDummy : ModNPC
	{
		public override void SetDefaults()
		{
			NPC.width = 32;
			NPC.height = 40;
			NPC.damage = 0;
			NPC.defense = 0;
			NPC.lifeMax = 50000;
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.knockBackResist = 0f;
			NPC.aiStyle = -1;
			NPC.noGravity = true;
			NPC.value = 0f;
		}

		public override void AI()
		{
			NPC.velocity = Vector2.Zero;
		}
	}
}
