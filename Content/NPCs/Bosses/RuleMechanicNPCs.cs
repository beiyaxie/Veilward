using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.NPCs.Bosses
{
	/// <summary>
	/// H4 Stitchwork Colossus rule target (9AL): break all three orbiting cores to stagger the boss.
	/// </summary>
	public class StitchCore : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
		}

		public override void SetDefaults()
		{
			NPC.width = 30;
			NPC.height = 30;
			NPC.aiStyle = -1;
			NPC.damage = 0;
			NPC.defense = 8;
			NPC.lifeMax = 800;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.friendly = false;
			NPC.boss = false;
			NPC.value = 0;
			NPC.HitSound = SoundID.NPCHit4;
			NPC.DeathSound = SoundID.NPCDeath14;
		}

		public override void AI()
		{
			NPC boss = FindBoss();
			if (boss == null)
			{
				NPC.active = false;
				NPC.netUpdate = true;
				return;
			}
			float angle = NPC.ai[0] + Main.GlobalTimeWrappedHourly * 0.55f;
			Vector2 desired = boss.Center + angle.ToRotationVector2() * 138f;
			Vector2 move = (desired - NPC.Center) * 0.09f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, move, 0.2f);
			if (Vector2.DistanceSquared(NPC.Center, boss.Center) > 1600f * 1600f)
			{
				NPC.position = desired - new Vector2(NPC.width * 0.5f, NPC.height * 0.5f);
				NPC.velocity = Vector2.Zero;
			}
			NPC.rotation += 0.035f;
			Lighting.AddLight(NPC.Center, 0.62f, 0.42f, 0.16f);
			if (Main.rand.NextBool(8))
			{
				Dust dust = Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2Circular(10f, 10f), DustID.GemTopaz, -NPC.velocity * 0.18f, 100, default, 1.0f);
				dust.noGravity = true;
			}
		}

		private static NPC FindBoss()
		{
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc != null && npc.active && npc.life > 0 && npc.type == ModContent.NPCType<StitchworkColossus>())
				{
					return npc;
				}
			}
			return null;
		}
	}

	/// <summary>
	/// H3 Frayed Choir rule target (9AL): destroy all three notes before the timer ends to interrupt the choir.
	/// </summary>
	public class ChoirNote : ModNPC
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
			NPC.damage = 0;
			NPC.defense = 6;
			NPC.lifeMax = 700;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.friendly = false;
			NPC.boss = false;
			NPC.value = 0;
			NPC.HitSound = SoundID.NPCHit5;
			NPC.DeathSound = SoundID.NPCDeath6;
		}

		public override void AI()
		{
			NPC boss = FindBoss();
			if (boss == null)
			{
				NPC.active = false;
				NPC.netUpdate = true;
				return;
			}
			float angle = NPC.ai[0] - Main.GlobalTimeWrappedHourly * 0.7f;
			Vector2 desired = boss.Center + angle.ToRotationVector2() * 160f;
			Vector2 move = (desired - NPC.Center) * 0.085f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, move, 0.18f);
			if (Vector2.DistanceSquared(NPC.Center, boss.Center) > 1600f * 1600f)
			{
				NPC.position = desired - new Vector2(NPC.width * 0.5f, NPC.height * 0.5f);
				NPC.velocity = Vector2.Zero;
			}
			NPC.rotation = (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 2.4f + NPC.ai[0]) * 0.25f;
			Lighting.AddLight(NPC.Center, 0.44f, 0.28f, 0.68f);
			if (Main.rand.NextBool(7))
			{
				Dust dust = Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2Circular(9f, 9f), DustID.GemAmethyst, new Vector2(0f, -0.4f), 100, default, 1.0f);
				dust.noGravity = true;
			}
		}

		private static NPC FindBoss()
		{
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc != null && npc.active && npc.life > 0 && npc.type == ModContent.NPCType<TheFrayedChoir>())
				{
					return npc;
				}
			}
			return null;
		}
	}
}
