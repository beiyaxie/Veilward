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
	public class TheFrayedOracle : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			Music = MusicID.Boss2;
		}

		public override void SetDefaults()
		{
			NPC.width = 104;
			NPC.height = 110;
			NPC.aiStyle = -1;
			NPC.damage = 100;
			NPC.defense = 55;
			NPC.lifeMax = 500000;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.boss = true;
			NPC.value = Item.buyPrice(gold: 70);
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

			bool hasTarget = target != null && target.active && !target.dead && Vector2.Distance(NPC.Center, target.Center) < 4200f;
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

			float newPhase = NPC.life <= NPC.lifeMax * 0.35f ? 2f : (NPC.life <= NPC.lifeMax * 0.65f ? 1f : 0f);
			if (newPhase > NPC.ai[2])
			{
				NPC.ai[2] = newPhase;
				NPC.ai[0] = 7f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
				if (Main.netMode != NetmodeID.Server)
				{
					for (int i = 0; i < 46; i++)
					{
						Dust dust = Dust.NewDustPerfect(NPC.Center, DustID.PinkTorch, Main.rand.NextVector2Circular(5.6f, 5.6f), 100, default, 1.5f);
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
					HandlePredictionCircles(target, phase);
					break;

				case 2:
					HandleGazeWindup(target, phase);
					break;

				case 3:
					HandleMirrorSummon();
					break;

				case 4:
					HandleFateBurst(phase);
					break;

				case 6:
					HandleGazeActive(phase);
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
			float maxSpeed = phase == 0 ? 6.8f : (phase == 1 ? 8.6f : 10f);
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
					2 => 1,
					_ => 3
				};
			}
			else if (phase == 1)
			{
				attack = step % 5 switch
				{
					0 => 1,
					1 => 2,
					2 => 3,
					3 => 1,
					_ => 2
				};
			}
			else
			{
				attack = step % 5 switch
				{
					0 => 4,
					1 => 1,
					2 => 2,
					3 => 3,
					_ => 1
				};
			}

			NPC.ai[0] = attack;
			NPC.ai[1] = 0f;
			NPC.ai[3] = step + 1;
			NPC.netUpdate = true;
		}

		private static Vector2 GetPredictionOffset(Player target)
		{
			Vector2 lead = target.velocity * 10f;
			if (lead.Length() > 240f)
			{
				lead = lead.SafeNormalize(Vector2.Zero) * 240f;
			}
			return lead;
		}

		private void HandlePredictionCircles(Player target, int phase)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;
			int count = phase == 0 ? 1 : (phase == 1 ? 2 : 3);

			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				Vector2 predicted = target.Center + GetPredictionOffset(target);
				for (int i = 0; i < count; i++)
				{
					Vector2 marker = i == 0 ? predicted : (i == 1 ? target.Center : target.Center + new Vector2(150f, 0f));
					Vector2 offset = Main.rand.NextVector2Circular(28f, 28f);
					Dust dust = Dust.NewDustPerfect(marker + offset, DustID.PinkTorch, offset * -0.04f, 100, default, 1.1f);
					dust.noGravity = true;
				}
			}

			if (NPC.ai[1] >= 48f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.OracleCircleProjectile>();
					int damage = ScaleDamage(80);
					Vector2 predicted = target.Center + GetPredictionOffset(target);
					for (int i = 0; i < count; i++)
					{
						Vector2 spawn = i == 0 ? predicted : (i == 1 ? target.Center : target.Center + new Vector2(150f, 0f));
						Projectile.NewProjectile(NPC.GetSource_FromAI(), spawn, Vector2.Zero, type, damage, 0f);
					}
				}
				ResetToIdle();
			}
		}

		private void HandleGazeWindup(Player target, int phase)
		{
			NPC.velocity *= 0.86f;
			NPC.ai[1]++;
			int windup = phase == 0 ? 54 : (phase == 1 ? 48 : 42);

			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				Vector2 offset = Main.rand.NextVector2Circular(34f, 34f);
				Dust dust = Dust.NewDustPerfect(NPC.Center + offset, DustID.PinkTorch, offset * -0.05f, 100, default, 1.15f);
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

		private void HandleGazeActive(int phase)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;
			float angle = NPC.localAI[1] - 1.0f + NPC.ai[1] * 0.017f;

			if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[1] % 4f == 0f)
			{
				int type = ModContent.ProjectileType<Projectiles.OracleBeamProjectile>();
				int damage = ScaleDamage(90);
				Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, angle.ToRotationVector2() * 15f, type, damage, 0f);
			}

			if (NPC.ai[1] >= 120f)
			{
				ResetToIdle();
			}
		}

		private void HandleMirrorSummon()
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 48f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int existing = 0;
					for (int i = 0; i < Main.maxNPCs; i++)
					{
						NPC other = Main.npc[i];
						if (other != null && other.active && other.type == ModContent.NPCType<Enemies.OracleMirrorClone>())
						{
							existing++;
						}
					}
					int toSpawn = Math.Min(2, 2 - existing);
					for (int i = 0; i < toSpawn; i++)
					{
						Vector2 spawnPosition = NPC.Center + new Vector2(i == 0 ? -140f : 140f, Main.rand.Next(-30, 31));
						NPC.NewNPC(NPC.GetSource_FromAI(), (int)spawnPosition.X, (int)spawnPosition.Y, ModContent.NPCType<Enemies.OracleMirrorClone>());
					}
				}
				ResetToIdle();
			}
		}

		private void HandleFateBurst(int phase)
		{
			NPC.velocity *= 0.86f;
			NPC.ai[1]++;
			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				for (int i = 0; i < 12; i++)
				{
					float angle = MathHelper.TwoPi * i / 12f + Main.GlobalTimeWrappedHourly * 2f;
					Vector2 offset = angle.ToRotationVector2() * 78f;
					Dust dust = Dust.NewDustPerfect(NPC.Center + offset, DustID.GemAmethyst, offset.SafeNormalize(Vector2.Zero) * -1.5f, 100, default, 1.1f);
					dust.noGravity = true;
				}
			}

			if (NPC.ai[1] >= 60f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.OracleOrbProjectile>();
					int damage = ScaleDamage(100);
					const int count = 18;
					float baseAngle = NPC.ai[3] * 0.37f;
					for (int i = 0; i < count; i++)
					{
						if (i == 8 || i == 9)
						{
							continue;
						}
						float angle = baseAngle + MathHelper.TwoPi * i / count;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, angle.ToRotationVector2() * 8.5f, type, damage, 0f);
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
				if (state == 1 || state == 2 || state == 3 || state == 4 || state == 6)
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

			int dustType = DustID.PinkTorch;
			if (state == 4)
			{
				dustType = DustID.GemAmethyst;
			}
			else if (state == 6)
			{
				dustType = DustID.GoldCoin;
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

			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<OracleTrophy>(), 10));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<OracleMask>(), 7));
		}

		public override void OnKill()
		{
			if (WeftTrialSystem.IsTrialEcho(NPC))
			{
				return;
			}

			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
			bool firstKill = !world.DownedFrayedOracle;
			world.MarkFrayedOracleDefeated();

			int activePlayers = 0;
			for (int i = 0; i < Main.maxPlayers; i++)
			{
				if (Main.player[i] != null && Main.player[i].active && !Main.player[i].dead)
				{
					activePlayers++;
				}
			}

			int amount = (Main.expertMode ? 6 : 4) + Math.Min(4, Math.Max(0, activePlayers - 1));
			Item.NewItem(NPC.GetSource_Death(), NPC.getRect(), ModContent.ItemType<OraclesEye>(), amount);

			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC other = Main.npc[i];
				if (other != null && other.active && other.type == ModContent.NPCType<Enemies.OracleMirrorClone>())
				{
					other.active = false;
				}
			}

			if (firstKill)
			{
				if (Main.netMode == NetmodeID.Server)
				{
					Terraria.Chat.ChatHelper.BroadcastChatMessage(Terraria.Localization.NetworkText.FromKey("Mods.Veilward.Status.FrayedOracleDefeated"), new Color(230, 170, 220), -1);
				}
				else
				{
					Main.NewText(Terraria.Localization.Language.GetTextValue("Mods.Veilward.Status.FrayedOracleDefeated"), new Color(230, 170, 220));
				}
			}
		}
	}
}
