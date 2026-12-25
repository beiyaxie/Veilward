using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.Items.Placeables;
using Veilward.Content.Items.Vanity;
using Veilward.Systems.Events;
using Veilward.Systems.Progression;

namespace Veilward.Content.NPCs.Bosses
{
	[AutoloadBossHead]
	public class TheUnwovenKing : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			Music = MusicID.Boss1;
		}

		public override void SetDefaults()
		{
			NPC.width = 116;
			NPC.height = 124;
			NPC.aiStyle = -1;
			NPC.damage = 115;
			NPC.defense = 65;
			NPC.lifeMax = 850000;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.boss = true;
			NPC.value = Item.buyPrice(gold: 100);
			NPC.HitSound = SoundID.NPCHit4;
			NPC.DeathSound = SoundID.NPCDeath14;
		}

		public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
		{
			NPC.lifeMax = (int)(NPC.lifeMax * balance * bossAdjustment);
		}

		public override void AI()
		{
			NPC.TargetClosest(true);
			Player target = Main.player[NPC.target];

			bool hasTarget = target != null && target.active && !target.dead && Vector2.Distance(NPC.Center, target.Center) < 4600f;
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

			float newPhase = NPC.life <= NPC.lifeMax * 0.25f ? 2f : (NPC.life <= NPC.lifeMax * 0.60f ? 1f : 0f);
			if (newPhase > NPC.ai[2])
			{
				NPC.ai[2] = newPhase;
				NPC.ai[0] = 7f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
				if (Main.netMode != NetmodeID.Server)
				{
					for (int i = 0; i < 52; i++)
					{
						Dust dust = Dust.NewDustPerfect(NPC.Center, DustID.GoldCoin, Main.rand.NextVector2Circular(6f, 6f), 100, default, 1.5f);
						dust.noGravity = true;
					}
				}
			}

			int state = (int)NPC.ai[0];
			int phase = (int)NPC.ai[2];

			switch (state)
			{
				case 0:
					MoveHover(target, phase);
					NPC.ai[1]++;
					int idleTicks = phase == 0 ? 40 : (phase == 1 ? 28 : 20);
					if (NPC.ai[1] >= idleTicks)
					{
						ChooseNextAttack(phase);
					}
					break;

				case 1:
					HandleSeveringSlash(target, phase);
					break;

				case 2:
					HandleRoyalDomain(target, phase);
					break;

				case 3:
					HandleCrownRayWindup(target, phase);
					break;

				case 4:
					HandleKnightSummon();
					break;

				case 5:
					HandleThroneWither(target, phase);
					break;

				case 6:
					HandleCrownRayActive(target, phase);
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

		private void MoveHover(Player target, int phase)
		{
			float side = target.Center.X > NPC.Center.X ? -1f : 1f;
			float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2f) * 22f;
			Vector2 desiredPosition = target.Center + new Vector2(side * 300f, -80f + bob);
			Vector2 acceleration = (desiredPosition - NPC.Center) * 0.055f;
			float maxSpeed = phase == 0 ? 7f : (phase == 1 ? 8.8f : 10.2f);
			NPC.velocity = Vector2.Lerp(NPC.velocity, ClampMagnitude(acceleration, maxSpeed), 0.075f);
		}

		private void ChooseNextAttack(int phase)
		{
			int step = (int)NPC.ai[3];
			int attack;
			if (phase == 0)
			{
				attack = step % 4 switch
				{
					0 => 1,
					1 => 2,
					2 => 4,
					_ => 1
				};
			}
			else if (phase == 1)
			{
				attack = step % 5 switch
				{
					0 => 1,
					1 => 2,
					2 => 3,
					3 => 4,
					_ => 2
				};
			}
			else
			{
				attack = step % 5 switch
				{
					0 => 5,
					1 => 1,
					2 => 2,
					3 => 3,
					_ => 4
				};
			}

			NPC.ai[0] = attack;
			NPC.ai[1] = 0f;
			NPC.ai[3] = step + 1;
			NPC.netUpdate = true;
		}

		private static float[] GetSlashAngles()
		{
			return new float[] { 0f, MathHelper.Pi, MathHelper.PiOver2, -MathHelper.PiOver2, MathHelper.PiOver4, -3f * MathHelper.PiOver4 };
		}

		private void HandleSeveringSlash(Player target, int phase)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;
			int windup = phase == 0 ? 48 : (phase == 1 ? 44 : 40);

			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				float[] angles = GetSlashAngles();
				for (int i = 0; i < angles.Length; i++)
				{
					Vector2 dir = angles[i].ToRotationVector2();
					for (int d = 50; d <= 230; d += 90)
					{
						Vector2 marker = target.Center + dir * d;
						Dust dust = Dust.NewDustPerfect(marker, DustID.PinkTorch, Vector2.Zero, 100, default, 1.05f);
						dust.noGravity = true;
					}
				}
			}

			if (NPC.ai[1] >= windup && Main.netMode != NetmodeID.MultiplayerClient)
			{
				int type = ModContent.ProjectileType<Projectiles.UnwovenBeamProjectile>();
				int damage = ScaleDamage(105);
				float[] angles = GetSlashAngles();
				for (int i = 0; i < angles.Length; i++)
				{
					Projectile.NewProjectile(NPC.GetSource_FromAI(), target.Center, angles[i].ToRotationVector2() * 13f, type, damage, 0f);
				}
				ResetToIdle();
			}
		}

		private void HandleRoyalDomain(Player target, int phase)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;
			int windup = phase == 0 ? 60 : (phase == 1 ? 54 : 48);

			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				for (int i = 0; i < 8; i++)
				{
					float angle = MathHelper.TwoPi * i / 8f + Main.GlobalTimeWrappedHourly * 1.5f;
					Vector2 marker = target.Center + angle.ToRotationVector2() * 122f;
					Dust dust = Dust.NewDustPerfect(marker, DustID.GoldCoin, Vector2.Zero, 100, default, 1.1f);
					dust.noGravity = true;
				}
			}

			if (NPC.ai[1] >= windup && Main.netMode != NetmodeID.MultiplayerClient)
			{
				int type = ModContent.ProjectileType<Projectiles.UnwovenDomainProjectile>();
				int damage = ScaleDamage(50);
				Projectile.NewProjectile(NPC.GetSource_FromAI(), target.Center, Vector2.Zero, type, damage, 0f);
				ResetToIdle();
			}
		}

		private void HandleCrownRayWindup(Player target, int phase)
		{
			NPC.velocity *= 0.86f;
			NPC.ai[1]++;
			int windup = phase == 0 ? 54 : (phase == 1 ? 48 : 42);

			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				Vector2 offset = Main.rand.NextVector2Circular(38f, 38f);
				Dust dust = Dust.NewDustPerfect(NPC.Center + offset, DustID.GoldCoin, offset * -0.05f, 100, default, 1.15f);
				dust.noGravity = true;
			}

			if (NPC.ai[1] >= windup)
			{
				NPC.localAI[1] = (target.Center - NPC.Center).ToRotation();
				NPC.ai[0] = 6f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
			}
		}

		private void HandleCrownRayActive(Player target, int phase)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;

			float targetAngle = (target.Center - NPC.Center).ToRotation();
			float turn = MathHelper.Clamp(MathHelper.WrapAngle(targetAngle - NPC.localAI[1]), -0.02f, 0.02f);
			NPC.localAI[1] += turn;

			if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[1] % 5f == 0f)
			{
				int type = ModContent.ProjectileType<Projectiles.UnwovenBeamProjectile>();
				int damage = ScaleDamage(95);
				Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.localAI[1].ToRotationVector2() * 15f, type, damage, 0f);

				if (NPC.ai[1] == 20f || NPC.ai[1] == 60f || NPC.ai[1] == 100f)
				{
					float baseAngle = NPC.localAI[1];
					for (int i = -2; i <= 2; i++)
					{
						float angle = baseAngle + i * 0.18f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, angle.ToRotationVector2() * 12f, type, damage, 0f);
					}
				}
			}

			if (NPC.ai[1] >= 115f)
			{
				ResetToIdle();
			}
		}

		private void HandleKnightSummon()
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 42f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int existing = 0;
					for (int i = 0; i < Main.maxNPCs; i++)
					{
						NPC other = Main.npc[i];
						if (other != null && other.active && other.type == ModContent.NPCType<Enemies.UnwovenKnight>())
						{
							existing++;
						}
					}
					int toSpawn = Math.Min(2, 4 - existing);
					for (int i = 0; i < toSpawn; i++)
					{
						Vector2 spawnPosition = NPC.Center + new Vector2(i == 0 ? -120f : 120f, Main.rand.Next(-30, 31));
						NPC.NewNPC(NPC.GetSource_FromAI(), (int)spawnPosition.X, (int)spawnPosition.Y, ModContent.NPCType<Enemies.UnwovenKnight>());
					}
				}
				ResetToIdle();
			}
		}

		private void HandleThroneWither(Player target, int phase)
		{
			NPC.velocity *= 0.86f;
			NPC.ai[1]++;
			const int count = 18;

			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				Vector2 center = target.Center;
				Dust core = Dust.NewDustPerfect(center, DustID.GoldCoin, Vector2.Zero, 100, default, 1.2f);
				core.noGravity = true;
				for (int i = 0; i < count; i++)
				{
					if (i >= 6 && i <= 9)
					{
						continue;
					}
					float angle = MathHelper.TwoPi * i / count + NPC.ai[3] * 0.23f;
					Vector2 origin = center + angle.ToRotationVector2() * 560f;
					Dust dust = Dust.NewDustPerfect(origin, DustID.GemAmethyst, Vector2.Zero, 100, default, 1.1f);
					dust.noGravity = true;
				}
			}

			if (NPC.ai[1] >= 78f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.UnwovenBeamProjectile>();
					int damage = ScaleDamage(115);
					Vector2 aim = target.Center;
					for (int i = 0; i < count; i++)
					{
						if (i >= 6 && i <= 9)
						{
							continue;
						}
						float angle = MathHelper.TwoPi * i / count + NPC.ai[3] * 0.23f;
						Vector2 origin = aim + angle.ToRotationVector2() * 560f;
						Vector2 velocity = (aim - origin).SafeNormalize(Vector2.UnitX) * 13f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), origin, velocity, type, damage, 0f);
					}
				}
				ResetToIdle();
			}
		}

		private void HandleStagger()
		{
			NPC.velocity *= 0.86f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 150f)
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
				if (state == 1 || state == 2 || state == 3 || state == 4 || state == 5 || state == 6)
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

			int dustType = DustID.GoldCoin;
			if (state == 2 || state == 5)
			{
				dustType = DustID.GemAmethyst;
			}
			else if (state == 6)
			{
				dustType = DustID.PinkTorch;
			}

			for (int i = 0; i < 2; i++)
			{
				Vector2 offset = Main.rand.NextVector2Circular(npc.width * 0.5f, npc.height * 0.5f);
				Dust dust = Dust.NewDustPerfect(npc.Center + offset, dustType, offset.SafeNormalize(Vector2.Zero) * -1.9f, 100, default, 1.15f);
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
			if (WeftTrialSystem.IsTrialEcho(NPC))
			{
				return;
			}

			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<UnwovenKingTrophy>(), 10));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<UnwovenKingMask>(), 7));
		}

		public override void OnKill()
		{
			if (WeftTrialSystem.IsTrialEcho(NPC))
			{
				return;
			}

			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
			bool firstKill = !world.DownedUnwovenKing;
			world.MarkUnwovenKingDefeated();

			int activePlayers = 0;
			for (int i = 0; i < Main.maxPlayers; i++)
			{
				if (Main.player[i] != null && Main.player[i].active && !Main.player[i].dead)
				{
					activePlayers++;
				}
			}

			int amount = (Main.expertMode ? 6 : 4) + Math.Min(4, Math.Max(0, activePlayers - 1));
			Item.NewItem(NPC.GetSource_Death(), NPC.getRect(), ModContent.ItemType<UnwovenCrownShard>(), amount);

			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC other = Main.npc[i];
				if (other != null && other.active && other.type == ModContent.NPCType<Enemies.UnwovenKnight>())
				{
					other.active = false;
				}
			}

			if (firstKill)
			{
				if (Main.netMode == NetmodeID.Server)
				{
					Terraria.Chat.ChatHelper.BroadcastChatMessage(Terraria.Localization.NetworkText.FromKey("Mods.Veilward.Status.UnwovenKingDefeated"), new Color(255, 200, 150), -1);
				}
				else
				{
					Main.NewText(Terraria.Localization.Language.GetTextValue("Mods.Veilward.Status.UnwovenKingDefeated"), new Color(255, 200, 150));
				}
			}
		}
	}
}
