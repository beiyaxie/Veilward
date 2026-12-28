using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Projectiles;

namespace Veilward.Content.NPCs.Enemies
{
	/// <summary>
	/// H2 Spoolwyrm split rule (9AE/9AF, upgraded to a true shared health pool):
	/// at 50% HP a second fighting body splits off. Both bodies share the main boss's health:
	/// damage dealt to the twin is transferred to the main body, and both bodies die together.
	/// </summary>
	public class SpoolwyrmTwin : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
		}

		public override void SetDefaults()
		{
			NPC.width = 68;
			NPC.height = 56;
			NPC.aiStyle = -1;
			NPC.damage = 35;
			NPC.defense = 12;
			NPC.lifeMax = 6000;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = 0f;
			NPC.HitSound = SoundID.NPCHit4;
			NPC.DeathSound = SoundID.NPCDeath14;
		}

		public override void AI()
		{
			NPC main = FindMain();
			if (main == null)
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
					SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
					for (int i = 0; i < 24; i++)
					{
						float angle = MathHelper.TwoPi * i / 24f;
						Vector2 offset = angle.ToRotationVector2() * 32f;
						Dust dust = Dust.NewDustPerfect(NPC.Center + offset, DustID.GemTopaz, offset.SafeNormalize(Vector2.Zero) * -1.8f, 100, default, 1.25f);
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

			float side = main.Center.X > target.Center.X ? 1f : -1f;
			float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.4f + 1.7f) * 24f;
			Vector2 desired = target.Center + new Vector2(side * 300f, -110f + bob);
			Vector2 acceleration = (desired - NPC.Center) * 0.055f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, ClampMagnitude(acceleration, 6.8f), 0.075f);
			NPC.spriteDirection = target.Center.X > NPC.Center.X ? 1 : -1;

			NPC.ai[0]++;
			if (NPC.ai[0] >= 125f && Main.netMode != NetmodeID.MultiplayerClient)
			{
				NPC.ai[0] = 0f;
				NPC.ai[1]++;
				Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
				if (NPC.ai[1] % 2f == 0f)
				{
					int type = ModContent.ProjectileType<SpoolScaleProjectile>();
					int damage = ScaleDamage(24);
					float baseAngle = direction.ToRotation();
					for (int i = -2; i <= 2; i++)
					{
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (baseAngle + i * 0.22f).ToRotationVector2() * 6.2f, type, damage, 0f);
					}
				}
				else
				{
					int type = ModContent.ProjectileType<SpoolBombProjectile>();
					int damage = ScaleDamage(28);
					float baseAngle = direction.ToRotation();
					for (int i = -1; i <= 1; i += 2)
					{
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (baseAngle + i * 0.2f).ToRotationVector2() * 8f, type, damage, 0f);
					}
				}
				NPC.netUpdate = true;
			}
		}

		public override bool CheckDead()
		{
			NPC main = FindMain();
			if (main != null && main.life > 0)
			{
				NPC.life = Math.Max(1, main.life);
				return false;
			}
			return true;
		}

		private static NPC FindMain()
		{
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc != null && npc.active && npc.type == ModContent.NPCType<Bosses.TheSpoolwyrm>() && npc.life > 0)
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

		private static int ScaleDamage(int baseDamage)
		{
			if (Main.masterMode)
			{
				return baseDamage * 3;
			}
			if (Main.expertMode)
			{
				return baseDamage * 2;
			}
			return baseDamage;
		}
	}
}
