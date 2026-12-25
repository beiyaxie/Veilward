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
using Veilward.Content.NPCs.Enemies;
using Veilward.Systems.Events;
using Veilward.Systems.Progression;

namespace Veilward.Content.NPCs.Bosses
{
	[AutoloadBossHead]
	public class MothlightMatron : ModNPC
	{
		private const float PhaseOneIdleTicks = 62f;
		private const float PhaseTwoIdleTicks = 38f;

		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			Music = MusicID.Boss1;
		}

		public override void SetDefaults()
		{
			NPC.width = 80;
			NPC.height = 64;
			NPC.aiStyle = -1;
			NPC.damage = 22;
			NPC.defense = 4;
			NPC.lifeMax = 1800;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.boss = true;
			NPC.value = Item.buyPrice(gold: 2);
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
		{
			NPC.lifeMax = (int)(NPC.lifeMax * balance * bossAdjustment);
		}

		public override void AI()
		{
			NPC.TargetClosest(true);
			Player target = Main.player[NPC.target];

			bool hasTarget = target != null && target.active && !target.dead && Vector2.Distance(NPC.Center, target.Center) < 2800f;
			if (!hasTarget)
			{
				NPC.velocity.Y -= 0.25f;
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

			float newPhase = NPC.life <= NPC.lifeMax * 0.5f ? 1f : 0f;
			if (newPhase != NPC.ai[2])
			{
				NPC.ai[2] = newPhase;
				NPC.netUpdate = true;
				if (Main.netMode != NetmodeID.Server)
				{
					for (int i = 0; i < 24; i++)
					{
						Dust dust = Dust.NewDustPerfect(NPC.Center, DustID.GemTopaz, Main.rand.NextVector2Circular(3f, 3f), 100, default, 1.2f);
						dust.noGravity = true;
					}
				}
			}

			int state = (int)NPC.ai[0];
			float timer = NPC.ai[1];
			bool phaseTwo = NPC.ai[2] >= 1f;

			switch (state)
			{
				case 0:
					MoveHover(target, phaseTwo);
					NPC.ai[1]++;
					if (NPC.ai[1] >= (phaseTwo ? PhaseTwoIdleTicks : PhaseOneIdleTicks))
					{
						ChooseNextAttack(target, phaseTwo);
					}
					break;

				case 1:
					HandleFanWindup(target);
					break;

				case 3:
					HandleHomingWindup(target);
					break;

				case 4:
					HandleDiveWindup(target, phaseTwo);
					break;

				case 5:
					HandleDive();
					break;

				case 6:
					HandleSummonWindup(target);
					break;

				case 7:
					HandleNodeWindup(target);
					break;

				default:
					ResetToIdle();
					break;
			}

			if (Math.Abs(NPC.velocity.X) > 0.15f)
			{
				NPC.spriteDirection = NPC.velocity.X > 0f ? 1 : -1;
			}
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
			float hoverHeight = phaseTwo ? 150f : 175f;
			float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.4f) * 22f;
			Vector2 desiredPosition = target.Center + new Vector2(side * 250f, -hoverHeight + bob);
			Vector2 acceleration = (desiredPosition - NPC.Center) * 0.045f;
			float maxSpeed = phaseTwo ? 6f : 4.5f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, ClampMagnitude(acceleration, maxSpeed), 0.07f);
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

		private void ChooseNextAttack(Player target, bool phaseTwo)
		{
			int step = (int)NPC.ai[3];
			int attack;
			if (!phaseTwo)
			{
				attack = step % 5 switch
				{
					0 => 1,
					1 => 3,
					2 => 4,
					3 => 1,
					_ => 6
				};
			}
			else
			{
				attack = step % 6 switch
				{
					0 => 1,
					1 => 3,
					2 => 4,
					3 => 7,
					4 => 6,
					_ => 3
				};
			}

			NPC.ai[0] = attack;
			NPC.ai[1] = 0f;
			NPC.ai[3] = step + 1;
			NPC.netUpdate = true;
		}

		private void HandleFanWindup(Player target)
		{
			NPC.velocity *= 0.92f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 36f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
					float baseAngle = direction.ToRotation();
					int projectileType = ModContent.ProjectileType<Projectiles.MothScaleProjectile>();
					int damage = ScaleDamage(14);

					for (int i = -2; i <= 2; i++)
					{
						float angle = baseAngle + i * 0.16f;
						Vector2 velocity = angle.ToRotationVector2() * 6.5f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, projectileType, damage, 0f);
					}
				}

				ResetToIdle();
			}
		}

		private void HandleHomingWindup(Player target)
		{
			NPC.velocity *= 0.94f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 30f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
					int projectileType = ModContent.ProjectileType<Projectiles.HomingLightOrbProjectile>();
					int damage = ScaleDamage(16);

					for (int i = -1; i <= 1; i += 2)
					{
						Vector2 velocity = direction.RotatedBy(i * 0.42f) * 2.9f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, projectileType, damage, 0f);
					}
				}

				ResetToIdle();
			}
		}

		private void HandleDiveWindup(Player target, bool phaseTwo)
		{
			Vector2 windupPosition = new Vector2(target.Center.X, target.Center.Y - 250f);
			Vector2 toPosition = windupPosition - NPC.Center;
			NPC.velocity = Vector2.Lerp(NPC.velocity, ClampMagnitude(toPosition * 0.08f, 8f), 0.12f);
			NPC.ai[1]++;
			if (NPC.ai[1] >= 42f)
			{
				Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
				NPC.velocity = direction * (phaseTwo ? 14f : 12f);
				NPC.ai[0] = 5f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
			}
		}

		private void HandleDive()
		{
			NPC.ai[1]++;
			NPC.velocity *= 0.996f;
			if (NPC.ai[1] >= 38f)
			{
				ResetToIdle();
			}
		}

		private void HandleSummonWindup(Player target)
		{
			NPC.velocity *= 0.93f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 36f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int activePlayers = 0;
					for (int i = 0; i < Main.maxPlayers; i++)
					{
						if (Main.player[i] != null && Main.player[i].active && !Main.player[i].dead)
						{
							activePlayers++;
						}
					}
					int cap = Math.Min(6, 4 + Math.Max(0, activePlayers - 1));

					int existing = 0;
					for (int i = 0; i < Main.maxNPCs; i++)
					{
						if (Main.npc[i] != null && Main.npc[i].active && Main.npc[i].type == ModContent.NPCType<PegasusMothling>())
						{
							existing++;
						}
					}

					int toSpawn = Math.Min(2, cap - existing);
					for (int i = 0; i < toSpawn; i++)
					{
						Vector2 spawnPosition = NPC.Center + new Vector2(Main.rand.Next(-80, 81), Main.rand.Next(-40, 41));
						NPC.NewNPC(NPC.GetSource_FromAI(), (int)spawnPosition.X, (int)spawnPosition.Y, ModContent.NPCType<PegasusMothling>());
					}
				}

				ResetToIdle();
			}
		}

		private void HandleNodeWindup(Player target)
		{
			NPC.velocity *= 0.94f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 36f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int existingNodes = 0;
					for (int i = 0; i < Main.maxNPCs; i++)
					{
						if (Main.npc[i] != null && Main.npc[i].active && Main.npc[i].type == ModContent.NPCType<MothlightWeakPoint>())
						{
							existingNodes++;
						}
					}

					if (existingNodes < 3)
					{
						float offsetX = Main.rand.Next(120, 281) * (Main.rand.NextBool() ? 1f : -1f);
						float offsetY = -Main.rand.Next(50, 150);
						Vector2 spawnPosition = target.Center + new Vector2(offsetX, offsetY);
						NPC.NewNPC(NPC.GetSource_FromAI(), (int)spawnPosition.X, (int)spawnPosition.Y, ModContent.NPCType<MothlightWeakPoint>());
					}
				}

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
				if (state == 1 || state == 3 || state == 6 || state == 7)
				{
					SoundEngine.PlaySound(SoundID.Item4, npc.Center);
				}
				else if (state == 4)
				{
					SoundEngine.PlaySound(SoundID.Roar, npc.Center);
				}
			}

			if (state == 0 || Main.rand.NextBool(2))
			{
				return;
			}

			int dustType = DustID.GemTopaz;
			if (state == 4 || state == 5)
			{
				dustType = DustID.Torch;
			}
			else if (state == 6)
			{
				dustType = DustID.PurpleTorch;
			}
			else if (state == 7)
			{
				dustType = DustID.GoldCoin;
			}

			for (int i = 0; i < 2; i++)
			{
				Vector2 offset = Main.rand.NextVector2Circular(npc.width * 0.6f, npc.height * 0.6f);
				Dust dust = Dust.NewDustPerfect(npc.Center + offset, dustType, offset.SafeNormalize(Vector2.Zero) * -1.5f, 100, default, 1.1f);
				dust.noGravity = true;
			}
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

			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MothlightMatronTrophy>(), 10));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MothlightMatronMask>(), 7));
		}

		public override void OnKill()
		{
			if (WeftTrialSystem.IsTrialEcho(NPC))
			{
				return;
			}

			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
			bool firstKill = !world.DownedMothlightMatron;
			world.MarkMothlightMatronDefeated();

			int activePlayers = 0;
			for (int i = 0; i < Main.maxPlayers; i++)
			{
				if (Main.player[i] != null && Main.player[i].active && !Main.player[i].dead)
				{
					activePlayers++;
				}
			}

			int amount = (Main.expertMode ? 6 : 4) + Math.Min(4, Math.Max(0, activePlayers - 1));
			Item.NewItem(NPC.GetSource_Death(), NPC.getRect(), ModContent.ItemType<MothlightDust>(), amount);

			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC other = Main.npc[i];
				if (other == null || !other.active)
				{
					continue;
				}
				if (other.type == ModContent.NPCType<PegasusMothling>() || other.type == ModContent.NPCType<MothlightWeakPoint>())
				{
					other.active = false;
				}
			}

			if (firstKill)
			{
				if (Main.netMode == NetmodeID.Server)
				{
					Terraria.Chat.ChatHelper.BroadcastChatMessage(Terraria.Localization.NetworkText.FromKey("Mods.Veilward.Status.MothlightMatronDefeated"), new Color(237, 205, 108), -1);
				}
				else
				{
					Main.NewText(Terraria.Localization.Language.GetTextValue("Mods.Veilward.Status.MothlightMatronDefeated"), new Color(237, 205, 108));
				}
			}
		}
	}
}
