using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.NPCs.Enemies
{
	public class OracleMirrorClone : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
		}

		public override void SetDefaults()
		{
			NPC.width = 54;
			NPC.height = 58;
			NPC.aiStyle = -1;
			NPC.damage = 65;
			NPC.defense = 15;
			NPC.lifeMax = 6000;
			NPC.knockBackResist = 0.2f;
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
				if (boss != null && boss.active && boss.type == ModContent.NPCType<Bosses.TheFrayedOracle>())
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

			float side = target.Center.X > NPC.Center.X ? -1f : 1f;
			float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.5f + NPC.whoAmI) * 20f;
			Vector2 desiredPosition = target.Center + new Vector2(side * 220f, -70f + bob);
			Vector2 acceleration = (desiredPosition - NPC.Center) * 0.06f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, ClampMagnitude(acceleration, 5.2f), 0.07f);

			NPC.ai[0]++;
			if (NPC.ai[0] >= 110f)
			{
				NPC.ai[0] = 0f;
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.OracleBoltProjectile>();
					int damage = Main.masterMode ? 195 : (Main.expertMode ? 130 : 65);
					float baseAngle = (target.Center - NPC.Center).ToRotation();
					for (int i = -1; i <= 1; i++)
					{
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (baseAngle + i * 0.2f).ToRotationVector2() * 8.5f, type, damage, 0f);
					}
				}
			}

			NPC.spriteDirection = target.Center.X > NPC.Center.X ? 1 : -1;
		}

		private static Vector2 ClampMagnitude(Vector2 vector, float maxLength)
		{
			float lengthSquared = vector.LengthSquared();
			if (lengthSquared > maxLength * maxLength)
			{
				return vector * (maxLength / (float)Math.Sqrt(lengthSquared));
			}
			return vector;
		}
	}
}
