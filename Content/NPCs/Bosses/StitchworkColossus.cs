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
	public class StitchworkColossus : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			Music = MusicID.Boss3;
		}

		public override void SetDefaults()
		{
			NPC.width = 108;
			NPC.height = 118;
			NPC.aiStyle = -1;
			NPC.damage = 52;
			NPC.defense = 28;
			NPC.lifeMax = 65000;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.boss = true;
			NPC.value = Item.buyPrice(gold: 20);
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

			bool hasTarget = target != null && target.active && !target.dead && Vector2.Distance(NPC.Center, target.Center) < 3400f;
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

			float newPhase = NPC.life <= NPC.lifeMax * 0.55f ? 1f : 0f;
			if (newPhase > NPC.ai[2])
			{
				NPC.ai[2] = newPhase;
				NPC.ai[0] = 7f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
				if (Main.netMode != NetmodeID.Server)
				{
					for (int i = 0; i < 34; i++)
					{
						Dust dust = Dust.NewDustPerfect(NPC.Center, DustID.GoldCoin, Main.rand.NextVector2Circular(4.4f, 4.4f), 100, default, 1.4f);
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
					if (NPC.ai[1] >= (phaseTwo ? 32f : 50f))
					{
						ChooseNextAttack(phaseTwo);
					}
					break;

				case 1:
					HandleFistWindup(target, phaseTwo);
					break;

				case 2:
					HandleStitchFan(target, phaseTwo);
					break;

				case 3:
					HandleRayWindup(target, phaseTwo);
					break;

				case 4:
					HandleRayActive(phaseTwo);
					break;

				case 5:
					HandleSummon();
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
			float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 1.8f) * 16f;
			Vector2 desiredPosition = target.Center + new Vector2(side * 300f, -60f + bob);
			Vector2 acceleration = (desiredPosition - NPC.Center) * 0.055f;
			float maxSpeed = phaseTwo ? 4.8f : 3.6f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, ClampMagnitude(acceleration, maxSpeed), 0.06f);
		}

		private void ChooseNextAttack(bool phaseTwo)
		{
			int step = (int)NPC.ai[3];
			int attack;
			if (!phaseTwo)
			{
				attack = step % 4 switch
				{
					0 => 1,
					1 => 2,
					2 => 1,
					_ => 5
				};
			}
			else
			{
				attack = step % 5 switch
				{
					0 => 3,
					1 => 1,
					2 => 2,
					3 => 5,
					_ => 2
				};
			}

			NPC.ai[0] = attack;
			NPC.ai[1] = 0f;
			NPC.ai[3] = step + 1;
			NPC.netUpdate = true;
		}

		private void HandleFistWindup(Player target, bool phaseTwo)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;

			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				for (int i = 0; i < 2; i++)
				{
					Vector2 marker = target.Center + new Vector2((phaseTwo && i == 1) ? 90f : (phaseTwo ? -90f : 0f), 0f);
					Vector2 offset = Main.rand.NextVector2Circular(24f, 14f);
					Dust dust = Dust.NewDustPerfect(marker + offset, DustID.GoldCoin, offset * -0.04f, 100, default, 1.1f);
					dust.noGravity = true;
				}
			}

			int windup = phaseTwo ? 40 : 48;
			if (NPC.ai[1] >= windup && Main.netMode != NetmodeID.MultiplayerClient)
			{
				int type = ModContent.ProjectileType<Projectiles.ColossusFistProjectile>();
				int damage = ScaleDamage(52);
				int count = phaseTwo ? 2 : 1;
				for (int i = 0; i < count; i++)
				{
					float offsetX = count == 1 ? 0f : (i == 0 ? -90f : 90f);
					Vector2 spawn = target.Center + new Vector2(offsetX, -380f);
					Projectile.NewProjectile(NPC.GetSource_FromAI(), spawn, new Vector2(0f, 14f), type, damage, 0f);
				}
				ResetToIdle();
			}
		}

		private void HandleStitchFan(Player target, bool phaseTwo)
		{
			NPC.velocity *= 0.9f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= (phaseTwo ? 34f : 42f))
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.ColossusStitchProjectile>();
					int damage = ScaleDamage(36);
					int count = phaseTwo ? 7 : 5;
					float baseAngle = (target.Center - NPC.Center).ToRotation();
					for (int i = 0; i < count; i++)
					{
						float offset = (i - (count - 1) * 0.5f) * 0.3f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (baseAngle + offset).ToRotationVector2() * 10f, type, damage, 0f);
					}
				}
				ResetToIdle();
			}
		}

		private void HandleRayWindup(Player target, bool phaseTwo)
		{
			NPC.velocity *= 0.88f;
			NPC.localAI[1] = (target.Center - NPC.Center).ToRotation();
			NPC.ai[1]++;
			if (NPC.ai[1] >= (phaseTwo ? 46f : 54f))
			{
				NPC.ai[0] = 4f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
			}
		}

		private void HandleRayActive(bool phaseTwo)
		{
			NPC.velocity *= 0.9f;
			NPC.ai[1]++;
			if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[1] % 8f == 1f && NPC.ai[1] <= 81f)
			{
				int type = ModContent.ProjectileType<Projectiles.ColossusRayProjectile>();
				int damage = ScaleDamage(44);
				Vector2 direction = NPC.localAI[1].ToRotationVector2();
				Vector2 spawn = NPC.Center + direction * 36f;
				Projectile.NewProjectile(NPC.GetSource_FromAI(), spawn, direction * 14f, type, damage, 0f);
			}
			if (NPC.ai[1] >= 90f)
			{
				ResetToIdle();
			}
		}

		private void HandleSummon()
		{
			NPC.velocity *= 0.9f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 36f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int activePlayers = 1;
					for (int i = 0; i < Main.maxPlayers; i++)
					{
						if (i > 0 && Main.player[i] != null && Main.player[i].active && !Main.player[i].dead)
						{
							activePlayers++;
						}
					}
					int cap = 4 + Math.Min(2, Math.Max(0, activePlayers - 1));
					int existing = 0;
					for (int i = 0; i < Main.maxNPCs; i++)
					{
						NPC other = Main.npc[i];
						if (other != null && other.active && other.type == ModContent.NPCType<Enemies.StitchRepairer>())
						{
							existing++;
						}
					}
					int toSpawn = Math.Min(2, cap - existing);
					for (int i = 0; i < toSpawn; i++)
					{
						Vector2 spawnPosition = NPC.Center + new Vector2(i == 0 ? -120f : 120f, Main.rand.Next(-30, 31));
						NPC.NewNPC(NPC.GetSource_FromAI(), (int)spawnPosition.X, (int)spawnPosition.Y, ModContent.NPCType<Enemies.StitchRepairer>());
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

			int dustType = DustID.GoldCoin;
			if (state == 2)
			{
				dustType = DustID.GemAmethyst;
			}
			else if (state == 3 || state == 4)
			{
				dustType = DustID.PurpleTorch;
			}
			else if (state == 1 || state == 5)
			{
				dustType = DustID.Stone;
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

			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ColossusTrophy>(), 10));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ColossusMask>(), 7));
		}

		public override void OnKill()
		{
			if (WeftTrialSystem.IsTrialEcho(NPC))
			{
				return;
			}

			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
			bool firstKill = !world.DownedStitchworkColossus;
			world.MarkStitchworkColossusDefeated();

			int activePlayers = 0;
			for (int i = 0; i < Main.maxPlayers; i++)
			{
				if (Main.player[i] != null && Main.player[i].active && !Main.player[i].dead)
				{
					activePlayers++;
				}
			}

			int amount = (Main.expertMode ? 6 : 4) + Math.Min(4, Math.Max(0, activePlayers - 1));
			Item.NewItem(NPC.GetSource_Death(), NPC.getRect(), ModContent.ItemType<ColossusStitch>(), amount);

			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC other = Main.npc[i];
				if (other != null && other.active && other.type == ModContent.NPCType<Enemies.StitchRepairer>())
				{
					other.active = false;
				}
			}

			if (firstKill)
			{
				if (Main.netMode == NetmodeID.Server)
				{
					Terraria.Chat.ChatHelper.BroadcastChatMessage(Terraria.Localization.NetworkText.FromKey("Mods.Veilward.Status.StitchworkColossusDefeated"), new Color(230, 210, 180), -1);
				}
				else
				{
					Main.NewText(Terraria.Localization.Language.GetTextValue("Mods.Veilward.Status.StitchworkColossusDefeated"), new Color(230, 210, 180));
				}
			}
		}
	}
}
