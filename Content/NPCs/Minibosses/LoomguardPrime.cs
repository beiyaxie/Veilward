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
	public class LoomguardPrime : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
		}

		public override void SetDefaults()
		{
			NPC.width = 64;
			NPC.height = 76;
			NPC.aiStyle = -1;
			NPC.damage = 50;
			NPC.defense = 35;
			NPC.lifeMax = 24000;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(gold: 6);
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

			bool hasTarget = target != null && target.active && !target.dead && Vector2.Distance(NPC.Center, target.Center) < 3200f;
			if (!hasTarget)
			{
				NPC.velocity.Y -= 0.15f;
				NPC.velocity.X *= 0.97f;
				NPC.localAI[3]++;
				if (NPC.localAI[3] > 220f && Main.netMode != NetmodeID.MultiplayerClient)
				{
					NPC.active = false;
					NPC.netUpdate = true;
				}
				return;
			}
			NPC.localAI[3] = 0f;

			float newPhase = NPC.life <= NPC.lifeMax * 0.5f ? 1f : 0f;
			if (newPhase > NPC.ai[2])
			{
				NPC.ai[2] = newPhase;
				NPC.ai[0] = 7f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
				if (Main.netMode != NetmodeID.Server)
				{
					for (int i = 0; i < 26; i++)
					{
						Dust dust = Dust.NewDustPerfect(NPC.Center, DustID.GoldCoin, Main.rand.NextVector2Circular(3.5f, 3.5f), 100, default, 1.25f);
						dust.noGravity = true;
					}
				}
			}

			int state = (int)NPC.ai[0];
			bool phaseTwo = NPC.ai[2] >= 1f;

			switch (state)
			{
				case 0:
					MoveHover(target, phaseTwo);
					NPC.ai[1]++;
					if (NPC.ai[1] >= (phaseTwo ? 28f : 38f))
					{
						ChooseNextAttack(phaseTwo);
					}
					break;

				case 1:
					HandleGearSlam(phaseTwo);
					break;

				case 2:
					HandleArmLaserWindup(target, phaseTwo);
					break;

				case 3:
					HandleChargeWindup(target, phaseTwo);
					break;

				case 4:
					HandleCharging();
					break;

				case 6:
					HandleArmLaserActive(phaseTwo);
					break;

				case 7:
					HandleStagger();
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

		private void MoveHover(Player target, bool phaseTwo)
		{
			float side = target.Center.X > NPC.Center.X ? -1f : 1f;
			float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.2f) * 18f;
			Vector2 desiredPosition = target.Center + new Vector2(side * 230f, -70f + bob);
			Vector2 acceleration = (desiredPosition - NPC.Center) * 0.06f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, ClampMagnitude(acceleration, phaseTwo ? 6.6f : 5.2f), 0.075f);
		}

		private void ChooseNextAttack(bool phaseTwo)
		{
			int step = (int)NPC.ai[3];
			int attack;
			if (!phaseTwo)
			{
				attack = step % 3 switch
				{
					0 => 1,
					1 => 2,
					_ => 3
				};
			}
			else
			{
				attack = step % 4 switch
				{
					0 => 2,
					1 => 1,
					2 => 3,
					_ => 2
				};
			}

			NPC.ai[0] = attack;
			NPC.ai[1] = 0f;
			NPC.ai[3] = step + 1;
			NPC.netUpdate = true;
		}

		private void HandleGearSlam(bool phaseTwo)
		{
			NPC.velocity *= 0.86f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= (phaseTwo ? 32f : 36f))
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.UnwovenBeamProjectile>();
					int damage = ScaleDamage(45);
					int count = phaseTwo ? 16 : 12;
					float baseAngle = NPC.ai[3] * 0.29f;
					for (int i = 0; i < count; i++)
					{
						float angle = baseAngle + MathHelper.TwoPi * i / count;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, angle.ToRotationVector2() * 9f, type, damage, 0f);
					}
				}
				ResetToIdle();
			}
		}

		private void HandleArmLaserWindup(Player target, bool phaseTwo)
		{
			NPC.velocity *= 0.86f;
			NPC.ai[1]++;
			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				for (int i = 0; i < 3; i++)
				{
					float angle = Main.GlobalTimeWrappedHourly * 3f + i * MathHelper.TwoPi / 3f;
					Vector2 offset = angle.ToRotationVector2() * 50f;
					Dust dust = Dust.NewDustPerfect(NPC.Center + offset, DustID.GoldCoin, offset.SafeNormalize(Vector2.Zero) * 1.5f, 100, default, 1.1f);
					dust.noGravity = true;
				}
			}

			if (NPC.ai[1] >= (phaseTwo ? 36f : 42f))
			{
				NPC.localAI[1] = (target.Center - NPC.Center).ToRotation();
				NPC.ai[0] = 6f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
			}
		}

		private void HandleArmLaserActive(bool phaseTwo)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;
			int step = (int)NPC.ai[3];
			float direction = step % 2 == 0 ? 1f : -1f;
			float angle = NPC.localAI[1] + NPC.ai[1] * 0.024f * direction;

			if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[1] % 8f == 0f)
			{
				int type = ModContent.ProjectileType<Projectiles.UnwovenBeamProjectile>();
				int damage = ScaleDamage(50);
				for (int i = 0; i < 3; i++)
				{
					float armAngle = angle + i * MathHelper.TwoPi / 3f;
					Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, armAngle.ToRotationVector2() * 11f, type, damage, 0f);
				}
			}

			if (NPC.ai[1] >= (phaseTwo ? 110f : 130f))
			{
				ResetToIdle();
			}
		}

		private void HandleChargeWindup(Player target, bool phaseTwo)
		{
			NPC.velocity *= 0.86f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= (phaseTwo ? 30f : 36f))
			{
				NPC.velocity = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 12f;
				NPC.ai[0] = 4f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
			}
		}

		private void HandleCharging()
		{
			NPC.ai[1]++;
			if (NPC.ai[1] >= 18f)
			{
				ResetToIdle();
			}
		}

		private void HandleStagger()
		{
			NPC.velocity *= 0.86f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 120f)
			{
				ResetToIdle();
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
				if (state == 1 || state == 2 || state == 3 || state == 6)
				{
					SoundEngine.PlaySound(SoundID.Item4, npc.Center);
				}
				else if (state == 7)
				{
					SoundEngine.PlaySound(SoundID.Roar, npc.Center);
				}
			}

			if (state == 0 || Main.rand.NextBool(2))
			{
				return;
			}

			int dustType = state == 6 ? DustID.PurpleTorch : DustID.GoldCoin;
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
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<LoomCore>(), 1, 1, 1));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StarWeft>(), 1, 2, 4));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<TapestryThread>(), 1, 3, 5));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<LoomguardPrimeRelic>(), 4, 1, 1));
		}
	}
}
