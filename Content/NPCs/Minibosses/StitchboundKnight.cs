using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.NPCs.Minibosses
{
	public class StitchboundKnight : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
		}

		public override void SetDefaults()
		{
			NPC.width = 48;
			NPC.height = 58;
			NPC.aiStyle = -1;
			NPC.damage = 38;
			NPC.defense = 24;
			NPC.lifeMax = 14000;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.boss = false;
			NPC.value = Item.buyPrice(gold: 3);
			NPC.HitSound = SoundID.NPCHit4;
			NPC.DeathSound = SoundID.NPCDeath14;
		}

		public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
		{
			NPC.lifeMax = (int)(NPC.lifeMax * balance);
		}

		public override void AI()
		{
			NPC.TargetClosest(true);
			Player target = Main.player[NPC.target];

			bool hasTarget = target != null && target.active && !target.dead && Vector2.Distance(NPC.Center, target.Center) < 2800f;
			if (!hasTarget)
			{
				NPC.velocity.Y -= 0.2f;
				NPC.velocity.X *= 0.97f;
				NPC.localAI[3]++;
				if (NPC.localAI[3] > 180f && Main.netMode != NetmodeID.MultiplayerClient)
				{
					NPC.active = false;
					NPC.netUpdate = true;
				}
				return;
			}
			NPC.localAI[3] = 0f;

			int state = (int)NPC.ai[0];
			switch (state)
			{
				case 0:
					MoveHover(target);
					NPC.ai[1]++;
					if (NPC.ai[1] >= 42f)
					{
						ChooseNextAttack();
					}
					break;

				case 1:
					HandleChargeWindup(target);
					break;

				case 2:
					HandleCharging();
					break;

				case 3:
					HandleStitchSweep(target);
					break;

				case 4:
					HandleBlinkSlash(target);
					break;

				default:
					ResetToIdle();
					break;
			}

			NPC.spriteDirection = target.Center.X > NPC.Center.X ? 1 : -1;
		}

		private void ResetToIdle()
		{
			NPC.ai[0] = 0f;
			NPC.ai[1] = 0f;
			NPC.netUpdate = true;
		}

		private void MoveHover(Player target)
		{
			float side = target.Center.X > NPC.Center.X ? -1f : 1f;
			float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.5f) * 18f;
			Vector2 desiredPosition = target.Center + new Vector2(side * 230f, -60f + bob);
			Vector2 acceleration = (desiredPosition - NPC.Center) * 0.06f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, ClampMagnitude(acceleration, 4.6f), 0.075f);
		}

		private void ChooseNextAttack()
		{
			int step = (int)NPC.ai[3];
			int attack = step % 4 switch
			{
				0 => 1,
				1 => 3,
				2 => 4,
				_ => 1
			};
			NPC.ai[0] = attack;
			NPC.ai[1] = 0f;
			NPC.ai[3] = step + 1;
			NPC.netUpdate = true;
		}

		private void HandleChargeWindup(Player target)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 36f)
			{
				Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
				NPC.velocity = direction * 13f;
				NPC.ai[0] = 2f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
			}
		}

		private void HandleCharging()
		{
			NPC.ai[1]++;
			if (NPC.ai[1] >= 22f)
			{
				ResetToIdle();
			}
		}

		private void HandleStitchSweep(Player target)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 38f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.StitchboundBladeProjectile>();
					int damage = ScaleDamage(32);
					float baseAngle = (target.Center - NPC.Center).ToRotation();
					for (int i = -2; i <= 2; i++)
					{
						float angle = baseAngle + i * 0.18f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, angle.ToRotationVector2() * 9f, type, damage, 0f);
					}
				}
				ResetToIdle();
			}
		}

		private void HandleBlinkSlash(Player target)
		{
			NPC.velocity *= 0.86f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 30f && Main.netMode != NetmodeID.MultiplayerClient)
			{
				float side = target.Center.X > NPC.Center.X ? -1f : 1f;
				Vector2 destination = target.Center + new Vector2(side * 150f, -20f);
				NPC.position = destination - NPC.Size * 0.5f;
				Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
				NPC.velocity = direction * 6f;

				int type = ModContent.ProjectileType<Projectiles.StitchboundBladeProjectile>();
				int damage = ScaleDamage(34);
				float baseAngle = direction.ToRotation();
				for (int i = -1; i <= 1; i++)
				{
					Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (baseAngle + i * 0.2f).ToRotationVector2() * 10f, type, damage, 0f);
				}
				NPC.ai[0] = 2f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
			}
		}

		public override void PostAI()
		{
			NPC npc = NPC;
			if (Main.netMode == NetmodeID.Server)
			{
				return;
			}

			int state = (int)npc.ai[0];
			if (state != (int)npc.localAI[0])
			{
				npc.localAI[0] = state;
				if (state == 1 || state == 3 || state == 4)
				{
					SoundEngine.PlaySound(SoundID.Item4, npc.Center);
				}
			}

			if (state == 0 || Main.rand.NextBool(2))
			{
				return;
			}

			int dustType = state == 3 ? DustID.GemAmethyst : DustID.PurpleTorch;
			for (int i = 0; i < 2; i++)
			{
				Vector2 offset = Main.rand.NextVector2Circular(npc.width * 0.5f, npc.height * 0.5f);
				Dust dust = Dust.NewDustPerfect(npc.Center + offset, dustType, offset.SafeNormalize(Vector2.Zero) * -1.7f, 100, default, 1.05f);
				dust.noGravity = true;
			}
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

		public override void ModifyNPCLoot(NPCLoot npcLoot)
		{
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StitchboundPlate>(), 1, 1, 1));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrayedSilk>(), 1, 2, 4));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrayedCrystal>(), 2, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Spoolstone>(), 1, 3, 5));
		}
	}
}
