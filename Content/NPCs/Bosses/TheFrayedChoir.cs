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
	public class TheFrayedChoir : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			Music = MusicID.Boss1;
		}

		public override void SetDefaults()
		{
			NPC.width = 92;
			NPC.height = 84;
			NPC.aiStyle = -1;
			NPC.damage = 48;
			NPC.defense = 22;
			NPC.lifeMax = 46000;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.boss = true;
			NPC.value = Item.buyPrice(gold: 15);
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

			bool hasTarget = target != null && target.active && !target.dead && Vector2.Distance(NPC.Center, target.Center) < 3200f;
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

			float newPhase = NPC.life <= NPC.lifeMax * 0.30f ? 2f : (NPC.life <= NPC.lifeMax * 0.65f ? 1f : 0f);
			if (newPhase > NPC.ai[2])
			{
				NPC.ai[2] = newPhase;
				NPC.ai[0] = 7f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
				if (Main.netMode != NetmodeID.Server)
				{
					for (int i = 0; i < 32; i++)
					{
						Dust dust = Dust.NewDustPerfect(NPC.Center, DustID.GemAmethyst, Main.rand.NextVector2Circular(4f, 4f), 100, default, 1.3f);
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
					int idleTicks = phase == 0 ? 44 : (phase == 1 ? 34 : 26);
					if (NPC.ai[1] >= idleTicks)
					{
						ChooseNextAttack(phase);
					}
					break;

				case 1:
					HandleSoundwaveRing(target, phase);
					break;

				case 2:
					HandleHomingNotes(target, phase);
					break;

				case 3:
					HandleSummon();
					break;

				case 4:
					HandleChordBarrage(target, phase);
					break;

				case 5:
					HandleHymnNova(phase);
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
			float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.4f) * 24f;
			Vector2 desiredPosition = target.Center + new Vector2(side * 270f, -90f + bob);
			Vector2 acceleration = (desiredPosition - NPC.Center) * 0.055f;
			float maxSpeed = phase == 0 ? 5.2f : (phase == 1 ? 6.4f : 7.6f);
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
					_ => 3
				};
			}
			else if (phase == 1)
			{
				attack = step % 5 switch
				{
					0 => 1,
					1 => 2,
					2 => 4,
					3 => 2,
					_ => 3
				};
			}
			else
			{
				attack = step % 5 switch
				{
					0 => 5,
					1 => 1,
					2 => 4,
					3 => 2,
					_ => 3
				};
			}

			NPC.ai[0] = attack;
			NPC.ai[1] = 0f;
			NPC.ai[3] = step + 1;
			NPC.netUpdate = true;
		}

		private void HandleSoundwaveRing(Player target, int phase)
		{
			NPC.velocity *= 0.9f;
			NPC.ai[1]++;
			int windup = phase == 0 ? 44 : (phase == 1 ? 40 : 36);
			if (NPC.ai[1] >= windup)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.ChoirSoundwaveProjectile>();
					int damage = ScaleDamage(36);
					int count = phase == 0 ? 10 : (phase == 1 ? 12 : 14);
					int gaps = phase == 2 ? 2 : 1;
					float baseAngle = (target.Center - NPC.Center).ToRotation() + NPC.ai[3] * 0.37f;
					for (int i = 0; i < count; i++)
					{
						if (i < gaps)
						{
							continue;
						}
						float angle = baseAngle + MathHelper.TwoPi * i / count;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, angle.ToRotationVector2() * 6.5f, type, damage, 0f);
					}
				}
				ResetToIdle();
			}
		}

		private void HandleHomingNotes(Player target, int phase)
		{
			NPC.velocity *= 0.9f;
			NPC.ai[1]++;
			int windup = phase == 0 ? 36 : (phase == 1 ? 32 : 28);
			if (NPC.ai[1] >= windup)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.ChoirNoteProjectile>();
					int damage = ScaleDamage(34);
					Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
					float baseAngle = direction.ToRotation();
					int count = phase == 0 ? 3 : (phase == 1 ? 4 : 5);
					for (int i = 0; i < count; i++)
					{
						float offset = (i - (count - 1) * 0.5f) * 0.22f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (baseAngle + offset).ToRotationVector2() * 3.4f, type, damage, 0f);
					}
				}
				ResetToIdle();
			}
		}

		private void HandleSummon()
		{
			NPC.velocity *= 0.9f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 30f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int existing = 0;
					for (int i = 0; i < Main.maxNPCs; i++)
					{
						NPC other = Main.npc[i];
						if (other != null && other.active && other.type == ModContent.NPCType<Enemies.Choirling>())
						{
							existing++;
						}
					}
					int toSpawn = Math.Min(2, 4 - existing);
					for (int i = 0; i < toSpawn; i++)
					{
						Vector2 spawnPosition = NPC.Center + new Vector2(i == 0 ? -110f : 110f, Main.rand.Next(-30, 31));
						NPC.NewNPC(NPC.GetSource_FromAI(), (int)spawnPosition.X, (int)spawnPosition.Y, ModContent.NPCType<Enemies.Choirling>());
					}
				}
				ResetToIdle();
			}
		}

		private void HandleChordBarrage(Player target, int phase)
		{
			NPC.velocity *= 0.9f;
			NPC.ai[1]++;
			int windup = phase == 0 ? 40 : (phase == 1 ? 36 : 32);
			if (NPC.ai[1] >= windup)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.ChoirChordProjectile>();
					int damage = ScaleDamage(42);
					Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
					float baseAngle = direction.ToRotation();
					int count = phase == 2 ? 7 : 5;
					for (int i = 0; i < count; i++)
					{
						float offset = (i - (count - 1) * 0.5f) * 0.09f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (baseAngle + offset).ToRotationVector2() * 12f, type, damage, 0f);
					}
				}
				ResetToIdle();
			}
		}

		private void HandleHymnNova(int phase)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 54f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.ChoirSoundwaveProjectile>();
					int damage = ScaleDamage(48);
					int count = 16;
					float baseAngle = NPC.ai[3] * 0.53f;
					for (int i = 2; i < count; i++)
					{
						float angle = baseAngle + MathHelper.TwoPi * i / count;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, angle.ToRotationVector2() * 5.6f, type, damage, 0f);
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
				if (state == 1 || state == 2 || state == 3 || state == 4 || state == 5)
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

			int dustType = DustID.GemAmethyst;
			if (state == 1 || state == 5)
			{
				dustType = DustID.PurpleTorch;
			}
			else if (state == 4)
			{
				dustType = DustID.GoldCoin;
			}

			for (int i = 0; i < 2; i++)
			{
				Vector2 offset = Main.rand.NextVector2Circular(npc.width * 0.5f, npc.height * 0.5f);
				Dust dust = Dust.NewDustPerfect(npc.Center + offset, dustType, offset.SafeNormalize(Vector2.Zero) * -1.8f, 100, default, 1.1f);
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

			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrayedChoirTrophy>(), 10));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrayedChoirMask>(), 7));
		}

		public override void OnKill()
		{
			if (WeftTrialSystem.IsTrialEcho(NPC))
			{
				return;
			}

			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
			bool firstKill = !world.DownedFrayedChoir;
			world.MarkFrayedChoirDefeated();

			int activePlayers = 0;
			for (int i = 0; i < Main.maxPlayers; i++)
			{
				if (Main.player[i] != null && Main.player[i].active && !Main.player[i].dead)
				{
					activePlayers++;
				}
			}

			int amount = (Main.expertMode ? 6 : 4) + Math.Min(4, Math.Max(0, activePlayers - 1));
			Item.NewItem(NPC.GetSource_Death(), NPC.getRect(), ModContent.ItemType<ChoirShard>(), amount);

			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC other = Main.npc[i];
				if (other != null && other.active && other.type == ModContent.NPCType<Enemies.Choirling>())
				{
					other.active = false;
				}
			}

			if (firstKill)
			{
				if (Main.netMode == NetmodeID.Server)
				{
					Terraria.Chat.ChatHelper.BroadcastChatMessage(Terraria.Localization.NetworkText.FromKey("Mods.Veilward.Status.FrayedChoirDefeated"), new Color(210, 180, 240), -1);
				}
				else
				{
					Main.NewText(Terraria.Localization.Language.GetTextValue("Mods.Veilward.Status.FrayedChoirDefeated"), new Color(210, 180, 240));
				}
			}
		}
	}
}
