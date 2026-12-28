using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.NPCs.Enemies
{
	/// <summary>
	/// PM5 Echo of the Unraveler phase rule (9AE/9AF):
	/// a tether mirage joins at 55% and can be re-summoned at 30% if the first one was destroyed.
	/// While any mirage lives, the boss takes 50% less damage, forcing players to handle it first.
	/// </summary>
	public class EchoMirage : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
		}

		public override void SetDefaults()
		{
			NPC.width = 58;
			NPC.height = 66;
			NPC.aiStyle = -1;
			NPC.damage = 70;
			NPC.defense = 30;
			NPC.lifeMax = 20000;
			NPC.knockBackResist = 0.15f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = 0f;
			NPC.HitSound = SoundID.NPCHit4;
			NPC.DeathSound = SoundID.NPCDeath14;
		}

		public override void AI()
		{
			NPC boss = FindBoss();
			if (boss == null)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					NPC.active = false;
					NPC.netUpdate = true;
				}
				return;
			}

			if (NPC.localAI[2] == 0f)
			{
				NPC.localAI[2] = 1f;
				if (Main.netMode != NetmodeID.Server)
				{
					SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
					for (int i = 0; i < 24; i++)
					{
						float angle = MathHelper.TwoPi * i / 24f;
						Vector2 offset = angle.ToRotationVector2() * 34f;
						Dust dust = Dust.NewDustPerfect(NPC.Center + offset, DustID.GemAmethyst, offset.SafeNormalize(Vector2.Zero) * -1.8f, 100, default, 1.25f);
						dust.noGravity = true;
					}
				}
			}

			NPC.TargetClosest(true);
			Player target = Main.player[NPC.target];
			if (target == null || !target.active || target.dead)
			{
				NPC.velocity *= 0.95f;
				return;
			}

			float side = target.Center.X > NPC.Center.X ? 1f : -1f;
			float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.1f + 2.2f) * 22f;
			Vector2 desired = target.Center + new Vector2(side * 250f, -80f + bob);
			Vector2 acceleration = (desired - NPC.Center) * 0.055f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, ClampMagnitude(acceleration, 5.8f), 0.07f);
			NPC.spriteDirection = target.Center.X > NPC.Center.X ? 1 : -1;

			// A thin dusty tether between the boss and its mirage makes the damage-reduction link readable.
			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(4))
			{
				Vector2 tether = Vector2.Lerp(NPC.Center, boss.Center, Main.rand.NextFloat());
				Dust dust = Dust.NewDustPerfect(tether + Main.rand.NextVector2Circular(4f, 4f), DustID.GemAmethyst, Vector2.Zero, 120, default, 0.85f);
				dust.noGravity = true;
			}

			NPC.ai[0]++;
			if (NPC.ai[0] >= 110f && Main.netMode != NetmodeID.MultiplayerClient)
			{
				NPC.ai[0] = 0f;
				int type = ModContent.ProjectileType<Projectiles.OracleBoltProjectile>();
				int damage = Main.masterMode ? 180 : (Main.expertMode ? 120 : 60);
				float baseAngle = (target.Center - NPC.Center).ToRotation();
				for (int i = -1; i <= 1; i++)
				{
					Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (baseAngle + i * 0.2f).ToRotationVector2() * 8f, type, damage, 0f);
				}
			}
		}

		private static NPC FindBoss()
		{
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc != null && npc.active && npc.type == ModContent.NPCType<Bosses.EchoOfTheUnraveler>() && npc.life > 0)
				{
					return npc;
				}
			}
			return null;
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
