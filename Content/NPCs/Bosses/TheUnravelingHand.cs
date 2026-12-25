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
	public class TheUnravelingHand : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			Music = MusicID.Boss3;
		}

		public override void SetDefaults()
		{
			NPC.width = 96;
			NPC.height = 72;
			NPC.aiStyle = -1;
			NPC.damage = 36;
			NPC.defense = 10;
			NPC.lifeMax = 9500;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.boss = true;
			NPC.value = Item.buyPrice(gold: 8);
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

			bool hasTarget = target != null && target.active && !target.dead && Vector2.Distance(NPC.Center, target.Center) < 2900f;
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
					for (int i = 0; i < 28; i++)
					{
						Dust dust = Dust.NewDustPerfect(NPC.Center, DustID.PurpleTorch, Main.rand.NextVector2Circular(3.5f, 3.5f), 100, default, 1.3f);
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
					if (NPC.ai[1] >= (phaseTwo ? 34f : 52f))
					{
						ChooseNextAttack(phaseTwo);
					}
					break;

				case 1:
					HandleSlamWindup(target);
					break;

				case 2:
					HandleSweepWindup(target, phaseTwo);
					break;

				case 3:
					HandleSweeping();
					break;

				case 4:
					HandleRainWindup(target, phaseTwo);
					break;

				case 6:
					HandleSummonWindup(target);
					break;

				case 7:
					HandleStagger();
					break;

				default:
					ResetToIdle();
					break;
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
			float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.1f) * 22f;
			Vector2 desiredPosition = target.Center + new Vector2(side * 240f, -90f + bob);
			Vector2 acceleration = (desiredPosition - NPC.Center) * 0.05f;
			float maxSpeed = phaseTwo ? 5.8f : 4.4f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, ClampMagnitude(acceleration, maxSpeed), 0.07f);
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
					2 => 4,
					_ => 2
				};
			}
			else
			{
				attack = step % 5 switch
				{
					0 => 1,
					1 => 4,
					2 => 2,
					3 => 6,
					_ => 4
				};
			}

			NPC.ai[0] = attack;
			NPC.ai[1] = 0f;
			NPC.ai[3] = step + 1;
			NPC.netUpdate = true;
		}

		private void HandleSlamWindup(Player target)
		{
			Vector2 aboveTarget = new Vector2(target.Center.X, target.Center.Y - 220f);
			NPC.velocity = Vector2.Lerp(NPC.velocity, ClampMagnitude((aboveTarget - NPC.Center) * 0.09f, 10f), 0.12f);
			NPC.ai[1]++;
			if (NPC.ai[1] >= 48f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int projectileType = ModContent.ProjectileType<Projectiles.UnravelingSlamProjectile>();
					int damage = ScaleDamage(36);
					Projectile.NewProjectile(NPC.GetSource_FromAI(), target.Center, Vector2.Zero, projectileType, damage, 0f);
				}

				ResetToIdle();
			}
		}

		private void HandleSweepWindup(Player target, bool phaseTwo)
		{
			NPC.velocity *= 0.9f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= (phaseTwo ? 32f : 42f))
			{
				Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
				NPC.velocity = direction * (phaseTwo ? 17f : 15f);
				NPC.ai[0] = 3f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
			}
		}

		private void HandleSweeping()
		{
			NPC.ai[1]++;
			if (NPC.ai[1] >= 28f)
			{
				ResetToIdle();
			}
		}

		private void HandleRainWindup(Player target, bool phaseTwo)
		{
			NPC.velocity *= 0.92f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 48f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int projectileType = ModContent.ProjectileType<Projectiles.FrayedRainProjectile>();
					int damage = ScaleDamage(24);
					int count = phaseTwo ? 6 : 5;

					for (int i = 0; i < count; i++)
					{
						float offsetX = (i - (count - 1) * 0.5f) * 90f;
						Vector2 spawnPosition = new Vector2(target.Center.X + offsetX, target.Center.Y - 420f);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), spawnPosition, new Vector2(0f, 11f), projectileType, damage, 0f);
					}
				}

				ResetToIdle();
			}
		}

		private void HandleSummonWindup(Player target)
		{
			NPC.velocity *= 0.92f;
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
						if (Main.npc[i] != null && Main.npc[i].active && Main.npc[i].type == ModContent.NPCType<Handshard>())
						{
							existing++;
						}
					}

					int toSpawn = Math.Min(2, cap - existing);
					for (int i = 0; i < toSpawn; i++)
					{
						Vector2 spawnPosition = NPC.Center + new Vector2(Main.rand.Next(-100, 101), Main.rand.Next(-40, 41));
						NPC.NewNPC(NPC.GetSource_FromAI(), (int)spawnPosition.X, (int)spawnPosition.Y, ModContent.NPCType<Handshard>());
					}
				}

				ResetToIdle();
			}
		}

		private void HandleStagger()
		{
			NPC.velocity *= 0.88f;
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
				if (state == 1 || state == 4 || state == 6)
				{
					SoundEngine.PlaySound(SoundID.Item4, npc.Center);
				}
				else if (state == 2)
				{
					SoundEngine.PlaySound(SoundID.Roar, npc.Center);
				}
				else if (state == 7)
				{
					SoundEngine.PlaySound(SoundID.Item4, npc.Center);
				}
			}

			if (state == 0 || Main.rand.NextBool(2))
			{
				return;
			}

			int dustType = DustID.PurpleTorch;
			if (state == 1 || state == 2 || state == 3)
			{
				dustType = DustID.Torch;
			}
			else if (state == 6)
			{
				dustType = DustID.GemTopaz;
			}

			for (int i = 0; i < 2; i++)
			{
				Vector2 offset = Main.rand.NextVector2Circular(npc.width * 0.55f, npc.height * 0.55f);
				Dust dust = Dust.NewDustPerfect(npc.Center + offset, dustType, offset.SafeNormalize(Vector2.Zero) * -1.5f, 100, default, 1.1f);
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

			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<UnravelingHandTrophy>(), 10));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<UnravelingHandMask>(), 7));
		}

		public override void OnKill()
		{
			if (WeftTrialSystem.IsTrialEcho(NPC))
			{
				return;
			}

			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
			bool firstKill = !world.DownedUnravelingHand;
			world.MarkUnravelingHandDefeated();

			int activePlayers = 0;
			for (int i = 0; i < Main.maxPlayers; i++)
			{
				if (Main.player[i] != null && Main.player[i].active && !Main.player[i].dead)
				{
					activePlayers++;
				}
			}

			int amount = (Main.expertMode ? 6 : 4) + Math.Min(4, Math.Max(0, activePlayers - 1));
			Item.NewItem(NPC.GetSource_Death(), NPC.getRect(), ModContent.ItemType<UnraveledKnot>(), amount);

			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC other = Main.npc[i];
				if (other != null && other.active && other.type == ModContent.NPCType<Handshard>())
				{
					other.active = false;
				}
			}

			if (firstKill)
			{
				if (Main.netMode == NetmodeID.Server)
				{
					Terraria.Chat.ChatHelper.BroadcastChatMessage(Terraria.Localization.NetworkText.FromKey("Mods.Veilward.Status.UnravelingHandDefeated"), new Color(220, 140, 150), -1);
				}
				else
				{
					Main.NewText(Terraria.Localization.Language.GetTextValue("Mods.Veilward.Status.UnravelingHandDefeated"), new Color(220, 140, 150));
				}
			}
		}
	}
}
